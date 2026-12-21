# Changelog

All notable changes of the maintenance fork. Versions follow [SemVer](https://semver.org/); the version is defined
only in `Directory.Build.props`. Releases are Git tags `vX.Y.Z`. History of the original up to 18.0.1:
<https://github.com/stephanstapel/ZUGFeRD-csharp/releases>.

## [Unreleased]

### Added
- Every release tag now also creates a GitHub release with the CHANGELOG section as notes and the packages plus
  `SHA256SUMS.txt` attached.

## [19.0.0] - 2026-12-21

Major version: ZUGFeRD 2.6 groundwork (#8) and fixes for values that were invented when reading.

### Upgrading from 18.x
- `TradeLineItem.BilledQuantity` and `TradeLineItem.NetUnitPrice` are `decimal?`: add `.Value` or `?? 0m` where a
  `decimal` is needed, and decide how a missing quantity or price (GROUP lines) is shown or processed.
- Codes that are missing in an invoice are now `null` instead of the first value of the code list (reason codes of
  allowances and charges, accounting account type code, type code of additional referenced documents, UBL line VAT
  category). Code that relied on the invented value must handle `null`.
- `_InvoiceReferencedDocuments`, `_ReceivableSpecifiedTradeAccountingAccounts` and `AddTradeeCharge` are gone; use the
  Add/Get methods and `AddTradeCharge`.

### Added
- Schemas and Schematron of ZUGFeRD 2.6.0 / Factur-X 1.10.0 in `documentation/zugferd260` (Apache-2.0 per FeRD's terms
  of use). The tests check that invoices written in all profiles (MINIMUM to EXTENDED, XRechnung) are valid against
  them (#8).

### Removed
- **Breaking:** `InvoiceDescriptor._InvoiceReferencedDocuments` and `InvoiceDescriptor._ReceivableSpecifiedTradeAccountingAccounts`
  are no longer public; use `AddInvoiceReferencedDocument`/`GetInvoiceReferencedDocuments` and
  `AddReceivableSpecifiedTradeAccountingAccount`/`GetReceivableSpecifiedTradeAccountingAccounts`.
- **Breaking:** `InvoiceDescriptor.AddTradeeCharge` (misspelt, already marked obsolete as an error); use `AddTradeCharge`.

### Changed
- **Breaking:** `TradeLineItem.BilledQuantity` (BT-129) and `TradeLineItem.NetUnitPrice` (BT-146) are now `decimal?`.
  Both are optional in EXTENDED, e.g. on GROUP lines that only carry a line total for their sub-lines. Before, an absent
  value was read as 0 and written back as quantity 0 with an empty `unitCode` and net price 0.00, which is invalid
  against ZUGFeRD 2.6. Now an absent value stays `null` and is not written (CII 1.0, 2.0, 2.x). UBL requires both, so
  the UBL writer still writes 0 for an absent value. Code that uses the two properties as `decimal` needs `.Value` or
  `?? 0m`.
- **Breaking:** `TradeLineItem.AddAdditionalReferencedDocument` takes the type code as `AdditionalReferencedDocumentTypeCode?`,
  like the property it sets.
- Empty attribute values (e.g. `unitCode=""` when no unit code is set) are no longer written by the CII 2.x writer.
- `NOTICE` and README: statement that the library is an application of the ZUGFeRD specification (FeRD/AWV e.V.)
  based on EN 16931, reproduced with the permission of CEN and DIN, as required by FeRD's terms of use; note on the
  copyright of the material in `documentation/`.
- The NuGet packages now contain the `NOTICE` file (Apache-2.0 section 4(d)); before, it was only in the repository.

### Fixed
- More codes that were missing in the invoice were read as the first value of their code list: the type code of
  additional referenced documents (CII 1.0, 2.0, 2.x; in UBL a missing code still means 916 by definition) and the VAT
  category and type of UBL lines. They are now read as absent. The transport mode is read the same way for consistency.
- Document level allowances and charges of VAT category O ("not subject to VAT") no longer carry a VAT rate
  (BR-O-06, BR-O-07).
- A header accounting account (BT-19) without type code was read with type code 0 and written back as
  `<TypeCode>0</TypeCode>`; it now stays without type code.
- XRechnung: payment terms without text no longer produce an empty `<ram:Description>` (PEPPOL-EN16931-R008).
- MINIMUM: the CII 2.x writer put elements into MINIMUM that the profile does not allow (seller/buyer ID and global ID,
  address details other than the country, electronic address, delivery date, VAT breakdown). The output was invalid
  against the MINIMUM schema of ZUGFeRD 2.4 and 2.6; it is now valid against both.
- An allowance or charge without a reason code (BT-98, BT-105, BT-140, BT-145) was read with the first value of the
  code list: 41 "Bonus for works ahead of schedule" for allowances, AA for charges. Saving such an invoice again wrote
  that invented code. It is now read as "no code" by the CII 2.0, CII 2.x and UBL readers, as the 1.0 reader already did.

## [18.3.0] - 2026-12-16

### Added
- `SubjectCodes`: all codes of UNTDID 4451 (contributed in stephanstapel/ZUGFeRD-csharp#934 by RaiTradim). The new codes
  are appended, so the numeric values of the existing codes stay the same.
- `ReferenceTypeCodes.BT` (lot/batch number), appended at the end (contributed in stephanstapel/ZUGFeRD-csharp#989 by wh-spc).

### Changed
- XML documentation for all public members; the library projects build with warnings as errors (#9).

### Fixed
- PDF: the embedded invoice XML and embedded fonts are now complete zlib streams, with the Adler-32 checksum at the
  end. PDFsharp-extended 1.3.0 left it out; strict readers report such streams as damaged. Based on
  stephanstapel/ZUGFeRD-csharp#950.
- CII: the SEPA mandate reference (BT-89, `DirectDebitMandateID`) was written in every `SpecifiedTradePaymentTerms` when
  there were several payment terms; it is now written once (Version 1 EXTENDED, 2.0 and 2.3). Contributed in
  stephanstapel/ZUGFeRD-csharp#910 by Dirksche, fixes stephanstapel/ZUGFeRD-csharp#907.

## [18.2.0] - 2026-12-07

### Changed
- **Texts in English:** validation messages of `InvoiceValidator` (e.g. "Calculated value is[...] but declared value
  is[...]"), the optional XML comments in written invoices (`InvoiceCommentConstants`), and the default exemption
  reason written for tax categories AE, E, G, O, Z, K, L, M when none is set (UNCL 5305 names, e.g. "Reverse
  charge"). Set `ExemptionReason` yourself if invoices need the text in another language.
- Code comments and XML documentation of the original translated to English.
- Monthly check in English: workflow `monthly-check.yml` (was `monatspruefung.yml`), issues "Monthly check YYYY-MM"
  with label `monthly-check`, report and messages in English, error class `SecretMissing` (was `SecretFehlt`),
  `docs/AGENT.md` translated. The state marker is now `monthly-check-state:v1`; no report with the old marker exists.
- **CII address lines follow EN 16931** (ZUGFeRD 1.0, 2.0 and 2.3/Factur-X): `LineOne` is the street (`Party.Street`,
  BT-35/BT-50/...), `LineTwo` the additional line (`Party.Street2`, BT-36/BT-51/...). Before, `Street2` (or
  `ContactName`) was written to `LineOne` and the street to `LineTwo`, and reading did the reverse; UBL read and
  written as CII therefore had the lines swapped. `ContactName` is still written to `LineTwo` when `Street2` is empty,
  but reading puts `LineTwo` into `Street2` and no longer into `ContactName`. Code that swapped the lines itself must
  stop doing so. (#7)
- UBL writer: `cbc:ProfileID` takes `InvoiceDescriptor.BusinessProcess` when set (default unchanged), one
  `cac:BillingReference` is written per preceding invoice (before: only the first), and `cbc:CustomizationID` declares
  the XRechnung extension when sub-invoice lines are written. (#19)

### Added
- `TradeLineItem.SetLineStatusReason()` sets the line subtype (BT-X-8) without a line status code. (#19)

## [18.1.1] - 2026-12-07

### Added
- Tests: all 65 official ZUGFeRD 2.4 (Factur-X 1.08) samples are read (version, profile, invoice number), and the
  written CII (EN 16931 and EXTENDED) is valid against the Factur-X 1.08 schema. (#8)

### Fixed
- UBL reading: the payee name (BT-59, BR-17) and the tax representative's name (BT-62, BR-18) are taken from
  `cac:PartyName` when the party has no `cac:PartyLegalEntity/cbc:RegistrationName`; the tax representative's VAT
  identifier (BT-63, BR-56) is read from `cac:PartyTaxScheme`. (#7)
- UBL reading: an additional document reference without `cbc:DocumentTypeCode` gets type code `916` (supporting
  document) instead of an invalid default, which broke CII-DT-018/021/022 after writing CII. (#7)
- UBL reading: document references of an invoice line are no longer copied to every line (absolute XPath).

### Changed
- Release workflow builds all target frameworks before packing (the first run of `v18.1.0` failed with NU5026 and
  published nothing) and can publish an existing tag again by manual start.
- README describes the fork itself; the original's end-of-maintenance notice, advertising for its commercial
  successor and the funding links are removed (attribution stays in `NOTICE` and `LICENSE.txt`).
- Monthly check: a missing `ANTHROPIC_API_KEY` secret is reported as `SecretFehlt` instead of a bare `TypeError`.

## [18.1.0] - 2026-11-20

First release of the maintenance fork. Assembly names, namespaces and the public API are unchanged; only the package
IDs differ (see below).

### Security
- XML input: documents with a `<!DOCTYPE` are rejected with an `XmlException` (`DtdProcessing.Prohibit`,
  `XmlResolver = null`) in `Load` and `GetVersion`. Before, internal entities were resolved. (#4)
- Version detection streams the document once instead of reading it into strings once per reader: memory for a
  50 MB input dropped from about 1.29 GB to 334 MB (the rest is the `XmlDocument` itself). Detection results are
  unchanged; non-XML input still raises `UnsupportedException`. (#5)

### Fixed
- CII 2.0/2.3: `ram:ApplicableHeaderTradeDelivery` is written even without delivery data; the schema requires it.
  The output was schema-invalid before. (#6)
- UBL reading: document-level allowances/charges without reason code or base amount no longer get an invented
  reason code `41` (first enum value) or base amount `0.00`; an empty `cac:ProjectReference` no longer creates an
  empty project. (#7, further gaps of #7 remain open)

### Changed
- Fork of ZUGFeRD-csharp 18.0.1 (Apache-2.0, Stephan Stapel). Assembly names and namespaces unchanged.
- NuGet package IDs `ChriveSolutions.ZUGFeRD` and `ChriveSolutions.ZUGFeRD.PDF` (instead of `ZUGFeRD-csharp` and
  `ZUGFeRD.PDF-csharp`), published to GitHub Packages.
- `ZUGFeRD.PDF` references the fork's core project instead of the original `ZUGFeRD-csharp` package.
- Version, authors and repository URLs centrally in `Directory.Build.props`.
- Test `BasicSaveFileAndEmbedFonts` no longer writes to a fixed path `e:\out.pdf`.

### Added
- `SECURITY.md`, `CONTRIBUTING.md`, `NOTICE`, `CODEOWNERS`, Dependabot configuration.
- CI for pull requests on Windows (build, all tests incl. PDF font embedding, license header); release workflow
  for GitHub Packages.
- Monthly check agent (`.agent/`, `docs/AGENT.md`): standards and vulnerabilities, one issue per month.
- Monthly check reports newer Claude models of the configured line and deprecation of the configured model
  (Models API); the model is set only in the workflow (`AGENT_MODEL`) and never switched automatically.

### Removed
- Original workflows `dotnet.yml` and `license-check.yml` (replaced by `ci.yml`), `.licenserc.json`.
