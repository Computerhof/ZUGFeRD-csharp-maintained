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

namespace s2industries.ZUGFeRD
{
    /// <summary>
    /// ISO Quantity Codes
    ///
    /// Official reference:
    /// https://unece.org/trade/uncefact/cl-recommendations
    /// (Rec 20)
    ///
    /// See ee also
    /// http://www.robert-kuhlemann.de/iso_masseinheiten.htm
    ///
    /// Rec 21 source:
    /// https://docs.peppol.eu/poacc/billing/3.0/codelist/UNECERec20/
    /// (starting with X, length of 3)
    /// </summary>
    public enum QuantityCodes
    {
        /// <summary>
        /// megajoule
        /// </summary>
        [EnumStringValue("3B")]
        _3B,

        /// <summary>
        /// part per million
        /// </summary>
        [EnumStringValue("59")]
        _59,
		
		/// <summary>
        /// batch
        /// </summary>
        [EnumStringValue("5B")]
        _5B,

        /// <summary>
        /// Bulk pack
        /// </summary>
        [EnumStringValue("AB")]
        AB,

        /// <summary>
        /// activity
        /// </summary>
        ACT,

        /// <summary>
        /// millisecond
        /// </summary>
        C26,

        /// <summary>
        /// one (piece)
        ///
        /// Previously, PCE was also used. This has been removed.
        /// </summary>
        [EnumStringValue("C62", "PCE")]
        C62,

        /// <summary>
        /// degree Celsius
        /// </summary>
        CEL,

        /// <summary>
        /// centigram
        /// </summary>
        [EnumStringValue("CGM")]
        CGM,

        /// <summary>
        /// hundred leave; 100 leaves
        /// A unit of count defining the number of leaves, expressed in units of one hundred leaves.
        /// </summary>
        CLF,

        /// <summary>
        /// centilitre
        /// </summary>
        CLT,

        /// <summary>
        /// square centimetre
        /// </summary>
        CMK,

        /// <summary>
        /// cubic centimetre
        /// </summary>
        CMQ,

        /// <summary>
        /// hundred pack
        /// A unit of count defining the number of hundred-packs (hundred-pack: set of one hundred items packaged together).
        /// </summary>
        CNP,

        /// <summary>
        /// volt - ampere
        /// </summary>
        D46,

        /// <summary>
        /// day
        /// </summary>
        DAY,

        /// <summary>
        /// decilitre
        /// </summary>
        DLT,

        /// <summary>
        /// square decimetre
        /// </summary>
        DMK,

        /// <summary>
        /// cubic decimetre
        /// </summary>
        DMQ,

        /// <summary>
        /// decimetre
        /// </summary>
        DMT,

        /// <summary>
        /// each: A unit of count defining the number of items regarded as separate units.
        /// </summary>
        EA,
		
	    /// <summary>
        /// foot
        /// </summary>
        FOT,	

        /// <summary>
        /// gigajoule
        /// </summary>
        GV,

        /// <summary>
        /// Piece: A unit of count defining the number of pieces (piece: a single item, article or exemplar).
        /// </summary>
        /// <seealso cref="QuantityCodes.C62"/>
        H87,

        /// <summary>
        /// square hectometre
        /// Abbreviation: ha
        /// </summary>
        [EnumStringValue("H18", "HAR")]
        H18,

        /// <summary>
        /// hectolitre
        /// </summary>
        HLT,

        /// <summary>
        /// hour
        /// </summary>
        HUR,

        /// <summary>
        /// person
        /// A unit of count defining the number of persons.
        /// </summary>
        IE,
		
        /// <summary>
        /// hundred metre
        /// </summary>
		JPS,
		
		/// <summary>
        /// kilolitre
        /// </summary>
		K6,

        /// <summary>
        /// lux
        /// </summary>
        LUX,

        /// <summary>
        /// kilowatt demand
        /// A unit of measure defining the power load measured at predetermined intervals.
        /// </summary>
        K1,

        /// <summary>
        /// kilovolt ampere reactive hour
        /// A unit of measure defining the accumulated reactive energy equal to one kilovolt ampere of reactive power per hour.
        /// </summary>
        K3,

        /// <summary>
        /// standard acceleration of free fall
        /// </summary>
        K40,

        /// <summary>
        /// kilogram
        /// Abbreviation: kg
        /// </summary>
        KGM,

        /// <summary>
        /// kilojoule
        /// </summary>
        KJO,

        /// <summary>
        /// kilovar
        /// Abbreviation: kVAR
        /// </summary>
        KVR,

        /// <summary>
        /// Hundred
        /// </summary>
        CEN,

        /// <summary>
        /// centimetre
        /// Abbreviation: cm
        /// </summary>
        CMT,

        /// <summary>
        /// kilometre
        /// Abbreviation: km (Rec20r13) for XRechnung
        /// </summary>
        [EnumStringValue("KMT", "KTM")]
        KMT,

        /// <summary>
        /// kilowatt hour
        /// Abbreviation: kWh
        /// </summary>
        KWH,

        /// <summary>
        /// kilowatt
        /// Abbreviation: kW
        /// </summary>
        KWT,

        /// <summary>
        /// pound
        /// </summary>
        LBR,

        /// <summary>
        /// length
        /// </summary>
        LN,

        /// <summary>
        /// lump sum
        /// </summary>
        LS,

        /// <summary>
        /// litre
        /// Abbreviation: l
        /// </summary>
        LTR,

        /// <summary>
        /// megavolt ampere reactive hour
        /// A unit of electrical reactive power defining the total amount of reactive power across a power system.
        /// </summary>
        MAH,

        /// <summary>
        /// megawatt
        /// A unit of power defining the rate of energy transferred or consumed when a current of 1000 amperes flows due to a potential of 1000 volts at unity power factor.
        /// </summary>
        MAW,

        /// <summary>
        /// millibar
        /// </summary>
        MBR,

        /// <summary>
        /// minute
        /// Abbreviation: min
        /// </summary>
        MIN,

        /// <summary>
        /// square millimetre
        /// Abbreviation: mm^2
        /// </summary>
        MMK,

        /// <summary>
        /// millimetre
        /// Abbreviation: mm
        /// </summary>
        MMT,

        /// <summary>
        /// square metre
        /// Abbreviation: m^2
        /// </summary>
        MTK,

        /// <summary>
        /// cubic metre
        /// Abbreviation: m^3
        /// </summary>
        MTQ,

        /// <summary>
        /// metre
        /// Abbreviation: m
        /// </summary>
        MTR,

        /// <summary>
        /// megawatt hour (1000 kW.h)
        /// Abbreviation: MWh
        /// </summary>
        MWH,

        /// <summary>
        /// Square Metre Day
        /// </summary>
        MKD,

        /// <summary>
        /// Square Metre Month
        /// </summary>
        MKM,

        /// <summary>
        /// Square Metre Week
        /// </summary>
        MKW,

        /// <summary>
        /// cubic millimetre
        /// </summary>
        MMQ,

        /// <summary>
        /// Cubic Metre Day
        /// </summary>
        MQD,

        /// <summary>
        /// cubic metre per hour
        /// </summary>
        MQH,

        /// <summary>
        /// Cubic Metre Month
        /// </summary>
        MQM,

        /// <summary>
        /// cubic metre per second
        /// </summary>
        MQS,

        /// <summary>
        /// Cubic Metre Week
        /// </summary>
        MQW,

        /// <summary>
        /// number of articles
        /// </summary>
        NAR,

        /// <summary>
        /// number of packs
        /// A unit of count defining the number of packs (pack: a collection of objects packaged together).
        /// </summary>
        NMP,

        /// <summary>
        /// percent
        /// Abbreviation: %
        /// </summary>
        P1,

        /// <summary>
        /// Pair
        /// </summary>
        /// <remarks>
        /// A unit of count defining the number of pairs (pair: item described by two's).
        ///
        /// Previously, NPR was used to indicate pairs. This has been removed.
        /// </remarks>
        [EnumStringValue("PR")]
        PR,

        /// <summary>
        /// Set
        /// Abbreviation: set(s)
        /// </summary>
        SET,

        /// <summary>
        /// tonne (metric ton)
        /// Abbreviation: t
        /// </summary>
        TNE,

        /// <summary>
        /// week
        /// </summary>
        WEE,

        /// <summary>
        /// month
        /// </summary>
        MON,

        /// <summary>
        /// year
        /// </summary>
        ANN,

        /// <summary>
        /// Quarter (of a year)
        /// </summary>
        QAN,
		
		/// <summary>
        /// ream
        /// </summary>
        RM,

        /// <summary>
        /// Half (of a year)
        /// </summary>
        SAN,

        /// <summary>
        /// second
        /// </summary>
        SEC,

        /// <summary>
        /// Ten pack
        /// </summary>
        TP,

        /// <summary>
        /// bundle
        /// </summary>
        XBE,

        /// <summary>
        /// bottle
        /// Previously, BO was also used. This has been removed.
        /// </summary>
        /// <remarks>
        /// Bottle, non-protected, cylindrical
        /// A narrow-necked cylindrical shaped vessel without external protective packing material
        /// </remarks>
        [EnumStringValue("XBO", "BO")]
        XBO,

        /// <summary>
        /// carton
        /// Previously, CT was also used. This has been removed.
        /// </summary>
        [EnumStringValue("XCT", "CT")]
        XCT,

        /// <summary>
        /// pallet
        /// Previously, PX was also used. This has been removed.
        /// </summary>
        /// <remarks>
        /// Platform or open-ended box, usually made of wood, on which goods are retained for ease of mechanical handling during transport and storage.
        /// </remarks>
        [EnumStringValue("XPX", "PX")]
        XPX,

        /// <summary>
        /// rod
        /// </summary>
        XRD,

        /// <summary>
        /// Bottlecrate / bottlerack
        /// Previously, BC was also used. This has been removed.
        /// </summary>
        [EnumStringValue("XBC", "BC")]
        XBC,

        /// <summary>
        /// board
        /// </summary>
        XBD,

        /// <summary>
        /// thousand pieces
        /// </summary>
        /// <remarks>
        /// A unit of count defining the number of pieces in multiples of 1000 (piece: a single item, article or exemplar).
        /// </remarks>
        T3,

        /// <summary>
        /// package
        /// </summary>
        /// <remarks>
        /// Standard packaging unit
        /// </remarks>
        XPK,

        /// <summary>
        /// are
        /// Abbreviation: a
        /// </summary>
        /// <remarks>
        /// 100 m^2
        /// </remarks>
        FF,

        /// <summary>
        /// roll
        /// </summary>
        XRO,

        /// <summary>
        /// tin
        /// </summary>
        XTN,

        /// <summary>
        /// canister
        /// </summary>
        XCI,

        /// <summary>
        /// Tube
        /// </summary>
        XTU,

        /// <summary>
        /// bag
        /// </summary>
        XBG,

        /// <summary>
        /// sheet (paper)
        /// </summary>
        XST,

        /// <summary>
        /// sack
        /// </summary>
        XSA,

        /// <summary>
        /// barrel
        /// </summary>
        XBA,

        /// <summary>
        /// bucket
        /// </summary>
        XBJ,

        /// <summary>
        /// gram
        /// </summary>
        GRM,

        /// <summary>
        /// Kit
        /// </summary>
        KT,

        /// <summary>
        /// Piece
        /// A loose or unpacked article.
        /// </summary>
        XPP,

        /// <summary>
        /// Box
        /// </summary>
        XBX,

        /// <summary>
        /// Drum
        /// </summary>
        XDR,

        /// <summary>
        /// Crate
        /// </summary>
        XCR,

        /// <summary>
        /// Cup
        /// </summary>
        XCU,

        /// <summary>
        /// block
        /// </summary>
        [EnumStringValue("XOK", "D64")]
        XOK,

        /// <summary>
        ///  Tray
        /// </summary>
        XPU,

        /// <summary>
        /// Container
        /// Chest
        /// </summary>
        XCH,

        /// <summary>
        /// Basket
        /// </summary>
        XBK,

        /// <summary>
        /// Mat
        /// </summary>
        XMT,

        /// <summary>
        /// decitonne
        /// </summary>
        DTN,

        /// <summary>
        /// portion
        /// </summary>
        /// <remarks>
        /// A quantity of allowance of food allotted to, or enough for, one person.
        /// </remarks>
        PTN,

        /// <summary>
        /// microcurie
        /// Abbreviation: µCi
        /// </summary>
        M5,

        /// <summary>
        /// microlitre
        /// Abbreviation: µl
        /// </summary>
        [EnumStringValue("4G")]
        _4G,

        /// <summary>
        /// megabecquerel
        /// Abbreviation: MBq
        /// </summary>
        [EnumStringValue("4N")]
        _4N,

        /// <summary>
        /// microgram
        /// Abbreviation: µg
        /// </summary>
        MC,

        /// <summary>
        /// micromole
        /// Abbreviation: µmol
        /// </summary>
        FH,

        /// <summary>
        /// becquerel
        /// Abbreviation: Bq
        /// </summary>
        BQL,

        /// <summary>
        /// curie
        /// Abbreviation: Ci
        /// </summary>
        CUR,

        /// <summary>
        /// millicurie
        /// Abbreviation: mCi
        /// </summary>
        MCU,

        /// <summary>
        /// milligram
        /// Abbreviation: mg
        /// </summary>
        MGM,

        /// <summary>
        /// millilitre
        /// Abbreviation: ml
        /// </summary>
        MLT,

        /// <summary>
        /// nanomole
        /// Abbreviation: nmol
        /// </summary>
        Z9,

        /// <summary>
        /// Packet
        /// </summary>
        XPA,

        /// <summary>
        /// Service
        /// </summary>
        /// <remarks>
        /// Services offered with no time frame specified
        /// </remarks>
        E48,

        /// <summary>
        /// page - hardcopy
        /// </summary>
        QB,

        /// <summary>
        /// page
        /// </summary>
        ZP,

        /// <summary>
        /// Mutually Defined
        /// </summary>
        ZZ,

        /// <summary>
        /// Metric Carat
        /// </summary>
        /// <remarks>
        /// Unit for the mass of gemstones. Abbreviation Kt or ct (not a legal unit symbol)
        /// </remarks>
        CTM,

        /// <summary>
        /// Ampoule, non-protected
        /// </summary>
        XAM,

        /// <summary>
        /// Ampoule, protected
        /// </summary>
        XAP,

        /// <summary>
        /// Balloon, non-protected
        /// </summary>
        XBF,

        /// <summary>
        /// Can, rectangular
        /// </summary>
        XCA,

        /// <summary>
        /// Cask
        /// </summary>
        XCK,

        /// <summary>
        /// Cartridge
        /// Package containing a charge such as propelling explosive for firearms or ink toner for a printer.
        /// </summary>
        XCQ,

        /// <summary>
        /// Case
        /// </summary>
        XCS,

        /// <summary>
        /// Can, cylindrical
        /// </summary>
        XCX,

        /// <summary>
        /// Flask
        /// </summary>
        XFL,

        /// <summary>
        /// Receptacle, glass
        /// Containment vessel made of glass for retaining substances or articles.
        /// </summary>
        XGR,

        /// <summary>
        /// Unpacked or unpackaged
        /// </summary>
        XNE,

        /// <summary>
        /// Container, outer
        /// A type of containment box that serves as the outer shipping container, not otherwise specified as transport equipment.
        /// </summary>
        XOU,
		
		/// <summary>
        /// Pouch
        /// </summary>
        XPO,

        /// <summary>
        /// Pot
        /// </summary>
        XPT,

        /// <summary>
        /// Spool
        /// </summary>
        XSO,
		
		/// <summary>
        /// Bag, plastics film 
        /// </summary>
        XXD,
        
        /// <summary>
        /// Pallet, wooden
        /// </summary>
        X8A,

        /// <summary>
        /// Crate, multiple layer, cardboard
        /// </summary>
        XDC,

        /// <summary>
        /// Cage, roll
        /// </summary>
        XCW,

        /// <summary>
        /// Sack, multi-wall
        /// </summary>
        XMS,
		
		/// <summary>
        /// Unit
        /// </summary>
        XUN,

        /// <summary>
        /// inch
        /// </summary>
        INH,

        /// <summary>
        /// square inch
        /// </summary>
        INK,

        /// <summary>
        /// cubic inch
        /// </summary>
        INQ,

        /// <summary>
        /// bar [unit of pressure]
        /// </summary>
        BAR,

        /// <summary>
        /// gigawatt hour
        /// </summary>
        GWH,

        /// <summary>
        /// Container, not otherwise specified as transport equipment
        /// </summary>
        XCN,

        /// <summary>
        /// Cylinder
        /// </summary>
        XCY,

        /// <summary>
        /// Coil
        /// </summary>
        XCL,

        /// <summary>
        /// Envelope
        /// </summary>
        XEN,

        /// <summary>
        /// Jar
        /// </summary>
        XJR,

        /// <summary>
        /// Keg
        /// </summary>
        XKG,

        /// <summary>
        /// Pail
        /// </summary>
        XPL,

        /// <summary>
        /// Reel
        /// </summary>
        XRL,

        /// <summary>
        /// Sachet
        /// </summary>
        XSH,

        /// <summary>
        /// Vat
        /// </summary>
        XVA,

        /// <summary>
        /// Vial
        /// </summary>
        XVI,

        /// <summary>
        /// ton-force (US short)
        /// </summary>
        L94,

        /// <summary>
        /// stere
        /// A unit of volume for stacked firewood: one cubic metre of stacked logs including the air gaps (German: Ster, Raummeter).
        /// </summary>
        G26,

        /// <summary>
        /// cord (128 ft3)
        /// A unit of volume for stacked firewood: 128 cubic feet (approximately 3.62 cubic metres).
        /// </summary>
        M68
    }
}
