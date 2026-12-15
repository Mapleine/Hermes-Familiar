# Hermes Familiar 1.3.0 · Windows verification

Unsigned Windows build based on the 1.2.0 candidate. Testing used staged installations and synthetic requests. No live Hermes configuration, approval policy or installed helper was changed.

## Approval regressions

The fixtures in `test.cs` reconstruct the operations described in seven advisory samples. They contain no private requests. Each fixture is passed as text to the static analyzer and request formatter. Each check covers the level, key effects and inclusion of the complete command and estimate in the copyable text.

| Sample | Result | Effects |
| --- | --- | --- |
| #027 | CAUTION | Remote metadata download, saved response and Python JSON inspection |
| #028 | LOW | Local CIM hardware and NVIDIA GPU queries |
| #029 | CAUTION | Python here-document rewrites scripts |
| #030 | LOW | Python reads local inventory JSON and prints metadata |
| #031 | CAUTION | Script edit includes curl resume options and cleanup code as text |
| #032 | CAUTION | Parallel ranges, file append and removal of named temporary chunks |
| #033 | LOW | Local listeners and Windows firewall event records |

Counterexamples include mixed temporary and permanent deletion, recursive removal, wildcard targets, unknown code, sensitive reads, dynamic filenames, GPU changes, output redirection and a destructive command after a Python block. Ratings are advisory and cannot establish the safety of a command.

## Other checks

- All 50 scenes passed a 2,400-frame render sweep with hand counts and desk opacity. Separate checks cover the drawer, meter timing, eight palettes, saved preferences, four automatic selections, seven sizes and 288 weather comparisons. At a fixed daylight setting the 46 unchanged Moonleaf scenes matched the previous source over 48 frames each.
- All 20 scores and nine ambient loops passed the offline audio checks.
- Practice Windows letters displayed all three ratings and Copy request. Closing returned deny. The clipboard retry test used an isolated sink. Zoom, selection, Unicode, scrolling, stale and duplicate responses, question batches, menu exit and smoke checks passed.
- The installed Hermes transport contract was exercised with synthetic requests. Mismatched and overbroad responses failed closed. The plugin launches the letter helper from its own directory on demand.
- Upgrade rehearsals used copies of 1.2.0 with a standalone library, an existing profile plugin and a missing profile helper. Rollback restored the original file inventories and hashes. The updater checks both binary hashes from `Familiar-pair.sha256`. The manifest checks package consistency and is not a code signature.

## Windows build SHA-256

| File | SHA-256 |
| --- | --- |
| Hermes-chan.exe | `6CDEBCADE2FCD1B6E433E0F08DF201205756E789C61AA2736896CC9C90653019` |
| MoonleafLetter.exe | `CBC157B9B0C892122056AA18BE2DAE3FB1F360AFFA4DDB8D982A73579A4FF2B5` |

Each local rebuild creates a fresh pair manifest. The hashes above apply to the packaged binaries.

## Final release audit

- The published 1.0.0 portable ZIP passed upgrade and full file-hash rollback. The 1.2.0 preview passed portable, paired and missing-helper rehearsals. Retired originals are recognized by relative path and SHA-256 and preserved in the rollback backup.
- Cometline Sessions opens with Starfall Foundry on a fresh profile. The previous Cometline index migrated and survived a preferences save. Muted playback passed all four stations and all nine skies.
- Live approval, Copy Request and clarification delivery were reported by the maintainer before the station swap. Automated tests used synthetic data. Complex read-only PowerShell may still draw a cautious rating.
- MIT covers application and plugin code. See ASSET-LICENSE.md for creative content, including procedural work. No external runtime, Python package, third-party font, private audio master or retired archive is bundled.
