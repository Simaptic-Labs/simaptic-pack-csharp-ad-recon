# csharp-ad-recon

C# Active Directory reconnaissance modules — domain enumeration, trust
mapping, EDR detection, share discovery, and file search.

## Modules

| Module ID | Tool | Description |
|-----------|------|-------------|
| `csharp_recon_adcollector` | ADCollector | AD enumeration via LDAP/ADWS — trusts, GPOs, ACLs, delegation, LAPS |
| `csharp_recon_edd` | EDD | Enumerate Domain Data — users, groups, computers, GPOs, OUs, trusts |
| `csharp_recon_trufflesnout` | TruffleSnout | Iterative AD trust discovery and enumeration |
| `csharp_recon_sharpedrchecker` | SharpEDRChecker | Detect EDR/AV products via processes, drivers, services, registry |
| `csharp_recon_sharpshares` | SharpShares | Enumerate accessible network shares across domain computers |
| `csharp_recon_sharpfinder` | SharpFinder | Find files by extension/keyword across file systems and shares |
