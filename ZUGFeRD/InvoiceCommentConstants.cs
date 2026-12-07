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
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;


namespace s2industries.ZUGFeRD
{    
    internal class InvoiceCommentConstants
    {
        internal static string IncludedSupplyChainTradeLineItemComment = "Line item";
        internal static string NetPriceProductTradePriceComment = "Net price";
        internal static string SpecifiedTradeSettlementLineMonetarySummationComment = "Line totals";
        internal static string ApplicableHeaderTradeAgreementComment = "Agreement data such as buyer, seller etc.";
        internal static string BuyerReferenceComment = "Buyer reference or Leitweg-ID";
        internal static string SellerTradePartyComment = "Seller";
        internal static string BuyerTradePartyComment = "Buyer";
        internal static string BuyerOrderReferencedDocumentComment = "Purchase order";
        internal static string ApplicableHeaderTradeDeliveryComment = "Delivery data including a different delivery address";
        internal static string DespatchAdviceReferencedDocumentComment = "Delivery note";
        internal static string ApplicableHeaderTradeSettlementComment = "Document data";
        internal static string SpecifiedTradeSettlementPaymentMeansComment = "Payment means with payment details";
        internal static string ApplicableTradeTaxComment = "Tax breakdown per tax rate for the document";
        internal static string SpecifiedTradeSettlementHeaderMonetarySummationComment = "Document totals";
    }
}
