# ZUGFeRD-csharp (maintenance fork)

.NET library for reading and creating ZUGFeRD, Factur-X and XRechnung invoices (CII and UBL), with optional PDF/A-3
embedding.

This repository is a fork of [ZUGFeRD-csharp](https://github.com/stephanstapel/ZUGFeRD-csharp) by Stephan Stapel
(Apache-2.0). The original is no longer maintained since 30 November 2026. chrive-solutions e.U. maintains this fork
**for its own products**: bug fixes, security fixes and checks against the invoicing standards.

- **No commitments to third parties:** no support, no response times, no roadmap.
- **Issues are welcome.** Pull requests are reviewed, but without a response deadline (see `CONTRIBUTING.md`).
- **Security reports** only privately, see `SECURITY.md`.
- Credits: original work Copyright 2013-2026 Stephan Stapel / STwo Industries GmbH, see `NOTICE` and `LICENSE.txt`.

## Packages

| Package | Content |
|---|---|
| `ChriveSolutions.ZUGFeRD` | Core library: read and write CII (ZUGFeRD 1.0/2.x, Factur-X, XRechnung) and UBL |
| `ChriveSolutions.ZUGFeRD.PDF` | Embed the invoice XML into a PDF/A-3 document |

Both are published on GitHub Packages (`https://nuget.pkg.github.com/Computerhof/index.json`); GitHub requires a token
with `read:packages` even for public packages. Assembly names and namespaces (`s2industries.ZUGFeRD`) are unchanged
from the original, so existing code compiles without changes. Only `ZUGFeRD` and `ZUGFeRD.PDF` are maintained; the
other projects in this repository (Excel, Render) are kept as they were.

## Documentation

- [Getting started](docs/getting-started.md)
- [Profiles and formats](docs/profiles-and-formats.md)
- [ZUGFeRD details](docs/zugferd-details.md)
- [References](docs/references.md)
- Changes: [`CHANGELOG.md`](CHANGELOG.md)
- Monthly check of the standards and upstream: [`docs/AGENT.md`](docs/AGENT.md)

## Building

```
dotnet build
dotnet test
```
