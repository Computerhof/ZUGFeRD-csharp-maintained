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
using System.IO;
using System.Linq;
using System.Xml;

namespace s2industries.ZUGFeRD.Test
{
    /// <summary>
    /// Contributions to the original project that were not merged before it was archived
    /// (stephanstapel/ZUGFeRD-csharp#910, #934, #989).
    /// </summary>
    [TestClass]
    public class UpstreamContributionTests : TestBase
    {
        private static InvoiceDescriptor _Load(InvoiceDescriptor desc, ZUGFeRDVersion version, Profile profile)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                desc.Save(stream, version, profile);
                stream.Position = 0;
                return InvoiceDescriptor.Load(stream);
            }
        }


        [TestMethod]
        [DataRow(ZUGFeRDVersion.Version23, Profile.Extended)]
        [DataRow(ZUGFeRDVersion.Version23, Profile.Comfort)]
        [DataRow(ZUGFeRDVersion.Version20, Profile.Extended)]
        [DataRow(ZUGFeRDVersion.Version20, Profile.Comfort)]
        [DataRow(ZUGFeRDVersion.Version1, Profile.Extended)] // Version 1 writes BT-89 only in EXTENDED (unchanged)
        public void DirectDebitMandateIdIsWrittenOnce(ZUGFeRDVersion version, Profile profile)
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            desc.SetPaymentMeansSepaDirectDebit("DE98ZZZ09999999999", "MANDATE-1");
            desc.AddTradePaymentTerms("First instalment", new DateTime(2026, 1, 15));
            desc.AddTradePaymentTerms("Second instalment", new DateTime(2026, 2, 15));

            XmlDocument doc = new XmlDocument();
            using (MemoryStream stream = new MemoryStream())
            {
                desc.Save(stream, version, profile);
                stream.Position = 0;
                doc.Load(stream);
            }

            XmlNodeList mandates = doc.SelectNodes("//*[local-name()='DirectDebitMandateID']");
            Assert.AreEqual(1, mandates.Count);
            Assert.AreEqual("MANDATE-1", mandates[0].InnerText);
        }


        [TestMethod]
        public void LotNumberReferenceTypeCodeRoundTrips()
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            desc.AdditionalReferencedDocuments.Clear();
            desc.AddAdditionalReferencedDocument("LOT-4711", AdditionalReferencedDocumentTypeCode.InvoiceDataSheet,
                referenceTypeCode: ReferenceTypeCodes.BT);

            InvoiceDescriptor loaded = _Load(desc, ZUGFeRDVersion.Version23, Profile.Extended);
            AdditionalReferencedDocument reference = loaded.AdditionalReferencedDocuments.Single(r => r.ID == "LOT-4711");
            Assert.AreEqual(ReferenceTypeCodes.BT, reference.ReferenceTypeCode);
        }


        [TestMethod]
        public void FurtherSubjectCodeRoundTrips()
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            desc.AddNote("Requested tariff note", SubjectCodes.TRR);

            InvoiceDescriptor loaded = _Load(desc, ZUGFeRDVersion.Version23, Profile.Comfort);
            Assert.IsTrue(loaded.Notes.Any(n => n.Content == "Requested tariff note" && n.SubjectCode == SubjectCodes.TRR));
        }


        [TestMethod]
        public void NumericValuesOfExistingCodesAreUnchanged()
        {
            // values before the extension: new codes are appended at the end
            Assert.AreEqual(0, (int)SubjectCodes.AAB);
            Assert.AreEqual(26, (int)SubjectCodes.OSI);
            Assert.AreEqual(0, (int)ReferenceTypeCodes.AAA);
            Assert.AreEqual(37, (int)ReferenceTypeCodes.VN);
        }
    }
}
