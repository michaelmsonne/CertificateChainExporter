# Certificate Chain Exporter

<p align="center">
  <a href="https://github.com/michaelmsonne/CertificateChainExporter/releases/latest"><img alt="GitHub release" src="https://img.shields.io/github/v/release/michaelmsonne/CertificateChainExporter?include_prereleases&logo=github"></a>
  <a href="https://github.com/michaelmsonne/CertificateChainExporter"><img src="https://img.shields.io/github/downloads/michaelmsonne/CertificateChainExporter/total.svg" alt="Total Downloads"></a>
  <a href="https://www.linkedin.com/in/michaelmsonne/"><img alt="Made by" src="https://img.shields.io/static/v1?label=made%20by&message=Michael%20Morten%20Sonne&color=04D361"></a>
  <a href="https://github.com/michaelmsonne/CertificateChainExporter"><img src="https://img.shields.io/github/languages/top/CertificateChainExporterATE/CertificateChainExporter.svg"></a>
  <a href="https://github.com/michaelmsonne/CertificateChainExporter/issues"><img alt="GitHub issues" src="https://img.shields.io/github/issues/michaelmsonne/CertificateChainExporter"></a>
  <a href="https://github.com/michaelmsonne/CertificateChainExporter/pulls"><img alt="GitHub pull requests" src="https://img.shields.io/github/issues-pr/michaelmsonne/CertificateChainExporter"></a>
  <a href="https://github.com/michaelmsonne/CertificateChainExporter"><img src="https://img.shields.io/github/languages/code-size/CertificateChainExporter/CertificateChainExporter.svg"></a>
  <img src="https://visitor-badge.laobi.icu/badge?page_id=michaelmsonne.CertificateChainExporter.README" alt="Visitors">
  <a href="https://www.microsoft.com/windows"><img src="https://img.shields.io/badge/platform-Windows-blue" alt="Platform: Windows"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet-framework/net48"><img src="https://img.shields.io/badge/.NET%20Framework-4.8-purple" alt=".NET Framework 4.8"></a>
  <a href="https://github.com/michaelmsonne/CertificateChainExporter/blob/main/LICENSE.md"><img src="https://img.shields.io/badge/License-MIT-yellow.svg" alt="License: MIT"></a><br>
  <a href="https://www.buymeacoffee.com/sonnes" target="_blank"><img src="https://cdn.buymeacoffee.com/buttons/v2/default-yellow.png" alt="Buy Me A Coffee" style="height: 30px !important;width: 117px !important;"></a>
</p>

<div align="center">
  <a href="https://github.com/michaelmsonne/CertificateChainExporter/issues/new?assignees=&labels=bug&template=01_BUG_REPORT.md&title=bug%3A+">Report a Bug</a>
  ·
  <a href="https://github.com/michaelmsonne/CertificateChainExporter/issues/new?assignees=&labels=enhancement&template=02_FEATURE_REQUEST.md&title=feat%3A+">Request a Feature</a>
  .
  <a href="https://github.com/michaelmsonne/CertificateChainExporter/discussions">Ask a Question</a>
</div>

## Contents

- [Introduction](#introduction)
- [Features](#features)
- [Getting started](#getting-started)
- [Usage](#usage)
- [How the tool works](#how-the-tool-works)
- [Chain checks and signature verification](#chain-checks-and-signature-verification)
- [Repository structure](#repository-structure)
- [Contributing and support](#contributing-and-support)
- [License](#license)

## Introduction

A Windows command-line tool written in C# that exports an Authenticode signing certificate and its available certificate chain to a PEM file.

Sometimes, when digging around in strange corners, you find interesting files! Some time ago, I found `CertificateChainExporter.exe`, a Microsoft code-signed tool downloaded from [https://download.microsoft.com/download/8066229f-xxxx-xxxx-xxxx-6ba24977xxxx/CertificateChainExporter.exe](https://download.microsoft.com/download/8066229f-xxxx-xxxx-xxxx-6ba24977xxxx/CertificateChainExporter.exe), and wanted to share the discovery here 🤣

In my Microsoft Defender XDR view, the file appeared with **Unknown** reputation and low prevalence. That observation does not mean Defender XDR cannot recognize the file or that the file is unsafe.

This repository provides a separate C# implementation that exports code-signing certificate chains to PEM files; **it is not the original Microsoft tool**, with a few more features added into it over the one from Microsoft.

### Discovery screenshots

**Microsoft digital signature and certificate chain**

![Microsoft signature details and certificate chain for CertificateChainExporter.exe](docs/images/microsoft-signature.png)

**Microsoft Defender XDR file details**

![Defender XDR showing unknown reputation and low prevalence for CertificateChainExporter.exe](docs/images/defender-xdr.png)

**Download history**

![Microsoft Edge download history showing CertificateChainExporter.exe](docs/images/edge-download.png)

**VirusTotal result**

![VirusTotal result for CertificateChainExporter.exe](docs/images/virustotal-certificatechainexporter.png)

Unknown file here too..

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

### Console examples (my tool)

**Chain warning example** - exporting `packit.msi` found a certificate that is outside its validity period at the current system time:

![Certificate chain warning when exporting packit.msi](docs/images/console-warning-packit.png)

**Passing chain example** - exporting `MicrosoftEntraPrivateNetworkConnectorInstaller.1.5.5130.0.exe` produced a three-certificate chain that passed at the current system time:

![Certificate chain exported successfully for a signed installer](docs/images/console-passed-installer.png)

### Console example (Microsoft original)

The original Microsoft-signed `CertificateChainExporter.exe` produced `addata.pem` for `MicrosoftEntraPrivateNetworkConnectorInstaller.1.5.5130.0.exe`, reported one signing chain and exported three certificates:

![Microsoft original CertificateChainExporter console output for a signed installer](docs/images/console-microsoft-original.png)
Note: that the Microsoft original tool does not report chain warnings or validity issues, and it does not create missing output directories.

### Exit codes

| Code | Meaning |
|------|---------|
| `0` | Certificates were exported, including when chain checks produced a warning |
| `1` | An input, certificate, or file operation failed |
| `2` | The number of command-line arguments was invalid |

## How the tool works

### Libraries and framework

The application is a native Windows console executable targeting **.NET Framework 4.8**. It uses framework libraries from the project references; no third-party NuGet packages are required.

| Library or namespace | Purpose |
|----------------------|---------|
| `System` | Console output, strings, conversions, exceptions and base application types. |
| `System.IO` | File existence checks, path handling, directory creation and UTF-8 file output. |
| `System.Security.Cryptography` | Cryptographic exception types used while reading signed files and certificates. |
| `System.Security.Cryptography.X509Certificates` | Authenticode signer extraction, `X509Certificate2`, `X509Chain`, chain elements and chain status. |
| `System.Text` | `StringBuilder` assembly and UTF-8 encoding without a byte-order mark. |
| Windows certificate APIs exposed through .NET | Resolve the signed file's signer certificate and build the available chain. |

The project is a .NET Framework 4.8 console application, so it is Windows-native and does not require a cross-platform .NET runtime installation.

### Processing flow

1. **Validate arguments** - The application accepts one required binary path and one optional PEM output path. With no arguments or too many arguments, it prints the usage text and exits with code `2`.
2. **Resolve paths** - The input is converted to a full path and must exist. A relative output path is resolved from the current directory. If no output path is provided, the tool uses `<binary_name>.pem`.
3. **Protect the input** - The tool refuses to overwrite the input binary when the input and output paths resolve to the same location.
4. **Create directories** - Any missing directory in the output path is created automatically.
5. **Read the Authenticode signer** - `X509Certificate.CreateFromSignedFile(binaryPath)` reads the certificate embedded in the signed file. It is wrapped in `X509Certificate2` for chain-building operations.
6. **Build the certificate chain** - `X509Chain.Build(signer)` asks Windows to build the available chain from the signer to trusted or higher-level certificates. Revocation checking is disabled with `X509RevocationMode.NoCheck`.
7. **Serialize chain certificates** - Each `X509ChainElement.Certificate.RawData` value is Base64-encoded, wrapped at 64 characters, and written with `-----BEGIN CERTIFICATE-----` and `-----END CERTIFICATE-----` delimiters. Certificates follow the chain order, beginning with the signer.
8. **Write the output** - The complete PEM text is written as UTF-8 without a byte-order mark. The output file is overwritten if it already exists.
9. **Report success or warnings** - The console reports the input path, output path, certificate count and chain status. Green indicates success, yellow indicates a chain warning, and red indicates an error. Redirected streams remain plain text.
10. **Report validity issues** - If the chain does not pass, the tool prints chain and element status and identifies certificates flagged with `X509ChainStatusFlags.NotTimeValid`, including their subject and UTC validity period.

### PEM output format

The result is a text file containing one or more certificate blocks:

```text
-----BEGIN CERTIFICATE-----
Base64 certificate data, wrapped at 64 characters
-----END CERTIFICATE-----
-----BEGIN CERTIFICATE-----
Next certificate
-----END CERTIFICATE-----
```

The tool exports the certificates found in the Windows chain. It does not add certificates that Windows could not build into the chain.

## Chain checks and signature verification

Chain building checks certificate validity at the current system time and does not check revocation. Available certificates are exported even if those checks fail, with a warning; the chain may be incomplete. A signing certificate can be expired today while a signature remains valid because of a trusted timestamp.

**Exporting a certificate chain does not verify the file's signature or timestamp.** Use Windows Authenticode verification separately, for example:

```powershell
Get-AuthenticodeSignature -LiteralPath 'C:\path\to\installer.exe' | Format-List Status, StatusMessage
```

## Repository structure

| Path | Description |
|------|-------------|
| `src/CertificateChainExporter/` | Visual Studio solution and C# application |
| `docs/images/` | Screenshots |
| [CHANGELOG.md](CHANGELOG.md) | Version history |
| [SECURITY.md](SECURITY.md) | Security policy |
| [LICENSE.md](LICENSE.md) | License terms |

## Contributing and support

Bug reports, feature requests, and pull requests are welcome. Please include clear reproduction steps and relevant environment details when reporting a problem. Open an [issue](../../issues) or start a [discussion](../../discussions); for security concerns, follow [SECURITY.md](SECURITY.md).

Created by [Michael Morten Sonne](https://github.com/michaelmsonne). If this project helps you, consider [sponsoring on GitHub](https://github.com/sponsors/michaelmsonne) or [buying me a coffee](https://www.buymeacoffee.com/sonnes).

## License

This project is licensed under the [MIT License](LICENSE.md).
