# csharp-ad-recon

C# Active Directory reconnaissance modules

## Modules

- `csharp_recon_adcollector`
- `csharp_recon_edd`
- `csharp_recon_trufflesnout`
- `csharp_recon_sharpedrchecker`
- `csharp_recon_sharpshares`
- `csharp_recon_sharpfinder`

## Sources and licenses

Every vendored source under `pack/module_source/csharp/<tool>/` is pinned to an
upstream commit. See `UPSTREAM.yaml` for full provenance.

<!-- sources:start -->
| Source | Upstream | Commit | License |
|---|---|---|---|
| `pack/module_source/csharp/ADCollector` | [dev-2null/ADCollector](https://github.com/dev-2null/ADCollector) | [`bf94d6b`](https://github.com/dev-2null/ADCollector/tree/bf94d6bcb40b99956ac29a1ed284b75434e68ee0) | BSD-3-Clause |
| `pack/module_source/csharp/CommandLineParserShim` | [commandlineparser/commandline](https://github.com/commandlineparser/commandline) | [`1e3607b`](https://github.com/commandlineparser/commandline/tree/1e3607b97af6141743edb3c434c06d5b492f6fb3) | none |
| `pack/module_source/csharp/EDD` | [FortyNorthSecurity/EDD](https://github.com/FortyNorthSecurity/EDD) | [`ce38301`](https://github.com/FortyNorthSecurity/EDD/tree/ce38301fedbe6e5326e656c02d9c63893a35aded) | unspecified — verify before release |
| `pack/module_source/csharp/MonoOptions` | [mono/mono](https://github.com/mono/mono) | [`0f53e9e`](https://github.com/mono/mono/tree/0f53e9e151d92944cacab3e24ac359410c606df6) | MIT |
| `pack/module_source/csharp/NLogShim` | [NLog/NLog](https://github.com/NLog/NLog) | [`db67c1c`](https://github.com/NLog/NLog/tree/db67c1c9852bf9e246426dacd6422d3e6a0a445a) | none |
| `pack/module_source/csharp/SharpEDRChecker` | [PwnDexter/SharpEDRChecker](https://github.com/PwnDexter/SharpEDRChecker) | [`393d896`](https://github.com/PwnDexter/SharpEDRChecker/tree/393d8968b5c59d956c3dc84ac1edd2f44600b77a) | BSD-3-Clause |
| `pack/module_source/csharp/SharpFinder` | [s0lst1c3/SharpFinder](https://github.com/s0lst1c3/SharpFinder) | [`e33caed`](https://github.com/s0lst1c3/SharpFinder/tree/e33caed1d9ea9871673050d96e04422ebedbf5ee) | GPL-3.0 — may conflict with pack distribution; verify compatibility |
| `pack/module_source/csharp/SharpShares` | [mitchmoser/SharpShares](https://github.com/mitchmoser/SharpShares) | [`cd42cda`](https://github.com/mitchmoser/SharpShares/tree/cd42cdad83256797d56e30fc936e87c6f142acb7) | MIT |
| `pack/module_source/csharp/TruffleSnout` | [dsnezhkov/TruffleSnout](https://github.com/dsnezhkov/TruffleSnout) | [`7c2f22e`](https://github.com/dsnezhkov/TruffleSnout/tree/7c2f22e246ef704bc96c396f66fa854e9ca742b9) | unspecified — verify before release |
<!-- sources:end -->
