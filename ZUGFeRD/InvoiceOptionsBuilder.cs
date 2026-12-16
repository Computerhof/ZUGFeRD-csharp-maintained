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
    /// Fluent builder for <see cref="InvoiceFormatOptions"/>.
    /// </summary>
    public sealed class InvoiceOptionsBuilder
    {
        private readonly InvoiceFormatOptions _options;

        private InvoiceOptionsBuilder()
        {
            _options = new InvoiceFormatOptions();
        } // !InvoiceOptionsBuilder()


        private InvoiceOptionsBuilder(InvoiceFormatOptions baseOptions)
        {
            _options = baseOptions?.Clone() ?? throw new ArgumentNullException(nameof(baseOptions));
        } // !InvoiceOptionsBuilder()


        /// <summary>
        /// Starts a builder with the initial option values (no XML comments, no character cleaning).
        /// </summary>
        /// <returns>A new builder.</returns>
        public static InvoiceOptionsBuilder Create()
        {
            return new InvoiceOptionsBuilder();
        } // !Create()


        /// <summary>
        /// Starts a builder with a copy of existing options; the given instance is not modified.
        /// </summary>
        /// <param name="options">The options to copy.</param>
        /// <returns>A new builder.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
        public static InvoiceOptionsBuilder From(InvoiceFormatOptions options)
        {
            return new InvoiceOptionsBuilder(options);
        } // !From()


        /// <summary>
        /// Starts a builder with the recommended defaults, see <see cref="UseRecommendedDefaults"/>.
        /// </summary>
        /// <returns>A new builder.</returns>
        public static InvoiceOptionsBuilder CreateDefault()
        {
            return Create().UseRecommendedDefaults();
        } // !CreateDefault()


        /// <summary>
        /// Returns the options configured so far.
        /// </summary>
        /// <returns>The options object held by this builder (not a copy).</returns>
        public InvoiceFormatOptions Build()
        {
            return _options;
        } // !Build()


        /// <summary>
        /// Switches the writing of XML comments on or off.
        /// </summary>
        /// <param name="enable">True to write comments to the XML document.</param>
        /// <returns>This builder.</returns>
        public InvoiceOptionsBuilder EnableXmlComments(bool enable = true)
        {
            _options.IncludeXmlComments = enable;
            return this;
        } // !EnableXmlComments()


        /// <summary>
        /// Adds comments to the header of the XML document. They are only written if XML comments are enabled.
        /// </summary>
        /// <param name="comments">The comment texts to add.</param>
        /// <returns>This builder.</returns>
        public InvoiceOptionsBuilder AddHeaderXmlComment(List<string> comments)
        {
            _options.XmlHeaderComments.AddRange(comments);
            return this;
        } // !AddHeaderXmlComment()


        /// <summary>
        /// Adds one comment to the header of the XML document. They are only written if XML comments are enabled.
        /// </summary>
        /// <param name="comment">The comment text; null, empty or white space is ignored.</param>
        /// <returns>This builder.</returns>
        public InvoiceOptionsBuilder AddHeaderXmlComment(string comment)
        {
            if (string.IsNullOrWhiteSpace(comment))
            {
                return this;
            }
            _options.XmlHeaderComments.Add(comment);
            return this;
        } // !AddHeaderXmlComment()


        /// <summary>
        /// Applies the recommended defaults: XML comments are switched off.
        /// </summary>
        /// <returns>This builder.</returns>
        public InvoiceOptionsBuilder UseRecommendedDefaults()
        {
            return EnableXmlComments(false);
        } // !UseRecommendedDefaults()


        /// <summary>
        /// Removes characters that are not allowed in XML from the text while writing.
        /// </summary>
        /// <returns>This builder.</returns>
        public InvoiceOptionsBuilder AutomaticallyCleanInvalidCharacters()
        {
            _options.AutomaticallyCleanInvalidCharacters = true;
            return this;
        } // !AutomaticallyCleanInvalidCharacters()
    }
}
