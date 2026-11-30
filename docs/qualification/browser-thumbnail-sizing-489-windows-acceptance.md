# #489 Windows owner acceptance and cross-platform qualification

The owner accepted Windows I01 in full, **26/26 PASS**, on accepted commit
`5cc4d64ffc2054f8d4b82ac0f4d53395069773a1`, tree
`2fd5878dcea0f1ff6bbeeabd351d0f7019155acd`. The initial checklist marked seven items
PASS and left nineteen blank. The subsequent explicit all-pass confirmation governs
every row below.

| # | Owner check | Result |
| --- | --- | --- |
| 1 | Grid Preview at all six sizes | PASS |
| 2 | Grid Info at all six sizes | PASS |
| 3 | Grid Hybrid at all six sizes | PASS |
| 4 | Slider styling, glyph buttons and no permanent size label | PASS |
| 5 | Dragging, snapping, track clicks and endpoints | PASS |
| 6 | Details Small, 72 × 40 | PASS |
| 7 | Details Medium, 98 × 54 | PASS |
| 8 | Details Large, 120 × 68 | PASS |
| 9 | Details Extra Large, 144 × 82 | PASS |
| 10 | Details Huge, 168 × 96 | PASS |
| 11 | Details Maximum, 192 × 110 | PASS |
| 12 | Automatic Preview width and Maximum-to-Small transition | PASS |
| 13 | Narrow manual Preview column | PASS |
| 14 | Manual width of 112 remains fixed | PASS |
| 15 | Column resizing, visibility and ordering | PASS |
| 16 | Horizontal scrolling and header alignment | PASS |
| 17 | Mouse-to-keyboard selection without a stale outline | PASS |
| 18 | Shift/Ctrl multi-selection and Ctrl+A | PASS |
| 19 | Home/End and paging at all Details sizes | PASS |
| 20 | Focus, Tab navigation and text-entry boundaries | PASS |
| 21 | Selection during sizing, sorting and layout switching | PASS |
| 22 | Selection when scrolling offscreen and back | PASS |
| 23 | Shared size across layouts and card modes | PASS |
| 24 | Grid mode buttons disabled in Details and previous mode restored | PASS |
| 25 | Size, layout and columns after restart | PASS |
| 26 | Navigation, Refresh, cached previews and responsiveness | PASS |

## Independent Windows qualification

The Windows baseline on the exact Mac-accepted source passed 50 focused tests.
The accepted I01 Windows package passed 101 focused tests and the full Windows
Release suite with 2,889 passed, zero failed and two existing skips (native
symlink capability and opt-in Premiere live acceptance). The shared Application,
Catalog and headless UI suites passed 141, 68 and 151 respectively. Premiere
Companion passed 90. The package passed dependency checks, Browser startup,
Catalog creation and reopen, backup and restore safeguards, and graceful
shutdown. Two additional startup and shutdown cycles exercised the same
issue-scoped acceptance Catalog. The owner build reported
`1.0.0+5cc4d64ffc2054f8d4b82ac0f4d53395069773a1`, executable SHA-256
`b7d3c875fd303c00e815e41a259f7525675207b9da0f3c818a31826794403c5a`.

The I01 archive retains the initial 12 dependency-related failures, the outdated
Details action eligibility expectation, and the missing-PDB build collision.
The final result followed pinned dependency preparation, an updated live action
test and a clean build after packaging finished.

## Mac acceptance preservation

[Mac I03 owner acceptance](browser-thumbnail-sizing-489-mac-acceptance.md) remains
PASS at `0da6b909456ff87f35fa6f5ffa9a61c823ef3be6`, tree
`6cd97e6ae78f46104a038cc884b1607ca35bb7d5`. The transfer at
`1cdcb8d153fcf413383d2b563455ee0868334327` adds documentation. The subsequent
production changes are confined to Windows WPF. The accepted Mac source and
shared sizing contract remain unchanged. Final integration documentation leaves
the accepted Windows production and test inputs intact. Exact-head and post-merge
CI provenance is recorded in the implementation PR and #489.

Query parity and richer card metadata remain scoped to #484 and #485 under #480.
