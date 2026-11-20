# Changelog

All notable changes to `empire-pack-csharp-ad-recon` are documented here, in the
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) format. Versions follow
[semver](https://semver.org): patch for a module fix, minor for a new module or
option, major for a removed or renamed module or a removed option.

## [Unreleased]

## [1.0.0]

### Added

- Initial release: 6 `csharp-ad-recon` modules.
  - `csharp_situational_awareness_adcollector`: ADCollector — fast AD recon
    (Kerberoast, AS-REP, delegation, ACLs); source vendored from
    `dev-2null/ADCollector` (BSD-3, `bf94d6b`).
    Closes https://github.com/BC-SECURITY/Empire-Sponsors/issues/1416
  - `csharp_situational_awareness_edd`: EDD — lightweight domain enumeration;
    source vendored from `FortyNorthSecurity/EDD` (license unspecified,
    `ce38301`).
    Closes https://github.com/BC-SECURITY/Empire-Sponsors/issues/1418
  - `csharp_situational_awareness_trufflesnout`: TruffleSnout — adversary-focused
    AD recon (cross-forest, trust); source vendored from `dsnezhkov/TruffleSnout`
    (license unspecified, `7c2f22e`).
    Closes https://github.com/BC-SECURITY/Empire-Sponsors/issues/1419
  - `csharp_situational_awareness_sharpedrchecker`: SharpEDRChecker — EDR product
    fingerprint; source vendored from `PwnDexter/SharpEDRChecker` (BSD-3,
    `393d896`).
    Closes https://github.com/BC-SECURITY/Empire-Sponsors/issues/1421
  - `csharp_situational_awareness_sharpshares`: SharpShares — multithreaded SMB
    share enumeration; source vendored from `mitchmoser/SharpShares` (MIT,
    `cd42cda`).
    Closes https://github.com/BC-SECURITY/Empire-Sponsors/issues/1422
  - `csharp_situational_awareness_sharpfinder`: SharpFinder — fast sensitive file
    discovery; source vendored from `s0lst1c3/SharpFinder` (GPL-3 — verify
    compatibility before release, `e33caed`).
    Closes https://github.com/BC-SECURITY/Empire-Sponsors/issues/1414

### License notes

- **EDD**: upstream has no LICENSE file — contact FortyNorthSecurity before release.
- **TruffleSnout**: upstream has no LICENSE file — contact dsnezhkov before release.
- **SharpFinder**: upstream is GPL-3 — may conflict with pack distribution model;
  verify compatibility or find a permissive alternative.
