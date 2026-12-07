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
using Microsoft.VisualStudio.TestTools.UnitTesting;
using s2industries.ZUGFeRD;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Schema;

namespace s2industries.ZUGFeRD.Test
{
    /// <summary>
    /// The official ZUGFeRD 2.4 (Factur-X 1.08) samples must be readable (maintenance fork, #8).
    /// </summary>
    [TestClass]
    public class Zugferd24SampleTests : TestBase
    {
        [TestMethod]
        public void AllOfficialSamplesAreRead()
        {
            string root = _makeSurePathIsCrossPlatformCompatible(@"..\..\..\..\documentation\zugferd240de\Beispiele");
            string[] files = Directory.GetFiles(root, "*.xml", SearchOption.AllDirectories);
            Assert.IsGreaterThan(50, files.Length, "the 2.4 samples must be in the repository");

            List<string> failures = new List<string>();
            foreach (string file in files)
            {
                string name = file.Substring(root.Length);
                try
                {
                    InvoiceDescriptor desc;
                    using (Stream stream = File.OpenRead(file))
                    {
                        desc = InvoiceDescriptor.Load(stream);
                    }

                    if (String.IsNullOrWhiteSpace(desc.InvoiceNo))
                    {
                        failures.Add($"{name}: no invoice number");
                    }
                    if (desc.Profile == Profile.Unknown)
                    {
                        failures.Add($"{name}: profile unknown");
                    }
                }
                catch (Exception ex)
                {
                    failures.Add($"{name}: {ex.GetType().Name}: {ex.Message}");
                }
            }

            Assert.IsEmpty(failures, string.Join(Environment.NewLine, failures));
        }


        [TestMethod]
        [DataRow(Profile.Comfort, @"3_Factur-X_1.08_EN16931\FACTUR-X_EN16931.xsd")]
        [DataRow(Profile.Extended, @"4_Factur-X_1.08_EXTENDED\FACTUR-X_EXTENDED.xsd")]
        public void WrittenInvoiceIsValidAgainstTheSchema(Profile profile, string schema)
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            XmlDocument doc = new XmlDocument();
            using (MemoryStream stream = new MemoryStream())
            {
                desc.Save(stream, ZUGFeRDVersion.Version23, profile);
                stream.Position = 0;
                doc.Load(stream);
            }

            string schemaPath = _makeSurePathIsCrossPlatformCompatible(@"..\..\..\..\documentation\zugferd240de\Schema\" + schema);
            XmlSchemaSet schemas = new XmlSchemaSet { XmlResolver = new XmlUrlResolver() };
            schemas.Add(null, schemaPath);
            doc.Schemas.Add(schemas);
            List<string> errors = new List<string>();
            doc.Validate((sender, args) => errors.Add(args.Message));
            Assert.IsEmpty(errors, String.Join(Environment.NewLine, errors));
        }
    }
}
