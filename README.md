# Certificate Chain Exporter

<p align="center">
  <a href="https://github.com/michaelmsonne/CertificateChainExporter/releases/latest"><img alt="GitHub release" src="https://img.shields.io/github/v/release/michaelmsonne/CertificateChainExporter?include_prereleases&logo=github"></a>
  <a href="https://github.com/michaelmsonne/CertificateChainExporter"><img src="https://img.shields.io/github/downloads/michaelmsonne/CertificateChainExporter/total.svg" alt="Total Downloads"></a>
  <a href="https://www.linkedin.com/in/michaelmsonne/"><img alt="Made by" src="https://img.shields.io/static/v1?label=made%20by&message=Michael%20Morten%20Sonne&color=04D361"></a>
  <a href="https://github.com/michaelmsonne/CertificateChainExporter"><img src="https://img.shields.io/github/languages/top/TEMPLCertificateChainExporterATE/GitHubBackupTool.svg"></a>
  <a href="https://github.com/michaelmsonne/CertificateChainExporter/issues"><img alt="GitHub issues" src="https://img.shields.io/github/issues/michaelmsonne/CertificateChainExporter"></a>
  <a href="https://github.com/michaelmsonne/CertificateChainExporter/pulls"><img alt="GitHub pull requests" src="https://img.shields.io/github/issues-pr/michaelmsonne/CertificateChainExporter"></a>
  <a href="https://github.com/michaelmsonne/CertificateChainExporter"><img src="https://img.shields.io/github/languages/code-size/CertificateChainExporter/GitHubBackupTool.svg"></a>
  <img src="https://visitor-badge.laobi.icu/badge?page_id=michaelmsonne.CertificateChainExporter.README" alt="Visitors">
  <a href="https://www.microsoft.com/windows"><img src="https://img.shields.io/badge/platform-Windows-blue" alt="Platform: Windows"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet-framework/net48"><img src="https://img.shields.io/badge/.NET%20Framework-4.8-purple" alt=".NET Framework 4.8"></a>
  <a href="https://github.com/michaelmsonne/CertificateChainExporter/blob/main/LICENSE.md"><img src="https://img.shields.io/badge/License-MIT-yellow.svg" alt="License: MIT"></a><br>
  <a href="https://www.buymeacoffee.com/sonnes" target="_blank"><img src="https://cdn.buymeacoffee.com/buttons/v2/default-yellow.png" alt="Buy Me A Coffee" style="height: 30px !important;width: 117px !important;"></a>
</p>

<div align="center">
  <a href="https://github.com/michaelmsonne/TEMPLATE/issues/new?assignees=&labels=bug&template=01_BUG_REPORT.md&title=bug%3A+">Report a Bug</a>
  ·
  <a href="https://github.com/michaelmsonne/TEMPLATE/issues/new?assignees=&labels=enhancement&template=02_FEATURE_REQUEST.md&title=feat%3A+">Request a Feature</a>
  .
  <a href="https://github.com/michaelmsonne/TEMPLATE/discussions">Ask a Question</a>
</div>

## Contents

- [Introduction](#introduction)
- [Features](#features)
- [Getting started](#getting-started)
- [Usage](#usage)
- [Chain checks and signature verification](#chain-checks-and-signature-verification)
- [Repository structure](#repository-structure)
- [Contributing and support](#contributing-and-support)
- [License](#license)

## Introduction

A Windows command-line tool written in C# that exports an Authenticode signing certificate and its available certificate chain to a PEM file.

Sometimes, when digging around in strange corners, you find interesting files! Some time ago, I found `CertificateChainExporter.exe`, a Microsoft code-signed tool downloaded from [download.microsoft.com](https://download.microsoft.com/), and wanted to share the discovery here 🤣

In my Microsoft Defender XDR view, the file appeared with **Unknown** reputation and low prevalence. That observation does not mean Defender XDR cannot recognize the file or that the file is unsafe.

This repository provides a separate C# implementation that exports code-signing certificate chains to PEM files; **it is not the original Microsoft tool!**

### Discovery screenshots

**Microsoft digital signature and certificate chain**

![Microsoft signature details and certificate chain for CertificateChainExporter.exe](docs/images/microsoft-signature.png)

**Microsoft Defender XDR file details**

![Defender XDR showing unknown reputation and low prevalence for CertificateChainExporter.exe](docs/images/defender-xdr.png)

**Download history**

![Microsoft Edge download history showing CertificateChainExporter.exe](docs/images/edge-download.png)

## Features

- Extracts the Authenticode signer certificate and builds its certificate chain using Windows certificate APIs.
- Exports available chain certificates as a single PEM file, starting with the signer.
- Accepts an optional output path, or creates `<binary_name>.pem` in the current directory; missing output directories are created automatically.
- Reports certificate-chain status and validity-date issues, while still exporting available certificates if chain checks fail.
- Displays color-coded console messages for success, warnings and errors; redirected output remains plain text.
- Uses a simple command-line interface with explicit errors and exit codes.

Chain checks use the current system time and do not check revocation. They do not verify the file signature or its timestamp; see [Chain checks and signature verification](#chain-checks-and-signature-verification).

## Getting started

### Prerequisites

- Windows with .NET Framework 4.8 installed to run the application.
- To build from source: Visual Studio or Visual Studio Build Tools with the .NET desktop development workload and the .NET Framework 4.8 targeting pack.

### Build from source

1. Clone the repository and open `src\CertificateChainExporter\CertificateChainExporter.slnx` in Visual Studio.
2. Select **Debug** or **Release** and build the solution.
3. Run `CertificateChainExporter.exe` from `src\CertificateChainExporter\CertificateChainExporter\bin\Debug\` or `bin\Release\`, depending on the configuration.

Alternatively, check the [releases page](../../releases) for available downloads. See the [changelog](CHANGELOG.md) for version history.

## Usage

Export the Authenticode signing certificate and the certificate chain from a signed executable:

```powershell
.\CertificateChainExporter.exe <binary_path> [output.pem]
```

The input is a signed binary, such as an `.exe` or `.msi` file. When `output.pem` is omitted, the tool creates `<binary_name>.pem` in the current directory. Missing output directories are created automatically. **An existing output file is overwritten.** The input and output paths must not be the same.

For example:

```powershell
# Create installer.pem in the current directory
.\CertificateChainExporter.exe 'C:\Downloads\installer.exe'

# Specify an output file
.\CertificateChainExporter.exe 'C:\Downloads\package.msi' 'C:\Exports\package-chain.pem'
```

The PEM contains the available chain certificates, starting with the signer. The console reports the input and output paths, certificate count, and chain-check result. Interactive output uses green for success, yellow for warnings, and red for errors; redirected output is plain text. Warnings and errors are written to standard error.

### Exit codes

| Code | Meaning |
|------|---------|
| `0` | Certificates were exported, including when chain checks produced a warning. |
| `1` | An input, certificate, or file operation failed. |
| `2` | The number of command-line arguments was invalid. |

## Chain checks and signature verification

Chain building checks certificate validity at the current system time and does not check revocation. Available certificates are exported even if those checks fail, with a warning; the chain may be incomplete. A signing certificate can be expired today while a signature remains valid because of a trusted timestamp.

**Exporting a certificate chain does not verify the file's signature or timestamp.** Use Windows Authenticode verification separately, for example:

```powershell
Get-AuthenticodeSignature -LiteralPath 'C:\path\to\installer.exe' | Format-List Status, StatusMessage
```

## Repository structure

| Path | Description |
|------|-------------|
| `src/CertificateChainExporter/` | Visual Studio solution and C# application. |
| `docs/images/` | Screenshots of the original Microsoft tool. |
| [CHANGELOG.md](CHANGELOG.md) | Version history. |
| [SECURITY.md](SECURITY.md) | Security policy. |
| [LICENSE.md](LICENSE.md) | License terms. |

## Contributing and support

Bug reports, feature requests, and pull requests are welcome. Please include clear reproduction steps and relevant environment details when reporting a problem. Open an [issue](../../issues) or start a [discussion](../../discussions); for security concerns, follow [SECURITY.md](SECURITY.md).

Created by [Michael Morten Sonne](https://github.com/michaelmsonne). If this project helps you, consider [sponsoring on GitHub](https://github.com/sponsors/michaelmsonne) or [buying me a coffee](https://www.buymeacoffee.com/sonnes).

## License

This project is licensed under the [MIT License](LICENSE.md).
