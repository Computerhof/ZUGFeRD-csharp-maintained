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
using System.Text;

namespace s2industries.ZUGFeRD
{
    /// <summary>
    /// Maps an enum member to the string used for it in the XML.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class EnumStringValueAttribute : Attribute
    {
        /// <summary>
        /// The string written to and read from the XML for the enum member.
        /// </summary>
        public string Value { get; }

        /// <summary>
        /// Further strings that are accepted when reading, but never written.
        /// </summary>
        public string[] LegacyValues { get; }

        /// <summary>
        /// Creates the mapping.
        /// </summary>
        /// <param name="value">The string used in the XML for the enum member.</param>
        /// <param name="legacyValues">Additional strings that are accepted when reading.</param>
        public EnumStringValueAttribute(string value, params string[] legacyValues)
        {
            Value = value;
            LegacyValues = legacyValues ?? Array.Empty<string>();
        }
    }
}
