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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace s2industries.ZUGFeRD
{
    /// <summary>
    /// Sources:
    /// https://service.unece.org/trade/untdid/d21a/tred/tred1153.htm
    /// and
    /// https://www.xrepository.de/details/urn:xoev-de:kosit:codeliste:untdid.1153_3#version
    /// </summary>
    public enum ReferenceTypeCodes
    {
        /// <summary>
        /// Order confirmation number
        /// </summary>
        AAA,

        /// <summary>
        /// Proforma invoice
        /// </summary>
        AAB,

        /// <summary>
        /// Quotation number
        /// </summary>
        AAG,

        /// <summary>
        /// Delivery order number
        /// </summary>
        AAJ,

        /// <summary>
        /// Drawing number
        /// </summary>
        AAL,

        /// <summary>
        /// Waybill number
        /// </summary>
        AAM,

        /// <summary>
        /// Transport document number
        ///
        /// Reference to a transport document, assigned by the carrier or its agent. (e.g.
        /// parcel service delivery no.)
        /// </summary>
        AAS,

        /// <summary>
        /// Declarant's Customs identity number
        /// 
        /// Reference to the party whose posted bond or security is
        /// being declared in order to accept responsibility for a
        /// goods declaration and the applicable duties and taxes.
        /// </summary>
        ABP,

        /// <summary>
        /// Customs declaration number
        /// </summary>
        ABT,

        /// <summary>
        /// Vehicle licence number
        ///
        /// Number of the licence issued for a vehicle by an agency of government.
        /// </summary>
        ABZ,

        /// <summary>
        /// Project specification number
        /// </summary>
        AER,

        /// <summary>
        /// Complaint number
        /// </summary>
        AGG,

        /// <summary>
        /// Agreement number
        /// </summary>
        AJS,

        /// <summary>
        /// Vehicle Identification Number (VIN)
        ///
        /// The identification number which uniquely distinguishes one vehicle from another through the lifespan of the vehicle.
        /// </summary>
        AKG,

        /// <summary>
        /// Return notice number
        ///
        /// Reference number for a return notice. (e.g. return number)
        /// </summary>
        ALQ,

        /// <summary>
        /// Goods receipt notice number
        /// </summary>
        ALO,

        /// <summary>
        /// Stock report no. For inventory differences in the calculation
        /// </summary>
        API,

        /// <summary>
        /// Reference number for the proof of delivery
        /// </summary>
        ASI,

        /// <summary>
        /// Collection reference
        /// </summary>
        AUD,

        /// <summary>
        /// Net area supplier reference
        /// A reference identifying a supplier within a net area.
        /// </summary>
        AUT,

        /// <summary>
        /// Original document number
        /// </summary>
        AWR,

        /// <summary>
        /// Current opening meter reading
        /// (e.g. odometer reading of a vehicle)
        /// </summary>
        BA,

        /// <summary>
        /// Blanket order number
        /// </summary>
        BO,

        /// <summary>
        /// Contract number (buyer)
        ///
        /// Reference number assigned by the buyer to a contract (e.g. agreement number)
        /// </summary>
        BC,

        /// <summary>
        /// Credit note
        /// </summary>
        CD,

        /// <summary>
        /// Debit note
        /// </summary>
        DL,

        /// <summary>
        ///  Delivery note number
        /// </summary>
        DQ,

        /// <summary>
        /// Invoice document identifier
        /// [1334]
        /// Reference number to identify an invoice.
        /// </summary>
        IV,

        /// <summary>
        /// Meter number
        ///
        /// e.g. metering point designation
        /// </summary>
        MG,

        /// <summary>
        /// Previous invoice number
        /// </summary>
        OI,

        /// <summary>
        /// Order document identifier, buyer assigned
        /// [1022] 
        /// Identifier assigned by the buyer to an order.
        /// </summary>
        ON,

        /// <summary>
        /// Price list
        /// </summary>
        PL,

        /// <summary>
        /// Packing list number
        /// </summary>
        PK,

        /// <summary>
        /// Purchase order response
        /// </summary>
        POR,

        /// <summary>
        /// Purchase order change
        /// </summary>
        PP,

        /// <summary>
        /// Serial number
        /// </summary>
        SE,

        /// <summary>
        /// Transport order number
        /// </summary>
        TIN,

        /// <summary>
        /// Order number (supplier)
        /// </summary>
        VN,

        /// <summary>
        /// Lot/batch number (UNTDID 1153 BT); appended at the end so the numeric values of the other codes stay the same
        /// </summary>
        BT
    }
}
