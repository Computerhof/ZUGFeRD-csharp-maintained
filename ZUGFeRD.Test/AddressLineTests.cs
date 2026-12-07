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
using System.Xml;

namespace s2industries.ZUGFeRD.Test
{
    /// <summary>
    /// EN 16931: LineOne is the street (BT-35), LineTwo the additional line (BT-36) (maintenance fork, #7).
    /// </summary>
    [TestClass]
    public class AddressLineTests : TestBase
    {
        private const string Ram = "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100";
        private const string Ram12 = "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:12";


        private static XmlDocument _Save(InvoiceDescriptor desc, ZUGFeRDVersion version, Profile profile)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                desc.Save(stream, version, profile);
                stream.Position = 0;
                XmlDocument doc = new XmlDocument();
                doc.Load(stream);
                return doc;
            }
        }


        private static string _Line(XmlDocument doc, string ns, string party, string line)
        {
            XmlNamespaceManager nsmgr = new XmlNamespaceManager(doc.NameTable);
            nsmgr.AddNamespace("ram", ns);
            return doc.SelectSingleNode($"//ram:{party}/ram:PostalTradeAddress/ram:{line}", nsmgr)?.InnerText;
        }


        [TestMethod]
        [DataRow(ZUGFeRDVersion.Version23, Profile.Comfort, Ram)]
        [DataRow(ZUGFeRDVersion.Version20, Profile.Comfort, Ram)]
        [DataRow(ZUGFeRDVersion.Version1, Profile.Comfort, Ram12)]
        public void StreetIsLineOneAndAdditionalLineIsLineTwo(ZUGFeRDVersion version, Profile profile, string ns)
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            desc.Seller.Street = "Musterweg 1";
            desc.Seller.Street2 = "Gebäude B";

            XmlDocument doc = _Save(desc, version, profile);
            Assert.AreEqual("Musterweg 1", _Line(doc, ns, "SellerTradeParty", "LineOne"));
            Assert.AreEqual("Gebäude B", _Line(doc, ns, "SellerTradeParty", "LineTwo"));

            using (MemoryStream stream = new MemoryStream())
            {
                desc.Save(stream, version, profile);
                stream.Position = 0;
                InvoiceDescriptor loaded = InvoiceDescriptor.Load(stream);
                Assert.AreEqual("Musterweg 1", loaded.Seller.Street);
                Assert.AreEqual("Gebäude B", loaded.Seller.Street2);
            }
        }


        [TestMethod]
        public void SingleStreetStaysLineOne()
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            desc.Seller.Street = "Musterweg 1";
            desc.Seller.Street2 = null;
            desc.Seller.ContactName = null;

            XmlDocument doc = _Save(desc, ZUGFeRDVersion.Version23, Profile.Comfort);
            Assert.AreEqual("Musterweg 1", _Line(doc, Ram, "SellerTradeParty", "LineOne"));
            Assert.IsNull(_Line(doc, Ram, "SellerTradeParty", "LineTwo"));
        }


        [TestMethod]
        public void UblStreetBecomesLineOneInCii()
        {
            string path = _makeSurePathIsCrossPlatformCompatible(@"..\..\..\..\demodata\xRechnung\xRechnung UBL.xml");
            string xml = File.ReadAllText(path, System.Text.Encoding.UTF8);
            XmlDocument ubl = new XmlDocument();
            ubl.LoadXml(xml);
            XmlNamespaceManager nsmgr = new XmlNamespaceManager(ubl.NameTable);
            nsmgr.AddNamespace("cac", "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2");
            nsmgr.AddNamespace("cbc", "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2");
            XmlNode address = ubl.SelectSingleNode("//cac:AccountingSupplierParty/cac:Party/cac:PostalAddress", nsmgr);
            XmlNode street = address.SelectSingleNode("cbc:StreetName", nsmgr);
            XmlElement additional = ubl.CreateElement("cbc", "AdditionalStreetName", "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2");
            additional.InnerText = "Hinterhaus";
            address.InsertAfter(additional, street);

            InvoiceDescriptor desc;
            using (MemoryStream stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(ubl.OuterXml)))
            {
                desc = InvoiceDescriptor.Load(stream);
            }

            XmlDocument cii = _Save(desc, ZUGFeRDVersion.Version23, Profile.Comfort);
            Assert.AreEqual(street.InnerText, _Line(cii, Ram, "SellerTradeParty", "LineOne"));
            Assert.AreEqual("Hinterhaus", _Line(cii, Ram, "SellerTradeParty", "LineTwo"));
        }
    }
}
