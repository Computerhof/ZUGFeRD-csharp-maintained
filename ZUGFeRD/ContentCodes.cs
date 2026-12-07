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
    /// Code for free text unstructured information about the invoice as a whole
    /// </summary>
    public enum ContentCodes
    {
        /// <summary>
        ///  The goods remain our property until full
        ///  payment has been made.
        /// </summary>
        EEV,

        /// <summary>
        /// The goods remain our property until full
        /// payment of all claims.
        /// </summary>
        WEV,

        /// <summary>
        /// The goods remain our property until full
        /// payment has been made. This also applies in the event of
        /// resale or further processing of the goods.
        /// </summary>
        VEV,

        /// <summary>
        /// Price reductions result from
        /// discount and bonus agreements.
        /// </summary>
        ST1,

        /// <summary>
        /// Price reductions result from our
        /// current framework and terms agreements.
        /// </summary>
        ST2,

        /// <summary>
        /// Discount or bonus agreements exist.
        /// </summary>
        ST3        
    }
}
