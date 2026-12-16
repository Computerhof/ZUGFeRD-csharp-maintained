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
using System.IO;
using System.IO.Compression;

namespace s2industries.ZUGFeRD.PDF
{
    /// <summary>
    /// Encodes data for the PDF filter /FlateDecode as a complete zlib stream (RFC 1950): two-byte header, deflate data
    /// and the Adler-32 checksum of the uncompressed data at the end.
    /// </summary>
    /// <remarks>
    /// <c>PdfSharp.Pdf.Filters.Filtering.FlateDecode.Encode</c> (PDFsharp-extended 1.3.0) leaves out the Adler-32 trailer.
    /// Lenient readers accept that, strict ones report a damaged stream. Based on
    /// stephanstapel/ZUGFeRD-csharp#950 (Apache-2.0).
    /// </remarks>
    internal static class ZLibEncoder
    {
        private const uint AdlerModulus = 65521;


        internal static byte[] Encode(byte[] data)
        {
            using (MemoryStream output = new MemoryStream())
            {
                // CMF 0x78: deflate with 32 KB window; FLG 0x9C: default compression, (CMF * 256 + FLG) % 31 == 0
                output.WriteByte(0x78);
                output.WriteByte(0x9C);

                using (DeflateStream deflate = new DeflateStream(output, CompressionMode.Compress, true))
                {
                    deflate.Write(data, 0, data.Length);
                }

                uint adler = Adler32(data);
                output.WriteByte((byte)(adler >> 24));
                output.WriteByte((byte)(adler >> 16));
                output.WriteByte((byte)(adler >> 8));
                output.WriteByte((byte)adler);
                return output.ToArray();
            }
        } // !Encode()


        internal static uint Adler32(byte[] data)
        {
            uint a = 1;
            uint b = 0;
            int index = 0;
            while (index < data.Length)
            {
                // 5552 bytes are the most that can be summed before the 32-bit sums could overflow (zlib's NMAX)
                int end = System.Math.Min(index + 5552, data.Length);
                for (; index < end; index++)
                {
                    a += data[index];
                    b += a;
                }

                a %= AdlerModulus;
                b %= AdlerModulus;
            }

            return (b << 16) | a;
        } // !Adler32()
    }
}
