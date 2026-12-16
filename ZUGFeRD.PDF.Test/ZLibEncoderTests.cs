/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *   http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */
using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using s2industries.ZUGFeRD.PDF;

namespace s2industries.ZUGFeRD.PDF.Test
{
    /// <summary>
    /// The embedded invoice XML must be a complete zlib stream including the Adler-32 checksum
    /// (based on stephanstapel/ZUGFeRD-csharp#950).
    /// </summary>
    [TestClass]
    public sealed class ZLibEncoderTests : TestBase
    {
        private static byte[] _Inflate(byte[] zlib)
        {
            using (MemoryStream input = new MemoryStream(zlib, 2, zlib.Length - 6))
            using (DeflateStream deflate = new DeflateStream(input, CompressionMode.Decompress))
            using (MemoryStream output = new MemoryStream())
            {
                deflate.CopyTo(output);
                return output.ToArray();
            }
        }


        private static uint _Trailer(byte[] zlib)
            => ((uint)zlib[zlib.Length - 4] << 24) | ((uint)zlib[zlib.Length - 3] << 16)
             | ((uint)zlib[zlib.Length - 2] << 8) | zlib[zlib.Length - 1];


        [TestMethod]
        public void Adler32MatchesKnownValues()
        {
            Assert.AreEqual(1u, ZLibEncoder.Adler32(Array.Empty<byte>()));
            Assert.AreEqual(0x11E60398u, ZLibEncoder.Adler32(Encoding.ASCII.GetBytes("Wikipedia")));

            // long input crosses the 5552-byte blocks
            byte[] large = new byte[100000];
            for (int i = 0; i < large.Length; i++)
            {
                large[i] = 0xFF;
            }

            uint a = 1, b = 0;
            foreach (byte value in large)
            {
                a = (a + value) % 65521;
                b = (b + a) % 65521;
            }

            Assert.AreEqual((b << 16) | a, ZLibEncoder.Adler32(large));
        }


        [TestMethod]
        public void EncodedDataIsACompleteZlibStream()
        {
            byte[] data = Encoding.UTF8.GetBytes("<?xml version=\"1.0\"?><Invoice>" + new string('x', 20000) + "</Invoice>");
            byte[] encoded = ZLibEncoder.Encode(data);

            Assert.AreEqual(0x78, encoded[0]);
            Assert.AreEqual(0, ((encoded[0] << 8) | encoded[1]) % 31);
            CollectionAssert.AreEqual(data, _Inflate(encoded));
            Assert.AreEqual(ZLibEncoder.Adler32(data), _Trailer(encoded));
        }


        [TestMethod]
        public async Task EmbeddedInvoiceXmlEndsWithItsChecksum()
        {
            string sourcePath = _makeSurePathIsCrossPlatformCompatible(@"..\..\..\dummy.pdf");
            string targetPath = _makeSurePathIsCrossPlatformCompatible(@"output-zlib.pdf");
            InvoiceDescriptor descriptor = new InvoiceProvider().CreateInvoice();
            await InvoicePdfProcessor.SaveToPdfAsync(targetPath, ZUGFeRDVersion.Version23, Profile.Comfort, ZUGFeRDFormats.CII, sourcePath, descriptor);

            byte[] pdf = File.ReadAllBytes(targetPath);
            string text = Encoding.GetEncoding("ISO-8859-1").GetString(pdf);
            Match match = Regex.Match(text, @"<<\s*/Length (\d+)\s*/Filter\s*/FlateDecode\s*/Type\s*/EmbeddedFile[\s\S]*?>>\s*stream\r?\n");
            Assert.IsTrue(match.Success, "embedded file stream not found");

            int length = int.Parse(match.Groups[1].Value);
            byte[] stream = new byte[length];
            Array.Copy(pdf, match.Index + match.Length, stream, 0, length);

            byte[] xml = _Inflate(stream);
            StringAssert.Contains(Encoding.UTF8.GetString(xml), "CrossIndustryInvoice");
            Assert.AreEqual(ZLibEncoder.Adler32(xml), _Trailer(stream));
        }
    }
}
