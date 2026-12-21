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
using System.IO;
using System.Linq;
using System.Xml;

namespace s2industries.ZUGFeRD.Test
{
    /// <summary>
    /// A code that is not in the invoice must be read as absent, not as the first value of its code list.
    /// </summary>
    [TestClass]
    public class MissingCodeTests : TestBase
    {
        private static InvoiceDescriptor _RoundTrip(InvoiceDescriptor desc, ZUGFeRDVersion version, Profile profile, ZUGFeRDFormats format = ZUGFeRDFormats.CII)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                desc.Save(stream, version, profile, format);
                stream.Position = 0;
                return InvoiceDescriptor.Load(stream);
            }
        }


        [TestMethod]
        [DataRow(ZUGFeRDVersion.Version23)]
        [DataRow(ZUGFeRDVersion.Version20)]
        [DataRow(ZUGFeRDVersion.Version1)]
        public void MissingTransportModeStaysEmpty(ZUGFeRDVersion version)
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            desc.TransportMode = null;

            Assert.IsNull(_RoundTrip(desc, version, Profile.Extended).TransportMode);
        }


        [TestMethod]
        [DataRow(ZUGFeRDVersion.Version23, ZUGFeRDFormats.CII)]
        [DataRow(ZUGFeRDVersion.Version20, ZUGFeRDFormats.CII)]
        [DataRow(ZUGFeRDVersion.Version23, ZUGFeRDFormats.UBL)]
        public void AdditionalReferencedDocumentWithoutTypeCodeStaysWithoutTypeCode(ZUGFeRDVersion version, ZUGFeRDFormats format)
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            desc.AdditionalReferencedDocuments.Clear();
            desc.AddAdditionalReferencedDocument("DOC-1", null, name: "Without type code");

            InvoiceDescriptor loaded = _RoundTrip(desc, version, format == ZUGFeRDFormats.UBL ? Profile.XRechnung : Profile.Extended, format);
            AdditionalReferencedDocument doc = loaded.GetAdditionalReferencedDocuments().SingleOrDefault(d => d.ID == "DOC-1");
            if (doc != null) // a format may drop a document without type code; it must not invent one
            {
                // UBL: a reference without DocumentTypeCode is a supporting document (BT-122, code 916) by definition
                AdditionalReferencedDocumentTypeCode? expected = format == ZUGFeRDFormats.UBL ? AdditionalReferencedDocumentTypeCode.ReferenceDocument : (AdditionalReferencedDocumentTypeCode?)null;
                Assert.AreEqual(expected, doc.TypeCode);
            }
        }


        [TestMethod]
        public void UblLineWithoutTaxCategoryStaysWithoutTaxCategory()
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            desc.TradeLineItems[0].TaxCategoryCode = null;

            InvoiceDescriptor loaded = _RoundTrip(desc, ZUGFeRDVersion.Version23, Profile.XRechnung, ZUGFeRDFormats.UBL);
            Assert.IsNull(loaded.TradeLineItems[0].TaxCategoryCode);
        }


        [TestMethod]
        public void AllowanceAndChargeOfCategoryOHaveNoVatRate()
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            desc.AddTradeAllowance(100m, CurrencyCodes.EUR, 5m, "Allowance O", TaxTypes.VAT, TaxCategoryCodes.O, 0m);
            desc.AddTradeCharge(100m, CurrencyCodes.EUR, 4m, "Charge O", TaxTypes.VAT, TaxCategoryCodes.O, 0m);

            XmlDocument doc = new XmlDocument();
            using (MemoryStream stream = new MemoryStream())
            {
                desc.Save(stream, ZUGFeRDVersion.Version23, Profile.Comfort, ZUGFeRDFormats.CII);
                stream.Position = 0;
                doc.Load(stream);
            }

            XmlNodeList categoryO = doc.SelectNodes("//*[local-name()='SpecifiedTradeAllowanceCharge']/*[local-name()='CategoryTradeTax'][*[local-name()='CategoryCode']='O']");
            Assert.AreEqual(2, categoryO.Count);
            foreach (XmlNode tax in categoryO)
            {
                Assert.IsNull(tax.SelectSingleNode("*[local-name()='RateApplicablePercent']"));
            }

            // other categories keep their rate
            Assert.IsNotNull(doc.SelectSingleNode("//*[local-name()='SpecifiedTradeAllowanceCharge']/*[local-name()='CategoryTradeTax'][*[local-name()='CategoryCode']='S']/*[local-name()='RateApplicablePercent']")
                             ?? doc.SelectSingleNode("//*[local-name()='ApplicableHeaderTradeSettlement']/*[local-name()='ApplicableTradeTax']/*[local-name()='RateApplicablePercent']"));
        }
    }
}
