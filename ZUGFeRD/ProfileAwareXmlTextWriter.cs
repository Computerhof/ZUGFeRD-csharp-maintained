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
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Xml;

namespace s2industries.ZUGFeRD
{
    internal class StackInfo
    {
        public Profile Profile;
        public bool IsVisible;
        public string Prefix;
        public string LocalName;
        public bool IsWritten;
    }

    /// <summary>
    /// Profile-driven XML writer that wraps an <see cref="XmlWriter"/> and adds two
    /// central behaviors:
    ///
    /// <para><strong>1. Profile filtering:</strong><br/>
    /// Every XML element and attribute can be associated with a <see cref="Profile"/>.
    /// Elements whose profile does not match the writer's <c>CurrentProfile</c> are
    /// silently suppressed, including all child elements. This allows a
    /// single code path to produce XML for different ZUGFeRD/XRechnung profiles.</para>
    ///
    /// <para><strong>2. Suppression of empty elements (deferred writing):</strong><br/>
    /// Start elements are <em>not</em> written immediately to the underlying
    /// <see cref="XmlWriter"/>. Instead,
    /// <see cref="WriteStartElement"/> stores the element information (prefix, local name,
    /// profile, visibility) merely on an internal stack.
    /// The actual start tag is only written to the output once
    /// concrete content is written inside the element, i.e. when one of the
    /// following methods is called:
    /// <list type="bullet">
    ///   <item><see cref="WriteElementString(string, string, string, string, Profile)"/></item>
    ///   <item><see cref="WriteAttributeString(string, string, string, Profile)"/></item>
    ///   <item><see cref="WriteValue"/></item>
    ///   <item><see cref="WriteComment"/></item>
    ///   <item><see cref="WriteRawString"/></item>
    ///   <item><see cref="WriteRawIndention"/></item>
    /// </list>
    /// If <see cref="WriteEndElement"/> is reached without any content having been written,
    /// neither the start tag nor the end tag is output; the empty element is thus
    /// removed from the output entirely.</para>
    ///
    /// <para><strong>Internal operation:</strong><br/>
    /// <see cref="StackInfo.IsWritten"/> tracks whether a start tag has already been written
    /// ("flushed"). Before any content is written, the private
    /// method <c>_FlushPendingStartElements()</c> walks the stack from the root to the
    /// current element and writes all pending (visible, not yet
    /// written) start tags in document order. This ensures
    /// that parent elements are opened before their child elements.</para>
    ///
    /// <para><strong>Examples:</strong></para>
    ///
    /// <para><em>Example 1 – Empty element is suppressed:</em></para>
    /// <code>
    /// writer.WriteStartElement("ram", "PartyName");
    /// // no content written
    /// writer.WriteEndElement();
    /// // Result: nothing is written to the output
    /// </code>
    ///
    /// <para><em>Example 2 – Element with content is written normally:</em></para>
    /// <code>
    /// writer.WriteStartElement("ram", "PartyName");
    ///   writer.WriteElementString("ram", "Name", "Supplier Ltd");
    /// writer.WriteEndElement();
    /// // Result: &lt;ram:PartyName&gt;&lt;ram:Name&gt;Supplier Ltd&lt;/ram:Name&gt;&lt;/ram:PartyName&gt;
    /// </code>
    ///
    /// <para><em>Example 3 – Nested empty elements are all suppressed:</em></para>
    /// <code>
    /// writer.WriteStartElement("ram", "SellerTradeParty");
    ///   writer.WriteStartElement("ram", "PostalTradeAddress");
    ///     // no content
    ///   writer.WriteEndElement();
    /// writer.WriteEndElement();
    /// // Result: nothing is written; both elements are suppressed,
    /// //           because neither of them has content
    /// </code>
    ///
    /// <para><em>Example 4 – Nested elements where only the inner one has content:</em></para>
    /// <code>
    /// writer.WriteStartElement("ram", "SellerTradeParty");
    ///   writer.WriteStartElement("ram", "PostalTradeAddress");
    ///     writer.WriteElementString("ram", "CityName", "Berlin");
    ///   writer.WriteEndElement();
    /// writer.WriteEndElement();
    /// // Result: both elements are written because the inner element has content.
    /// //           This triggers flushing of all ancestor start tags:
    /// // &lt;ram:SellerTradeParty&gt;
    /// //   &lt;ram:PostalTradeAddress&gt;
    /// //     &lt;ram:CityName&gt;Berlin&lt;/ram:CityName&gt;
    /// //   &lt;/ram:PostalTradeAddress&gt;
    /// // &lt;/ram:SellerTradeParty&gt;
    /// </code>
    ///
    /// <para><em>Example 5 – Element with only an attribute is written (attributes count as content):</em></para>
    /// <code>
    /// writer.WriteStartElement("ram", "ID");
    ///   writer.WriteAttributeString("schemeID", "0088");
    /// writer.WriteEndElement();
    /// // Result: &lt;ram:ID schemeID="0088" /&gt;
    /// </code>
    /// </summary>
    internal class ProfileAwareXmlTextWriter
    {
        private XmlWriter TextWriter;
        private Stack<StackInfo> XmlStack = new Stack<StackInfo>();
        private Profile CurrentProfile = Profile.Unknown;
        private Dictionary<string, string> Namespaces = new Dictionary<string, string>();
        private bool _AutomaticallyCleanInvalidXmlCharacters = false;

        /// <summary>
        /// In case we are writing raw values, the automatic indention of end elements might get broken.
        /// In order to heal that, we need to manually add indention.
        /// </summary>
        private bool _NeedToIndentEndElement = false;

        public ProfileAwareXmlTextWriter(string filename, System.Text.Encoding encoding, Profile profile, bool automaticallyCleanInvalicXmlCharacters = false)
        {
            this.TextWriter = XmlWriter.Create(filename, new XmlWriterSettings()
            {
                Encoding = encoding,
                Indent = true
            });

            this.CurrentProfile = profile;
            this._AutomaticallyCleanInvalidXmlCharacters = automaticallyCleanInvalicXmlCharacters;
        } // !ProfileAwareXmlTextWriter()

        public ProfileAwareXmlTextWriter(System.IO.Stream w, Profile profile, bool automaticallyCleanInvalicXmlCharacters = false)
        {
            this.TextWriter = XmlWriter.Create(w, new XmlWriterSettings()
            {
                Encoding = new UTF8Encoding(false, true),
                Indent = true
            });
            this.CurrentProfile = profile;
            this._AutomaticallyCleanInvalidXmlCharacters = automaticallyCleanInvalicXmlCharacters;
        } // !ProfileAwareXmlTextWriter()

        public void Close()
        {
            this.TextWriter?.Close();
        } // !Close()

        public void Flush()
        {
            this.TextWriter?.Flush();
        } // !Flush()

        public void WriteStartElement(string prefix, string localName, Profile profile = Profile.Unknown)
        {
            Profile safeProfile = profile;
            if (profile == Profile.Unknown)
            {
                safeProfile = this.CurrentProfile;
            }

            if (!_IsNodeVisible() || !_DoesProfileFitToCurrentProfile(safeProfile))
            {
                this.XmlStack.Push(new StackInfo() { Profile = safeProfile, IsVisible = false, Prefix = prefix, LocalName = localName });
                return;
            }
            else
            {
                this.XmlStack.Push(new StackInfo() { Profile = safeProfile, IsVisible = true, Prefix = prefix, LocalName = localName });
            }
        } // !WriteStartElement()

        public void WriteEndElement()
        {
            StackInfo infoForCurrentXmlLevel = this.XmlStack.Pop();
            if (infoForCurrentXmlLevel.IsWritten)
            {
                if (_NeedToIndentEndElement)
                {
                    WriteRawIndention();
                    _NeedToIndentEndElement = false;
                }

                this.TextWriter?.WriteEndElement();
            }
        } // !WriteEndElement()


        /// <summary>
        /// Ends the current element and writes it even if it has no content, for elements the schema requires
        /// (e.g. ram:ApplicableHeaderTradeDelivery). Profile filtering still applies.
        /// </summary>
        public void WriteRequiredEndElement()
        {
            StackInfo infoForCurrentXmlLevel = this.XmlStack.Peek();
            if (infoForCurrentXmlLevel.IsVisible && !infoForCurrentXmlLevel.IsWritten)
            {
                _FlushPendingStartElements();
            }

            WriteEndElement();
        } // !WriteRequiredEndElement()

        public void WriteOptionalElementString(string prefix, string tagName, string value, Profile profile = Profile.Unknown)
        {
            if (String.IsNullOrWhiteSpace(value))
            {
                return;
            }

            if (!_IsValidXmlString(value))
            {
                if (_AutomaticallyCleanInvalidXmlCharacters == true)
                {
                    value = _CleanInvalidXmlChars(value);
                }
                else
                {
                    throw new IllegalCharacterException($"'{value}' contains illegal characters for xml.");
                }
            }

            WriteElementString(prefix, tagName, value, profile);
        } // !WriteOptionalElementString()

        public void WriteElementString(string prefix, string localName, string ns, string value, Profile profile = Profile.Unknown)
        {
            if (!_IsValidXmlString(value))
            {
                if (_AutomaticallyCleanInvalidXmlCharacters == true)
                {
                    value = _CleanInvalidXmlChars(value);
                }
                else
                {
                    throw new IllegalCharacterException($"'{value}' contains illegal characters for xml.");
                }
            }

            Profile safeProfile = profile;
            if (profile == Profile.Unknown)
            {
                safeProfile = this.CurrentProfile;
            }

            if (this.TextWriter == null || !_IsNodeVisible() || !_DoesProfileFitToCurrentProfile(safeProfile))
            {
                return;
            }

            _FlushPendingStartElements();

            // write value
            if (!String.IsNullOrWhiteSpace(prefix))
            {
                this.TextWriter.WriteElementString(prefix, localName, ns, value);
            }
            else if (!String.IsNullOrWhiteSpace(ns))
            {
                this.TextWriter.WriteElementString(localName, ns, value);
            }
            else
            {
                this.TextWriter.WriteElementString(localName, value);
            }
        } // !WriteElementString()

        public void WriteStartDocument()
        {
            this.TextWriter?.WriteStartDocument();
        }

        public void WriteStartDocument(bool standalone)
        {
            this.TextWriter?.WriteStartDocument(standalone);
        }

        public void WriteEndDocument()
        {
            this.TextWriter?.WriteEndDocument();
        }

        public void WriteAttributeString(string prefix, string localName, string value, Profile profile = Profile.Unknown)
        {
            StackInfo infoForCurrentNode = this.XmlStack.First();
            if (!infoForCurrentNode.IsVisible)
            {
                return;
            }

            if (profile != Profile.Unknown)
            {
                Profile bitmask = profile & this.CurrentProfile;
                if (bitmask != this.CurrentProfile)
                {
                    return;
                }
            }

            _FlushPendingStartElements();

            // write value
            if (!String.IsNullOrWhiteSpace(prefix))
            {
                this.TextWriter?.WriteAttributeString(prefix, localName, null, value);
            }
            else
            {
                this.TextWriter?.WriteAttributeString(localName, value);
            }
        } // !WriteAttributeString()

        public void WriteValue(string value, Profile profile = Profile.Unknown)
        {
            if (!_IsValidXmlString(value))
            {
                if (_AutomaticallyCleanInvalidXmlCharacters == true)
                {
                    value = _CleanInvalidXmlChars(value);
                }
                else
                {
                    throw new IllegalCharacterException($"'{value}' contains illegal characters for xml.");
                }
            }

            StackInfo infoForCurrentNode = this.XmlStack.First();
            if (!infoForCurrentNode.IsVisible)
            {
                return;
            }

            _FlushPendingStartElements();

            // write value
            this.TextWriter?.WriteValue(value);
        } // !WriteAttributeString()

        public void WriteComment(string comment, Profile profile = Profile.Unknown)
        {
            if (!_IsValidXmlString(comment))
            {
                if (_AutomaticallyCleanInvalidXmlCharacters == true)
                {
                    comment = _CleanInvalidXmlChars(comment);
                }
                else
                {
                    throw new IllegalCharacterException($"'{comment}' contains illegal characters for xml.");
                }
            }

            StackInfo infoForCurrentNode = this.XmlStack.FirstOrDefault();
            if ((infoForCurrentNode != null) && !infoForCurrentNode.IsVisible)
            {
                return;
            }

            _FlushPendingStartElements();

            // write value
            this.TextWriter?.WriteComment(comment);
        } // !WriteComment()

        public void WriteRawString(string value, Profile profile = Profile.Unknown)
        {
            if (!_IsValidXmlString(value))
            {
                if (_AutomaticallyCleanInvalidXmlCharacters == true)
                {
                    value = _CleanInvalidXmlChars(value);
                }
                else
                {
                    throw new IllegalCharacterException($"'{value}' contains illegal characters for xml.");
                }
            }

            StackInfo infoForCurrentNode = this.XmlStack.First();
            if (!infoForCurrentNode.IsVisible)
            {
                return;
            }

            _FlushPendingStartElements();
            _NeedToIndentEndElement = true;

            // write value
            this.TextWriter?.WriteString(value);
        } // !WriteRawString()

        /// <summary>
        /// Writes the raw indention using IndentChars according to the current xml tree position.
        /// </summary>
        public void WriteRawIndention(Profile profile = Profile.Unknown)
        {
            if (this.TextWriter == null)
            {
                return;
            }

            StackInfo infoForCurrentNode = this.XmlStack.First();
            if (!infoForCurrentNode.IsVisible)
            {
                return;
            }

            _FlushPendingStartElements();
            _NeedToIndentEndElement = true;

            // write value
            for (int i = 0; i < this.XmlStack.Count; i++)
            {
                this.TextWriter?.WriteString(this.TextWriter.Settings.IndentChars);
            }
        } // !WriteRawIndention()


        #region Stack Management
        private void _FlushPendingStartElements()
        {
            if (this.TextWriter == null)
            {
                return;
            }

            var items = this.XmlStack.ToArray();
            // items[0] = top (current), items[Length-1] = bottom (root)
            // iterate from root to current so start elements are written in document order
            for (int i = items.Length - 1; i >= 0; i--)
            {
                var info = items[i];
                if (!info.IsVisible)
                {
                    return;
                }

                if (info.IsWritten)
                {
                    continue;
                }

                string ns = Namespaces.ContainsKey(info.Prefix) ? Namespaces[info.Prefix] : null;

                if (!String.IsNullOrWhiteSpace(info.Prefix))
                {
                    this.TextWriter.WriteStartElement(info.Prefix, info.LocalName, ns);
                }
                else if (!String.IsNullOrWhiteSpace(ns))
                {
                    this.TextWriter.WriteStartElement(info.LocalName, ns);
                }
                else
                {
                    this.TextWriter.WriteStartElement(info.LocalName);
                }

                info.IsWritten = true;
            }
        } // !_FlushPendingStartElements()


        private bool _DoesProfileFitToCurrentProfile(Profile profile)
        {
            if (profile != Profile.Unknown)
            {
                Profile maskedProfile = (profile & this.CurrentProfile);
                if (maskedProfile != this.CurrentProfile)
                {
                    return false;
                }
            }

            return true;
        } // !_DoesProfileFitToCurrentProfile()

        private bool _IsNodeVisible()
        {
            foreach (StackInfo stackInfo in this.XmlStack)
            {
                if (!stackInfo.IsVisible)
                {
                    return false;
                }
            }

            return true;
        } // !_IsNodeVisible()
        #endregion // !Stack Management

        #region Convenience functions
        public void WriteElementString(string prefix, string localName, string value, Profile profile = Profile.Unknown)
        {
            this.WriteElementString(prefix, localName, null, value, profile);
        } // !WriteElementString()

        public void WriteAttributeString(string localName, string value, Profile profile = Profile.Unknown)
        {
            this.WriteAttributeString(null, localName, value, profile);
        } // !WriteAttributeString(

        internal void SetNamespaces(Dictionary<string, string> namespaces)
        {
            this.Namespaces = namespaces;
        }
        #endregion // !Convenience functions

        #region Cleanup functions
        private static bool ScanXmlString(string input, bool cleanInvalidCharacters, out string cleaned)
        {
            cleaned = input;

            if (string.IsNullOrEmpty(input))
                return true;

            StringBuilder sb = cleanInvalidCharacters ? new StringBuilder(input.Length) : null;

            int len = input.Length;
            for (int i = 0; i < len; i++)
            {
                char current = input[i];

                // 1) Normal BMP XML char
                if (XmlConvert.IsXmlChar(current))
                {
                    sb?.Append(current);
                    continue;
                }

                // 2) Surrogate pair (supplementary plane)
                if (char.IsHighSurrogate(current) && i + 1 < len)
                {
                    char next = input[i + 1];
                    if (char.IsLowSurrogate(next) && XmlConvert.IsXmlSurrogatePair(next, current))
                    {
                        sb?.Append(current);
                        sb?.Append(next);
                        i++; // consume low surrogate
                        continue;
                    }
                }

                // 3) Invalid XML char
                if (!cleanInvalidCharacters)
                    return false;
            }

            if (sb != null)
                cleaned = sb.ToString();

            return true;
        }

        private string _CleanInvalidXmlChars(string input)
        {
            ScanXmlString(input, true, out var cleaned);
            return cleaned;
        }

        private bool _IsValidXmlString(string input)
        {
            return ScanXmlString(input, false, out _);
        }
        #endregion // !Cleanup function
    }
}
