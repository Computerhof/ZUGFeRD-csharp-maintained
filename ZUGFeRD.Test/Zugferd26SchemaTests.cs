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
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;

namespace s2industries.ZUGFeRD.Test
{
    /// <summary>
    /// What the library writes (CII, ZUGFeRD 2.x) must be valid against the schemas of ZUGFeRD 2.6.0 / Factur-X 1.10.0
    /// (documentation/zugferd260, Apache-2.0 per FeRD's terms of use). Only own test data is used here.
    /// MINIMUM is missing: the writer puts elements into MINIMUM that the profile does not allow (also against 2.4).
    /// </summary>
    [TestClass]
    public class Zugferd26SchemaTests : TestBase
    {
        private XmlSchemaSet _Schemas(string folder, string file)
        {
            string path = _makeSurePathIsCrossPlatformCompatible(@"..\..\..\..\documentation\zugferd260\Schema\" + folder + @"\" + file);
            XmlSchemaSet schemas = new XmlSchemaSet { XmlResolver = new XmlUrlResolver() };
            schemas.Add(null, path);
            return schemas;
        }


        [TestMethod]
        [DataRow(Profile.BasicWL, "1_Factur-X_1.10.0_BASICWL", "Factur-X_1.10.0_BASICWL.xsd")]
        [DataRow(Profile.Basic, "2_Factur-X_1.10.0_BASIC", "Factur-X_1.10.0_BASIC.xsd")]
        [DataRow(Profile.Comfort, "3_Factur-X_1.10.0_EN16931", "Factur-X_1.10.0_EN16931.xsd")]
        [DataRow(Profile.XRechnung, "3_Factur-X_1.10.0_EN16931", "Factur-X_1.10.0_EN16931.xsd")]
        [DataRow(Profile.Extended, "4_Factur-X_1.10.0_EXTENDED", "Factur-X_1.10.0_EXTENDED.xsd")]
        public void WrittenInvoiceIsValidAgainstZugferd26Schema(Profile profile, string folder, string file)
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();

            XmlDocument doc = new XmlDocument();
            using (MemoryStream stream = new MemoryStream())
            {
                desc.Save(stream, ZUGFeRDVersion.Version23, profile, ZUGFeRDFormats.CII);
                stream.Position = 0;
                doc.Load(stream);
            }

            doc.Schemas.Add(_Schemas(folder, file));
            List<string> errors = new List<string>();
            doc.Validate((sender, args) => errors.Add(args.Severity + ": " + args.Message));
            Assert.IsEmpty(errors, String.Join(Environment.NewLine, errors));
        }
    }
}
