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
using System.Linq;
using System.Xml;
using System.Xml.Schema;

namespace s2industries.ZUGFeRD.Test
{
    /// <summary>
    /// Invoiced quantity (BT-129) and net price (BT-146) are optional in EXTENDED, e.g. on GROUP lines that only carry a
    /// line total for their sub-lines. An absent value must stay absent: no invented 0 and no empty unitCode.
    /// </summary>
    [TestClass]
    public class GroupLineTests : TestBase
    {
        private static InvoiceDescriptor _InvoiceWithGroupLine()
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            TradeLineItem group = desc.AddTradeLineItem(lineID: "G1", name: "Site clearance", netUnitPrice: 0m, unitCode: QuantityCodes.H87,
                lineTotalAmount: 300m, categoryCode: TaxCategoryCodes.S, taxPercent: 19m);
            group.BilledQuantity = null;
            group.NetUnitPrice = null;
            group.UnitCode = null;
            group.SetLineStatusReason(LineStatusReasonCodes.GROUP);
            return desc;
        }


        private static XmlDocument _Save(InvoiceDescriptor desc)
        {
            XmlDocument doc = new XmlDocument();
            using (MemoryStream stream = new MemoryStream())
            {
                desc.Save(stream, ZUGFeRDVersion.Version23, Profile.Extended, ZUGFeRDFormats.CII);
                stream.Position = 0;
                doc.Load(stream);
            }
            return doc;
        }


        private static XmlNode _GroupLine(XmlDocument doc)
        {
            XmlNamespaceManager nsmgr = new XmlNamespaceManager(doc.NameTable);
            nsmgr.AddNamespace("ram", "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100");
            return doc.SelectSingleNode("//ram:IncludedSupplyChainTradeLineItem[ram:AssociatedDocumentLineDocument/ram:LineID='G1']", nsmgr);
        }


        [TestMethod]
        public void GroupLineWithoutQuantityAndPriceIsWrittenWithoutThem()
        {
            XmlNode line = _GroupLine(_Save(_InvoiceWithGroupLine()));

            Assert.IsNotNull(line);
            Assert.IsNull(line.SelectSingleNode(".//*[local-name()='BilledQuantity']"));
            Assert.IsNull(line.SelectSingleNode(".//*[local-name()='NetPriceProductTradePrice']"));
            Assert.IsNull(line.SelectSingleNode(".//@unitCode[.='']"));
            StringAssert.Contains(line.SelectSingleNode(".//*[local-name()='LineTotalAmount']").InnerText, "300");
        }


        [TestMethod]
        public void GroupLineIsValidAgainstZugferd26ExtendedSchema()
        {
            XmlDocument doc = _Save(_InvoiceWithGroupLine());
            string path = _makeSurePathIsCrossPlatformCompatible(@"..\..\..\..\documentation\zugferd260\Schema\4_Factur-X_1.10.0_EXTENDED\Factur-X_1.10.0_EXTENDED.xsd");
            XmlSchemaSet schemas = new XmlSchemaSet { XmlResolver = new XmlUrlResolver() };
            schemas.Add(null, path);
            doc.Schemas.Add(schemas);
            List<string> errors = new List<string>();
            doc.Validate((sender, args) => errors.Add(args.Severity + ": " + args.Message));
            Assert.IsEmpty(errors, String.Join(Environment.NewLine, errors));
        }


        [TestMethod]
        public void AbsentQuantityAndPriceAreReadAsAbsent()
        {
            InvoiceDescriptor loaded;
            using (MemoryStream stream = new MemoryStream())
            {
                _InvoiceWithGroupLine().Save(stream, ZUGFeRDVersion.Version23, Profile.Extended, ZUGFeRDFormats.CII);
                stream.Position = 0;
                loaded = InvoiceDescriptor.Load(stream);
            }

            TradeLineItem group = loaded.TradeLineItems.Single(i => i.AssociatedDocument.LineID == "G1");
            Assert.IsNull(group.BilledQuantity);
            Assert.IsNull(group.NetUnitPrice);
            Assert.AreEqual(300m, group.LineTotalAmount);
            Assert.AreEqual(LineStatusReasonCodes.GROUP, group.AssociatedDocument.LineStatusReasonCode);

            // ordinary lines keep their values
            TradeLineItem first = loaded.TradeLineItems.First();
            Assert.IsNotNull(first.BilledQuantity);
            Assert.IsNotNull(first.NetUnitPrice);
        }
    }
}
