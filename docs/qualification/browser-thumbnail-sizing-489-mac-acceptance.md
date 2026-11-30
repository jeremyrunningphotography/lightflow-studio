# LF-MAC-DEV-056 — #489 Mac acceptance and Windows transfer

The owner accepted I03 in full on November 30, 2026. Final Mac acceptance is **PASS**. The accepted implementation commit is `0da6b909456ff87f35fa6f5ffa9a61c823ef3be6`, tree `6cd97e6ae78f46104a038cc884b1607ca35bb7d5`. This record follows in a documentation-only commit. The accepted app package and issue-local Catalog remain in the Mac workspace. LF-MAC-DEV-056 and #489 remain active through coordinated delivery and merge.

| Iteration | Implementation source | Owner disposition |
| --- | --- | --- |
| I01 | `ca53eeaf2553f65eae09feba3f45fd2234f58870` | 17/17 pass. Requested compact sizing controls, Details spacing refinement and removal of the redundant folder label. |
| I02 | `5a1516470691c7f122a4bd5deeb7ad78248d9d0a` | 14/15 pass. Sizing slider appearance and interaction required refinement. |
| I03 | `0da6b909456ff87f35fa6f5ffa9a61c823ef3be6` | Final Mac PASS. The owner accepted all Mac implementation requirements, including corrected sizing controls, with no additional visual iteration required. |

I03 recorded 426 Mac Release passes, seven focused checks within that total, 16 Catalog safety passes, read-only preflight on the retained Catalog and two native launch/quit cycles with a disposable Catalog. The original I01–I03 ZIPs preserve the logs, manifests and source provenance, including native 2× Retina evidence.

## Accepted Details sizing

| Level | Thumbnail width | Thumbnail height | Row height | Automatic Preview column width |
| --- | ---: | ---: | ---: | ---: |
| Small | 72 | 40 | 50 | 86 |
| Medium | 98 | 54 | 64 | 112 |
| Large | 120 | 68 | 78 | 134 |
| Extra Large | 144 | 82 | 92 | 158 |
| Huge | 168 | 96 | 106 | 182 |
| Maximum | 192 | 110 | 120 | 206 |

Dimensions are logical units. Preserve a manually resized Preview column, center the Preview within the available interior, cap its box width to fit, and retain proportional fitting. Size changes preserve column width, visibility and order preferences.

The shared contract and Windows Grid adoption are already in accepted source. Windows Details integration, independent Windows validation and packaged owner acceptance remain pending. The transfer supplies the full accepted ancestry and instructions for a separately authorized assignment. One coordinated #489 implementation PR, exact-head CI and explicit merge authorization remain later gates.
