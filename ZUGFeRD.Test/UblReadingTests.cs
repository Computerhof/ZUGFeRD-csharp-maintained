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
using System.IO;
using System.Text;

namespace s2industries.ZUGFeRD.Test
{
    /// <summary>
    /// Reading UBL must not invent values that are not in the document (maintenance fork).
    /// </summary>
    [TestClass]
    public class UblReadingTests : TestBase
    {
        private const string TaxTotal = "   <cac:TaxTotal>";

        private const string AllowanceWithoutCodeAndBase =
            "   <cac:AllowanceCharge>\n" +
            "      <cbc:ChargeIndicator>false</cbc:ChargeIndicator>\n" +
            "      <cbc:AllowanceChargeReason>Treuerabatt</cbc:AllowanceChargeReason>\n" +
            "      <cbc:Amount currencyID=\"EUR\">10.00</cbc:Amount>\n" +
            "      <cac:TaxCategory><cbc:ID>S</cbc:ID><cbc:Percent>19</cbc:Percent><cac:TaxScheme><cbc:ID>VAT</cbc:ID></cac:TaxScheme></cac:TaxCategory>\n" +
            "   </cac:AllowanceCharge>\n";

        private const string ChargeWithoutCodeAndBase =
            "   <cac:AllowanceCharge>\n" +
            "      <cbc:ChargeIndicator>true</cbc:ChargeIndicator>\n" +
            "      <cbc:AllowanceChargeReason>Fracht</cbc:AllowanceChargeReason>\n" +
            "      <cbc:Amount currencyID=\"EUR\">5.00</cbc:Amount>\n" +
            "      <cac:TaxCategory><cbc:ID>S</cbc:ID><cbc:Percent>19</cbc:Percent><cac:TaxScheme><cbc:ID>VAT</cbc:ID></cac:TaxScheme></cac:TaxCategory>\n" +
            "   </cac:AllowanceCharge>\n";


        private InvoiceDescriptor _Load(string insertBeforeTaxTotal)
        {
            string path = _makeSurePathIsCrossPlatformCompatible(@"..\..\..\..\demodata\xRechnung\xRechnung UBL.xml");
            string xml = File.ReadAllText(path, Encoding.UTF8).Replace("\r\n", "\n");
            int at = xml.IndexOf(TaxTotal + "\n", System.StringComparison.Ordinal);
            Assert.IsGreaterThan(0, at, "sample must contain the document-level TaxTotal");
            xml = xml.Insert(at, insertBeforeTaxTotal);
            using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(xml)))
            {
                return InvoiceDescriptor.Load(stream);
            }
        }


        private static string _SaveAsCii(InvoiceDescriptor desc)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                desc.Save(stream, ZUGFeRDVersion.Version23, Profile.Comfort);
                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }


        [TestMethod]
        public void AllowanceWithoutReasonCodeAndBasisIsNotInvented()
        {
            InvoiceDescriptor desc = _Load(AllowanceWithoutCodeAndBase);
            Assert.HasCount(1, desc.GetTradeAllowances());
            TradeAllowance allowance = desc.GetTradeAllowances()[0];
            Assert.IsNull(allowance.ReasonCode, "no reason code in the document, none must be invented (was 41)");
            Assert.IsNull(allowance.BasisAmount, "no base amount in the document, none must be invented (was 0.00)");
            Assert.AreEqual(10m, allowance.ActualAmount);
            Assert.AreEqual("Treuerabatt", allowance.Reason);

            string cii = _SaveAsCii(desc);
            StringAssert.DoesNotMatch(cii, new System.Text.RegularExpressions.Regex("<ram:ReasonCode>41</ram:ReasonCode>"));
            StringAssert.DoesNotMatch(cii, new System.Text.RegularExpressions.Regex("<ram:BasisAmount>0\\.00</ram:BasisAmount>"));
        }


        [TestMethod]
        public void ChargeWithoutReasonCodeAndBasisIsNotInvented()
        {
            InvoiceDescriptor desc = _Load(ChargeWithoutCodeAndBase);
            Assert.HasCount(1, desc.GetTradeCharges());
            TradeCharge charge = desc.GetTradeCharges()[0];
            Assert.IsNull(charge.ReasonCode);
            Assert.IsNull(charge.BasisAmount);
            Assert.AreEqual(5m, charge.ActualAmount);
        }


        [TestMethod]
        public void EmptyProjectReferenceGivesNoProject()
        {
            // the sample contains <cac:ProjectReference><cbc:ID/></cac:ProjectReference>
            InvoiceDescriptor desc = _Load(string.Empty);
            Assert.IsNull(desc.SpecifiedProcuringProject);
            StringAssert.DoesNotMatch(_SaveAsCii(desc), new System.Text.RegularExpressions.Regex("SpecifiedProcuringProject"));
        }


        [TestMethod]
        public void ProjectReferenceIsStillRead()
        {
            InvoiceDescriptor desc = _Load(string.Empty);
            string path = _makeSurePathIsCrossPlatformCompatible(@"..\..\..\..\demodata\xRechnung\xRechnung UBL.xml");
            string xml = File.ReadAllText(path, Encoding.UTF8).Replace("<cac:ProjectReference>\r\n      <cbc:ID/>", "<cac:ProjectReference>\r\n      <cbc:ID>PRJ-7</cbc:ID>")
                                                              .Replace("<cac:ProjectReference>\n      <cbc:ID/>", "<cac:ProjectReference>\n      <cbc:ID>PRJ-7</cbc:ID>");
            StringAssert.Contains(xml, "PRJ-7");
            using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(xml)))
            {
                desc = InvoiceDescriptor.Load(stream);
            }
            Assert.IsNotNull(desc.SpecifiedProcuringProject);
            Assert.AreEqual("PRJ-7", desc.SpecifiedProcuringProject.ID);
        }


        private InvoiceDescriptor _LoadWith(string anchor, string insertBefore)
        {
            string path = _makeSurePathIsCrossPlatformCompatible(@"..\..\..\..\demodata\xRechnung\xRechnung UBL.xml");
            string xml = File.ReadAllText(path, Encoding.UTF8).Replace("\r\n", "\n");
            int at = xml.IndexOf(anchor, System.StringComparison.Ordinal);
            Assert.IsGreaterThan(0, at, "sample must contain the anchor " + anchor);
            xml = xml.Insert(at, insertBefore);
            using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(xml)))
            {
                return InvoiceDescriptor.Load(stream);
            }
        }


        [TestMethod]
        public void PayeeNameIsReadFromPartyName()
        {
            // BR-17: the payee name (BT-59) is in cac:PartyName, the payee has no cac:PartyLegalEntity/cbc:RegistrationName
            InvoiceDescriptor desc = _LoadWith("   <cac:PaymentMeans>",
                "   <cac:PayeeParty>\n" +
                "      <cac:PartyName><cbc:Name>Beispiel Factoring GmbH</cbc:Name></cac:PartyName>\n" +
                "   </cac:PayeeParty>\n");
            Assert.IsNotNull(desc.Payee);
            Assert.AreEqual("Beispiel Factoring GmbH", desc.Payee.Name);
            StringAssert.Contains(_SaveAsCii(desc), "<ram:Name>Beispiel Factoring GmbH</ram:Name>");
        }


        [TestMethod]
        public void RegistrationNameStillWinsOverPartyName()
        {
            InvoiceDescriptor desc = _LoadWith("   <cac:PaymentMeans>",
                "   <cac:PayeeParty>\n" +
                "      <cac:PartyName><cbc:Name>Handelsname</cbc:Name></cac:PartyName>\n" +
                "      <cac:PartyLegalEntity><cbc:RegistrationName>Eingetragener Name</cbc:RegistrationName></cac:PartyLegalEntity>\n" +
                "   </cac:PayeeParty>\n");
            Assert.AreEqual("Eingetragener Name", desc.Payee.Name);
        }


        [TestMethod]
        public void TaxRepresentativeNameAndVatIdAreRead()
        {
            // BR-18 / BR-56: name (BT-62) and VAT identifier (BT-63) of the seller's tax representative
            InvoiceDescriptor desc = _LoadWith("   <cac:PaymentMeans>",
                "   <cac:TaxRepresentativeParty>\n" +
                "      <cac:PartyName><cbc:Name>Beispiel Steuervertretung GmbH</cbc:Name></cac:PartyName>\n" +
                "      <cac:PostalAddress>\n" +
                "         <cbc:StreetName>Musterweg 1</cbc:StreetName>\n" +
                "         <cbc:CityName>Musterstadt</cbc:CityName>\n" +
                "         <cbc:PostalZone>12345</cbc:PostalZone>\n" +
                "         <cac:Country><cbc:IdentificationCode>DE</cbc:IdentificationCode></cac:Country>\n" +
                "      </cac:PostalAddress>\n" +
                "      <cac:PartyTaxScheme>\n" +
                "         <cbc:CompanyID>DE999999999</cbc:CompanyID>\n" +
                "         <cac:TaxScheme><cbc:ID>VAT</cbc:ID></cac:TaxScheme>\n" +
                "      </cac:PartyTaxScheme>\n" +
                "   </cac:TaxRepresentativeParty>\n");
            Assert.IsNotNull(desc.SellerTaxRepresentative);
            Assert.AreEqual("Beispiel Steuervertretung GmbH", desc.SellerTaxRepresentative.Name);
            Assert.HasCount(1, desc.SellerTaxRepresentativeTaxRegistration);
            Assert.AreEqual("DE999999999", desc.SellerTaxRepresentativeTaxRegistration[0].No);
            Assert.AreEqual(TaxRegistrationSchemeID.VA, desc.SellerTaxRepresentativeTaxRegistration[0].SchemeID);

            string cii = _SaveAsCii(desc);
            StringAssert.Contains(cii, "<ram:Name>Beispiel Steuervertretung GmbH</ram:Name>");
            StringAssert.Contains(cii, "DE999999999");
        }


        [TestMethod]
        public void DocumentReferenceWithoutTypeCodeIsSupportingDocument()
        {
            // without cbc:DocumentTypeCode an additional document reference is a supporting document (BT-122) = 916
            InvoiceDescriptor desc = _LoadWith("   <cac:ProjectReference>",
                "   <cac:AdditionalDocumentReference>\n" +
                "      <cbc:ID>Anlage-1</cbc:ID>\n" +
                "   </cac:AdditionalDocumentReference>\n" +
                "   <cac:AdditionalDocumentReference>\n" +
                "      <cbc:ID>Objekt-7</cbc:ID>\n" +
                "      <cbc:DocumentTypeCode>130</cbc:DocumentTypeCode>\n" +
                "   </cac:AdditionalDocumentReference>\n");
            Assert.HasCount(2, desc.AdditionalReferencedDocuments);
            Assert.AreEqual(AdditionalReferencedDocumentTypeCode.ReferenceDocument, desc.AdditionalReferencedDocuments[0].TypeCode);
            Assert.AreEqual(AdditionalReferencedDocumentTypeCode.InvoiceDataSheet, desc.AdditionalReferencedDocuments[1].TypeCode);
            StringAssert.Contains(_SaveAsCii(desc), "<ram:TypeCode>916</ram:TypeCode>");
        }


        [TestMethod]
        public void LineDocumentReferenceStaysOnItsLine()
        {
            InvoiceDescriptor desc = _LoadWith("      <cac:Item>\n         <cbc:Description>Leimbinder",
                "      <cac:DocumentReference>\n" +
                "         <cbc:ID>Ref-Pos-0</cbc:ID>\n" +
                "      </cac:DocumentReference>\n");
            var lines = desc.GetTradeLineItems();
            Assert.HasCount(1, lines[0].GetAdditionalReferencedDocuments());
            Assert.AreEqual("Ref-Pos-0", lines[0].GetAdditionalReferencedDocuments()[0].ID);
            for (int i = 1; i < lines.Count; i++)
            {
                Assert.IsEmpty(lines[i].GetAdditionalReferencedDocuments(), $"line {i} must not get the reference of line 0");
            }
        }
    }
}
