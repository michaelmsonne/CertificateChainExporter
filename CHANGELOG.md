# Changelog

All notable changes to Certificate Chain Exporter are documented in this file.

## [1.0.0] - 2026-12-29

### Added

- Windows console tool targeting .NET Framework 4.8.
- Authenticode signer certificate extraction from `.exe` and `.msi` files and so.
- Certificate-chain construction using Windows X509 APIs.
- PEM export containing the signer certificate and available chain certificates.
- Optional output path with automatic `<binary_name>.pem` default naming.
- Automatic creation of missing output directories and protection against overwriting the input binary.
- Color-coded console output for successful exports, warnings and errors.
- Plain-text output when console streams are redirected.
- Chain-status, certificate validity-date and UTC warning information.
- Complete README documentation, usage examples, implementation details and screenshot-based documentation.

### Notes

- Chain validity checks use the current system time and do not check certificate revocation.
- PEM export does not verify the signed file's signature or timestamp.
