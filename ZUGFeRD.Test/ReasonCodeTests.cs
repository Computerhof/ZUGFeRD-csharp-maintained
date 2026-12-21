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

namespace s2industries.ZUGFeRD.Test
{
    /// <summary>
    /// An allowance or charge without a reason code (BT-98/BT-105, BT-140/BT-145) must be read as "no code",
    /// not as the first value of the code list (41 for allowances, AA for charges).
    /// </summary>
    [TestClass]
    public class ReasonCodeTests : TestBase
    {
        private static InvoiceDescriptor _RoundTrip(InvoiceDescriptor desc, ZUGFeRDVersion version, Profile profile, ZUGFeRDFormats format)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                desc.Save(stream, version, profile, format);
                stream.Position = 0;
                return InvoiceDescriptor.Load(stream);
            }
        }


        [TestMethod]
        [DataRow(ZUGFeRDVersion.Version23, Profile.Extended, ZUGFeRDFormats.CII)]
        [DataRow(ZUGFeRDVersion.Version23, Profile.Comfort, ZUGFeRDFormats.CII)]
        [DataRow(ZUGFeRDVersion.Version23, Profile.XRechnung, ZUGFeRDFormats.UBL)]
        [DataRow(ZUGFeRDVersion.Version20, Profile.Extended, ZUGFeRDFormats.CII)]
        public void MissingReasonCodeStaysEmpty(ZUGFeRDVersion version, Profile profile, ZUGFeRDFormats format)
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            desc.AddTradeAllowance(100m, CurrencyCodes.EUR, 5m, "Allowance without code", TaxTypes.VAT, TaxCategoryCodes.S, 19m);
            desc.AddTradeAllowance(100m, CurrencyCodes.EUR, 3m, "Allowance with code", TaxTypes.VAT, TaxCategoryCodes.S, 19m, AllowanceReasonCodes.Discount);
            desc.AddTradeCharge(100m, CurrencyCodes.EUR, 4m, "Charge without code", TaxTypes.VAT, TaxCategoryCodes.S, 19m);
            desc.AddTradeCharge(100m, CurrencyCodes.EUR, 2m, "Charge with code", TaxTypes.VAT, TaxCategoryCodes.S, 19m, ChargeReasonCodes.FreightService);
            desc.TradeLineItems[0].AddSpecifiedTradeAllowance(CurrencyCodes.EUR, 10m, 1m, "Line allowance without code");
            desc.TradeLineItems[0].AddSpecifiedTradeCharge(CurrencyCodes.EUR, 10m, 1m, "Line charge without code");

            InvoiceDescriptor loaded = _RoundTrip(desc, version, profile, format);

            Assert.IsNull(loaded.GetTradeAllowances().Single(a => a.Reason == "Allowance without code").ReasonCode);
            Assert.AreEqual(AllowanceReasonCodes.Discount, loaded.GetTradeAllowances().Single(a => a.Reason == "Allowance with code").ReasonCode);
            Assert.IsNull(loaded.GetTradeCharges().Single(c => c.Reason == "Charge without code").ReasonCode);
            Assert.AreEqual(ChargeReasonCodes.FreightService, loaded.GetTradeCharges().Single(c => c.Reason == "Charge with code").ReasonCode);

            if (version == ZUGFeRDVersion.Version20)
            {
                return; // the 2.0 reader does not read line-level allowances and charges (BG-27/BG-28) at all
            }

            TradeLineItem line = loaded.TradeLineItems[0];
            Assert.IsNull(line.GetSpecifiedTradeAllowances().Single(a => a.Reason == "Line allowance without code").ReasonCode);
            Assert.IsNull(line.GetSpecifiedTradeCharges().Single(c => c.Reason == "Line charge without code").ReasonCode);
        }
    }
}
