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
using System.IO;
using System.Linq;
using System.Xml;

namespace s2industries.ZUGFeRD.Test
{
    /// <summary>
    /// Reading and writing an invoice must not add values that were not in it.
    /// </summary>
    [TestClass]
    public class InventedValueTests : TestBase
    {
        private static byte[] _Save(InvoiceDescriptor desc, Profile profile)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                desc.Save(stream, ZUGFeRDVersion.Version23, profile, ZUGFeRDFormats.CII);
                return stream.ToArray();
            }
        }


        [TestMethod]
        public void HeaderAccountingAccountWithoutTypeCodeStaysWithoutTypeCode()
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            desc.AddReceivableSpecifiedTradeAccountingAccount("CC-4711");

            InvoiceDescriptor loaded = InvoiceDescriptor.Load(new MemoryStream(_Save(desc, Profile.Extended)));
            ReceivableSpecifiedTradeAccountingAccount account = loaded.GetReceivableSpecifiedTradeAccountingAccounts().Single(a => a.TradeAccountID == "CC-4711");
            Assert.IsNull(account.TradeAccountTypeCode);

            XmlDocument doc = new XmlDocument();
            doc.Load(new MemoryStream(_Save(loaded, Profile.Extended)));
            Assert.IsNull(doc.SelectSingleNode("//*[local-name()='ReceivableSpecifiedTradeAccountingAccount']/*[local-name()='TypeCode']"));
        }


        [TestMethod]
        public void HeaderAccountingAccountTypeCodeRoundTrips()
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            desc.AddReceivableSpecifiedTradeAccountingAccount("CC-4712", AccountingAccountTypeCodes.Cost_Accounting);

            InvoiceDescriptor loaded = InvoiceDescriptor.Load(new MemoryStream(_Save(desc, Profile.Extended)));
            Assert.AreEqual(AccountingAccountTypeCodes.Cost_Accounting,
                loaded.GetReceivableSpecifiedTradeAccountingAccounts().Single(a => a.TradeAccountID == "CC-4712").TradeAccountTypeCode);
        }


        [TestMethod]
        public void XRechnungPaymentTermsWithoutTextWriteNoEmptyDescription()
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            desc.ClearTradePaymentTerms();
            desc.AddTradePaymentTerms(null, new DateTime(2027, 4, 4));

            XmlDocument doc = new XmlDocument();
            doc.Load(new MemoryStream(_Save(desc, Profile.XRechnung)));
            XmlNode terms = doc.SelectSingleNode("//*[local-name()='SpecifiedTradePaymentTerms']");
            Assert.IsNotNull(terms);
            Assert.IsNull(terms.SelectSingleNode("*[local-name()='Description']"));
            StringAssert.Contains(terms.InnerText, "20270404");
        }
    }
}
