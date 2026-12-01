# #517 cross-platform owner acceptance and qualification

The owner accepted Mac I02 and the corrected DARKMATTER package on December 1, 2026. LF-MAC-DEV-060 implemented the shared defaults and Mac behavior. LF-WIN-DEV-060 continued the same assignment number for independent Windows qualification and the Windows-only Details initialization correction.

| Preference | Accepted default |
| --- | --- |
| Window width | 1800 logical units |
| Window height | 1080 logical units |
| Left Locations panel width | 465 logical units |
| Grid thumbnail size | Large |
| Details thumbnail size | Large |
| Grid card presentation | Info |

Windows uses DIPs and macOS uses points. The first window fits the usable work area. The Locations preference retains its preferred width when available space constrains rendering. Valid saved geometry, thumbnail size, presentation and workspace state still take precedence. Grid and Details share the existing thumbnail-size preference.

## Mac I02

Accepted source `fc9252c5262c7976e4b272b36aac30c796f58e70`, tree `1da0c668bffb5436f02677c418d8efeb9e5c24f9`. This includes the previously accepted I01 geometry commit `4f61a3ba27b6beb046735ec4a524c1b72df867ba`.

Native Mac Release UI validation passed 163 tests with zero failures or skips. The arm64 package passed icon, dynamic-library and 291-file integrity checks. A fresh isolated profile opened in Info Grid with Large and a 465-point Locations preference. The preferred 1800 × 1080 window fitted to 1800 × 1021 on the tested 2× display. The populated package opened 30 generated images. Details inherited Large and a change to Medium carried back to Grid. Quit and reopen restored the folder, Details and Medium. Switching back to Grid preserved Preview. Catalog identity and Preview schema were verified after shutdown.

## Windows on DARKMATTER

Accepted source `b1069f4dfe0736f5c593094780902efd44849e89`, tree `b6747cd23c557f1c034fd4800bcb5c8c9a9d1fa8`. Compared with Mac I02, the only application change reapplies the shared thumbnail sizing model once the Windows WPF Details columns exist. This corrects the initial automatic Preview width from 112 to 134 DIPs for Large and preserves manual widths.

Focused native Release qualification passed 125 tests with zero failures or skips. The unchanged live Details regression verified Large geometry, automatic size changes and manual width preservation. The package passed SQLite runtime and Catalog backup protections, startup and graceful exit, FFmpeg payload and staged dependency validation. A fresh profile saved 1800 × 1080 geometry and the 465-DIP Locations preference, and live controls showed Info Grid and Large. A disposable populated Details fixture loaded 12 generated assets with Large, switched to Medium, reopened at Medium in the same folder, and returned to Large. The packaged tests used isolated profiles. Neither operating system's owner Catalog was used for engineering verification.

## Delivery record

The integration adds acceptance and registry documentation above the accepted Windows source. The initial full CI run reached a 1044-DIP Windows work area, where the Jobs panel reflow fixture expected a 1120-DIP window. The test now explicitly sets its minimum fixture width to 1120 DIPs, preserving the existing width, containment and preference assertions. Application source is identical to the accepted Windows candidate. Exact-head CI, the normal merge, and post-merge CI are recorded on issue #517 and its implementation PR. Historic maintenance is not warranted for a bounded preference-default change and Windows initialization correction. This record preserves the evidence in the qualification history.

The full documentation-only registry validator has a pre-existing mismatch on assignment 053, whose recorded `REL` activity code is absent from its validation regex. The same failure occurs on the accepted parent. Assignment 060 follows the existing same-number companion syntax. This mixed application and documentation delivery takes the full CI route.
