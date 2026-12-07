using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace s2industries.ZUGFeRD.Test
{
    [TestClass]
    public class WriterMetadataTests
    {
        private static readonly XNamespace Cbc = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";
        private static readonly XNamespace Cac = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";
        private static readonly XNamespace Ram = "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100";
        private const string XRechnungId = "urn:cen.eu:en16931:2017#compliant#urn:xeinkauf.de:kosit:xrechnung_3.0";

        [TestMethod]
        public void UblCreditNoteWritesBusinessProcessAndAllBillingReferences()
        {
            var invoice = new InvoiceProvider().CreateInvoice();
            invoice.Type = InvoiceType.CreditNote;
            invoice.BusinessProcess = "urn:example:custom-billing";
            invoice.AddInvoiceReferencedDocument("prior-1", new DateTime(2026, 11, 1));
            invoice.AddInvoiceReferencedDocument("prior-2");

            var root = Save(invoice, Profile.XRechnung, ZUGFeRDFormats.UBL);
            Assert.AreEqual(invoice.BusinessProcess, (string)root.Element(Cbc + "ProfileID"));
            Assert.AreEqual(XRechnungId, (string)root.Element(Cbc + "CustomizationID"));
            var references = root.Elements(Cac + "BillingReference")
                .Select(reference => reference.Elements(Cac + "InvoiceDocumentReference").Single()).ToArray();
            CollectionAssert.AreEqual(new[] { "prior-1", "prior-2" },
                references.Select(reference => (string)reference.Element(Cbc + "ID")).ToArray());
            Assert.AreEqual("2026-11-01", (string)references[0].Element(Cbc + "IssueDate"));
            Assert.IsNull(references[1].Element(Cbc + "IssueDate"));
        }

        [TestMethod]
        public void UblInvoiceWithSubInvoiceLineDeclaresXRechnungExtension()
        {
            var invoice = new InvoiceProvider().CreateInvoice();
            var lines = invoice.GetTradeLineItems().ToArray();
            lines[1].SetParentLineId(lines[0].AssociatedDocument.LineID);

            var root = Save(invoice, Profile.XRechnung, ZUGFeRDFormats.UBL);
            Assert.AreEqual(XRechnungId + "#conformant#urn:xeinkauf.de:kosit:extension:xrechnung_3.0",
                (string)root.Element(Cbc + "CustomizationID"));
            Assert.AreEqual(1, root.Descendants(Cac + "SubInvoiceLine").Count());
        }

        [TestMethod]
        public void ExtendedCiiWritesLineSubtypeWithoutStatusCode()
        {
            var invoice = new InvoiceProvider().CreateInvoice();
            var lines = invoice.GetTradeLineItems().ToArray();
            lines[1].SetParentLineId(lines[0].AssociatedDocument.LineID)
                .SetLineStatusReason(LineStatusReasonCodes.DETAIL);

            var root = Save(invoice, Profile.Extended, ZUGFeRDFormats.CII);
            var child = root.Descendants(Ram + "AssociatedDocumentLineDocument")
                .Single(line => line.Element(Ram + "ParentLineID") != null);
            Assert.AreEqual("DETAIL", (string)child.Element(Ram + "LineStatusReasonCode"));
            Assert.IsNull(child.Element(Ram + "LineStatusCode"));
        }

        private static XElement Save(InvoiceDescriptor invoice, Profile profile, ZUGFeRDFormats format)
        {
            using (var stream = new MemoryStream())
            {
                invoice.Save(stream, ZUGFeRDVersion.Version23, profile, format);
                stream.Position = 0;
                return XDocument.Load(stream).Root;
            }
        }
    }
}
