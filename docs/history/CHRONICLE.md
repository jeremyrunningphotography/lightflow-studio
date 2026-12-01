# Lightflow Studio Development Chronicle

**AI-authored draft for factual and editorial acceptance.** LF-ANY-DOC-020 prepared this record of a human-directed, AI-assisted software project. It is written in third person; it does not speak for Jeremy Running or reconstruct private thoughts and dialogue.

## Scope and reading conventions

This first edition covers **July 20–October 12, 2026, inclusive, in America/Los_Angeles**. All dated headings and release publication times use Pacific daylight time (UTC−07:00). October 12 is still in progress at preparation: this edition records evidence available at the research checkpoint, not a claim to have observed the remainder of that day. Later acceptance or merges must not be projected backward. The accepted main snapshot is `d1531a2f3d2caf282e1215b53615978a6ace5cd1`; separately identified Draft branches are evidence of pending work.

The chronology is selective. Entries group related changes into milestones rather than enumerate every commit. Dates normally identify GitHub merge events, not the first proposal, implementation start, successful run or owner acceptance. Where those differ, the text says so. A merged source change establishes repository delivery; it does not independently reproduce its runtime behavior. Published releases provide a separate distribution boundary.

Evidence labels distinguish **record** (commits, merge/publication metadata and inspected snapshots), **report** (contemporary implementation or validation claims), **conversation summary** (recovered, indirect accounts), **retrospective** (later reconciliation), **interpretation** (editorial reading), and **unknown**. These are claim-level distinctions: a contemporary PR can verify its branch name while only reporting its test results. The [source index](SOURCES.md) gives immutable merge snapshots, dates and limitations. References such as **P243** and **I299** identify entries there. Historical research documents retain their original pending or failed checkpoints; subsequent acceptance supersedes a disposition only within its stated scope.

## July: from workflow trouble to a named Windows utility

### July 20–21 — LUT export trouble in the recovered account

**Conversation summary.** The earliest recovered discussion concerns failed Kyno 1.9.0.2 exports. Removing a DJI-supplied LUT reportedly allowed export; adding it caused immediate failure even though preview worked. A later assistant diagnostic suggested an unsupported internal INSERT protocol and threading path. That explanation remains a hypothesis. Neither the original transcript nor an independent reproduction was inspected for this edition. These are the earliest recovered motivating problems, not proof of the project's absolute beginning. [O1: accepted origins](research/ORIGINS.md), [I428](https://github.com/jeremyrunningphotography/lightflow-studio/issues/428).

### July 22 — Premiere recovery and the Toolkit proposal

**Conversation summary.** The recovered sequence moves through clips with AAC errors, a reportedly usable Premiere recovery export, Normal/Salvage/Video-only recovery choices, and a request to export separate clips from one Premiere timeline. It records user acceptance of a broader toolkit and then native WPF without a Python runtime. The assistant claimed a Python/FFmpeg Jeremy Media Toolkit v0.1 ZIP at 1:41 p.m., followed by a WPF v0.2 ZIP at 1:48 p.m. The latter was described as not compile-tested. Neither ZIP was inspected or demonstrated to run. This is evidence of reported human direction and assistant delivery claims, not verified pre-repository functionality. [O1](research/ORIGINS.md), [O2: provenance inventory](research/SOURCE_INVENTORY.md).

### July 22 — the first independently verified source and agent branches

**Record.** At 5:39:34 p.m., parentless commit `347082726a97c90af337a352b4c25b5f85acc115` recorded Jeremy Media Toolkit v0.2. Its .NET 8/WPF tree contained batch encoding, LUT selection, recovery modes, inspection, verification, rewrap, proxies, contact sheets and an experimental Premiere helper. Source presence corroborates a committed application, not the earlier ZIPs or successful distribution. GitHub repository creation at July 23 00:40:20 UTC is July 22 5:40:20 p.m. locally. The UTC/local distinction explains the earlier July 23 origin description. [G1: initial source](https://github.com/jeremyrunningphotography/lightflow-studio/tree/347082726a97c90af337a352b4c25b5f85acc115), [O1](research/ORIGINS.md).

The root tree had no test project. A regression-test commit followed at 5:58 p.m.; PRs #1–#4 then introduced LUT library configuration, broader unit coverage, settings and dark studio branding that evening. Their `agent/` branch names are contemporary evidence of agent-style implementation. PR #2 reported extracting deterministic logic from WPF and fifty tests. Account attribution and branch prose do not identify a particular model or prove the exact human/AI division of work. [G2: first tests](https://github.com/jeremyrunningphotography/lightflow-studio/commit/f52e59a9f8c5e32d879fa04d10ec8cc3f891812b), [P1](https://github.com/jeremyrunningphotography/lightflow-studio/pull/1), [P2](https://github.com/jeremyrunningphotography/lightflow-studio/pull/2), [P3](https://github.com/jeremyrunningphotography/lightflow-studio/pull/3), [P4](https://github.com/jeremyrunningphotography/lightflow-studio/pull/4).

### July 23 — Lightflow Studio and packaging foundations

**Record.** PR #5 merged the application rename at 5:45 a.m., including executable, namespaces, UI, settings, scripts, tests and documentation. It does not establish when GitHub's repository itself was renamed. Advanced encoding presets, per-file selection, destination choices and health checks followed. PR #12 introduced verified Windows release-pipeline infrastructure; the initial source had already included a simpler publishing script. A packaging workflow is a distribution capability, not evidence that each intervening version was publicly released. [P5](https://github.com/jeremyrunningphotography/lightflow-studio/pull/5), [P6](https://github.com/jeremyrunningphotography/lightflow-studio/pull/6), [P8](https://github.com/jeremyrunningphotography/lightflow-studio/pull/8), [P9](https://github.com/jeremyrunningphotography/lightflow-studio/pull/9), [P11](https://github.com/jeremyrunningphotography/lightflow-studio/pull/11), [P12](https://github.com/jeremyrunningphotography/lightflow-studio/pull/12).

### July 24–25 — planning becomes durable

**Record and interpretation.** Architecture, product vision, roadmap, issue templates and backlog tooling entered through PR #48; capability Epics #26–#33 were created July 24. The early #1–#7 records are PRs, not issues. This is the earliest verified issue-based product planning in the survey. The roadmap's 0.8.1 baseline described a media utility and proposed much broader processing and workflow families; future version assignments were plans. They must not be read as a list of shipped features. PR #49 removed unused scripts and stale instructions the next day, an early pruning of development support material. The record does not establish that process overhead motivated every deletion. [P48](https://github.com/jeremyrunningphotography/lightflow-studio/pull/48), [P49](https://github.com/jeremyrunningphotography/lightflow-studio/pull/49), [I26](https://github.com/jeremyrunningphotography/lightflow-studio/issues/26), [D1: historical roadmap](https://github.com/jeremyrunningphotography/lightflow-studio/blob/d1531a2f3d2caf282e1215b53615978a6ace5cd1/docs/ROADMAP.md).

PR #49's footer attributes its generation to Claude Code. That is contemporary tool attribution in the PR, not independent proof of the model used or every contribution. Earlier agent-prefixed branches do not supply equivalent identities. [P49](https://github.com/jeremyrunningphotography/lightflow-studio/pull/49).

## August: durable media identity and a review workbench

### August 9–10 — playback, trimming and typed Jobs

**Record.** The next substantial merged group adds reusable Flyleaf playback, persistent per-file trim editing and frame-accurate range-aware encoding. PR #61's trim regression fixes show that the initial editor required correction. A shared typed job model and persistent Encoding History with Review & Rerun separated execution from durable provenance. PR #68 protected unfinished outputs with Lightflow partial files and validation before finalization. These features developed the utility's underlying safety and playback machinery before the Browser became its main working surface. [P56](https://github.com/jeremyrunningphotography/lightflow-studio/pull/56), [P57](https://github.com/jeremyrunningphotography/lightflow-studio/pull/57), [P59](https://github.com/jeremyrunningphotography/lightflow-studio/pull/59), [P61](https://github.com/jeremyrunningphotography/lightflow-studio/pull/61), [P62](https://github.com/jeremyrunningphotography/lightflow-studio/pull/62), [P64](https://github.com/jeremyrunningphotography/lightflow-studio/pull/64), [P68](https://github.com/jeremyrunningphotography/lightflow-studio/pull/68).

### August 10 — the first surviving application release

**Record.** v0.15.0 was published at 3:54 p.m. Its notes call it a standalone media-utility checkpoint before a folder-first Browser and Catalog evolution. The surviving tag targets the partial-output protection commit. Earlier Toolkit versions, version proposals and package scripts are not equivalent publication records; v0.15.0 is the earliest surviving application release in the inspected refs, not necessarily the first application build. [R015](https://github.com/jeremyrunningphotography/lightflow-studio/releases/tag/v0.15.0).

### August 10–14 — Catalog becomes precious data

**Record.** PR #84 established a consequential ownership distinction: Catalog identity and authored intent are precious; Previews and derived metadata are rebuildable. It selected local single-process SQLite, pooled connections, explicit transactions, forward migrations, foreign keys, WAL and Catalog FULL durability. The architecture PR itself did not create the database. Separate PRs implemented schema/migrations, storage configuration, logical Media Roots with per-machine mappings, stable Asset identity and source fingerprints, then backup, integrity and recovery. Physical path changes were no longer intended to create new media identities. [P84](https://github.com/jeremyrunningphotography/lightflow-studio/pull/84), [P85](https://github.com/jeremyrunningphotography/lightflow-studio/pull/85), [P86](https://github.com/jeremyrunningphotography/lightflow-studio/pull/86), [P87](https://github.com/jeremyrunningphotography/lightflow-studio/pull/87), [P88](https://github.com/jeremyrunningphotography/lightflow-studio/pull/88), [P89](https://github.com/jeremyrunningphotography/lightflow-studio/pull/89).

This choice later constrained Mac portability: backups and closed transfer could use network transport, but a live network Catalog was not assumed safe merely because media lived on a NAS. The later storage work refined an existing durability boundary rather than inventing Catalog ownership in October. [P84](https://github.com/jeremyrunningphotography/lightflow-studio/pull/84), [P375](https://github.com/jeremyrunningphotography/lightflow-studio/pull/375).

### August 14–16 — derived work and filesystem discovery

**Record.** Preview persistence, normalized metadata, disk-backed thumbnails and maintenance arrived separately from Catalog. Asynchronous enumeration, explicit discovery/reconciliation, derived-work scheduling and watcher hints followed. The split mattered: filesystem observations could refresh technical state while preserving authored decisions, and Preview rebuilds could remain disposable. Watchers were hints with authoritative refresh fallback, not an independent identity authority. [P94](https://github.com/jeremyrunningphotography/lightflow-studio/pull/94), [P95](https://github.com/jeremyrunningphotography/lightflow-studio/pull/95), [P96](https://github.com/jeremyrunningphotography/lightflow-studio/pull/96), [P97](https://github.com/jeremyrunningphotography/lightflow-studio/pull/97), [P102](https://github.com/jeremyrunningphotography/lightflow-studio/pull/102), [P103](https://github.com/jeremyrunningphotography/lightflow-studio/pull/103), [P104](https://github.com/jeremyrunningphotography/lightflow-studio/pull/104), [P105](https://github.com/jeremyrunningphotography/lightflow-studio/pull/105).

### August 16–19 — Browser and the dark application shell

**Record.** The dark-only shell, folder navigation, virtualized thumbnail grid, selection, workspace persistence, sorting/filtering/search and recursive scope created a coherent media-browsing surface. A redundant title band was removed during this sequence. The installer also moved to a per-machine Program Files model. These were individual issue-linked slices, visible in branch names, rather than a single replacement commit. Workspace persistence here preceded the fuller Browser/Player relaunch experience added in September. [P114](https://github.com/jeremyrunningphotography/lightflow-studio/pull/114), [P116](https://github.com/jeremyrunningphotography/lightflow-studio/pull/116), [P119](https://github.com/jeremyrunningphotography/lightflow-studio/pull/119), [P120](https://github.com/jeremyrunningphotography/lightflow-studio/pull/120), [P117](https://github.com/jeremyrunningphotography/lightflow-studio/pull/117), [P122](https://github.com/jeremyrunningphotography/lightflow-studio/pull/122), [P123](https://github.com/jeremyrunningphotography/lightflow-studio/pull/123), [P129](https://github.com/jeremyrunningphotography/lightflow-studio/pull/129).

### August 21–22 — integrated review, In/Out and authored tile state

**Record.** Browser-integrated Player/Viewer presentation merged August 21. Persistent In/Out review ranges, full-resolution screengrabs and authored asset-state display followed August 22. The working range represented review intent without rewriting sources. A packaged shutdown deadlock was corrected during the same period, a reminder that feature integration and application lifecycle reliability developed together. [P132](https://github.com/jeremyrunningphotography/lightflow-studio/pull/132), [P137](https://github.com/jeremyrunningphotography/lightflow-studio/pull/137), [P140](https://github.com/jeremyrunningphotography/lightflow-studio/pull/140), [P142](https://github.com/jeremyrunningphotography/lightflow-studio/pull/142), [P143](https://github.com/jeremyrunningphotography/lightflow-studio/pull/143).

### August 23–24 — one Color intent across preview and output

**Record.** Catalog Color assignments and the managed LUT library led into a Flyleaf GPU post-processing seam, live Player LUT preview and persistent bypass, Encoding materialization and Color-aware Previews. The architecture kept Camera and Creative intent durable while each consumer rendered or encoded it through its own adapter. This was broader than the original batch LUT picker: review appearance and exported output now shared authored intent. Source integration does not imply calibrated cross-platform color parity. [P151](https://github.com/jeremyrunningphotography/lightflow-studio/pull/151), [P154](https://github.com/jeremyrunningphotography/lightflow-studio/pull/154), [P155](https://github.com/jeremyrunningphotography/lightflow-studio/pull/155), [P163](https://github.com/jeremyrunningphotography/lightflow-studio/pull/163), [P164](https://github.com/jeremyrunningphotography/lightflow-studio/pull/164).

### August 24–27 — Export becomes an action and Jobs owns execution

**Record.** Jobs lifecycle, output planning, a focused Export modal, an independent global per-file scheduler, compact activity and full Jobs management changed the workflow from a dedicated Encoding workspace into Browser/Player → Export → Jobs. PR #184 revised submission review and safer defaults before the dedicated Export workspace was retired. The architectural separation was durable immutable per-file intent versus live queue/execution ownership. Later capability plans could not safely be treated as permission to create competing schedulers. [P173](https://github.com/jeremyrunningphotography/lightflow-studio/pull/173), [P177](https://github.com/jeremyrunningphotography/lightflow-studio/pull/177), [P178](https://github.com/jeremyrunningphotography/lightflow-studio/pull/178), [P182](https://github.com/jeremyrunningphotography/lightflow-studio/pull/182), [P184](https://github.com/jeremyrunningphotography/lightflow-studio/pull/184), [P179](https://github.com/jeremyrunningphotography/lightflow-studio/pull/179), [P188](https://github.com/jeremyrunningphotography/lightflow-studio/pull/188), [P189](https://github.com/jeremyrunningphotography/lightflow-studio/pull/189).

### August 27–28 — Subclips and corrections to review behavior

**Record.** Durable named Subclips, their Player management surface and Export materialization merged August 27. Crossing Set In/Out now cleared the opposing boundary rather than preserving an invalid range. Naming and creation/rename/default UX corrections followed August 28. The sequence preserves refinement after initial implementation instead of presenting the first Subclip PR as the final interaction. Subclips remained Catalog ranges over sources, not duplicated media. [P191](https://github.com/jeremyrunningphotography/lightflow-studio/pull/191), [P193](https://github.com/jeremyrunningphotography/lightflow-studio/pull/193), [P194](https://github.com/jeremyrunningphotography/lightflow-studio/pull/194), [P195](https://github.com/jeremyrunningphotography/lightflow-studio/pull/195), [P197](https://github.com/jeremyrunningphotography/lightflow-studio/pull/197), [P200](https://github.com/jeremyrunningphotography/lightflow-studio/pull/200).

### August 28–31 — roadmap maintenance and workspace polish

**Record and interpretation.** PR #202 documented continuous GitHub roadmap hygiene. Issue status, native relationships and Epic completion were becoming part of engineering delivery rather than an optional summary. Browser Preview/Info/Hybrid views and Subclip state, single-instance startup and a Settings redesign completed this period. AGENTS.md had entered the tracked history during the Export revisions on August 25; its later rules must not be projected onto the July agent branches. [P202](https://github.com/jeremyrunningphotography/lightflow-studio/pull/202), [P204](https://github.com/jeremyrunningphotography/lightflow-studio/pull/204), [P208](https://github.com/jeremyrunningphotography/lightflow-studio/pull/208), [P209](https://github.com/jeremyrunningphotography/lightflow-studio/pull/209), [G3: early agent instructions](https://github.com/jeremyrunningphotography/lightflow-studio/commit/b69e4b54f538a0644d70aab1d0cd4a378af5b000).

## September: organization, integrations and stable releases

### September 1–4 — Collections and authored organization

**Record.** Indexed metadata/state filtering and choosing a paused frame as durable Browser Preview preceded Catalog Collections, Collection Sets and membership. Browser hierarchy and organization commands then exposed them; ratings, flags, labels and keywords followed September 4. This sequence extended Catalog from stable identity into daily preparation decisions while retaining the distinction between authored organization and derived metadata. [P211](https://github.com/jeremyrunningphotography/lightflow-studio/pull/211), [P218](https://github.com/jeremyrunningphotography/lightflow-studio/pull/218), [P219](https://github.com/jeremyrunningphotography/lightflow-studio/pull/219), [P220](https://github.com/jeremyrunningphotography/lightflow-studio/pull/220), [P221](https://github.com/jeremyrunningphotography/lightflow-studio/pull/221), [P222](https://github.com/jeremyrunningphotography/lightflow-studio/pull/222).

### September 6–7 — file operations and the second surviving release

**Record.** Explorer-style copy/move/rename/delete with adaptive Jobs tracking merged September 6, alongside explicit Export destination modes and Apple-compatible HEVC MP4 tagging. v0.39.0 was published at **September 7, 12:31 a.m. PDT** (07:31 UTC). Its changelog spans the Catalog/Browser/review evolution since v0.15.0. The jump between surviving tags does not establish that every intervening minor version was publicly released. [P228](https://github.com/jeremyrunningphotography/lightflow-studio/pull/228), [P230](https://github.com/jeremyrunningphotography/lightflow-studio/pull/230), [P232](https://github.com/jeremyrunningphotography/lightflow-studio/pull/232), [R039](https://github.com/jeremyrunningphotography/lightflow-studio/releases/tag/v0.39.0).

### September 7–8 — a shared contextual Right Panel

**Record.** The core Inspector, Subclips and compact Jobs converged on one contextual Right Panel. Durable descriptions and safe bulk editing followed. This reduced competing side surfaces while reusing existing Catalog, metadata and playback owners. The README audit also removed outdated primary-workflow claims: retained backend utility capabilities were not all current user-facing entry points. Documentation was becoming a statement of actual product behavior rather than accumulated feature history. [P235](https://github.com/jeremyrunningphotography/lightflow-studio/pull/235), [P236](https://github.com/jeremyrunningphotography/lightflow-studio/pull/236), [P237](https://github.com/jeremyrunningphotography/lightflow-studio/pull/237), [P239](https://github.com/jeremyrunningphotography/lightflow-studio/pull/239), [P240](https://github.com/jeremyrunningphotography/lightflow-studio/pull/240).

### September 9 — Browser responsiveness changes the presentation order

**Record and report.** PR #243 allowed known Catalog media to appear before asynchronous filesystem reconciliation, explicitly marked as being checked. Its synthetic report measured a 200-file revisit's initial Catalog presentation at 6.4 ms versus 286.8 ms previously, while reconciliation still took about 303 ms. This was a presentation-order change with generation/cancellation protection, not removal of authoritative validation or a general real-library latency guarantee. The distinction is important because loading problems remained a recurring thread. [P243](https://github.com/jeremyrunningphotography/lightflow-studio/pull/243), [D2: measurement report](https://github.com/jeremyrunningphotography/lightflow-studio/blob/d1531a2f3d2caf282e1215b53615978a6ace5cd1/docs/performance/browser-131.md).

Transient Player review controls also merged that day. Separately, a dependency-only release mirrored unchanged pinned FFmpeg bytes after the upstream download returned 404. It repaired acquisition provenance without constituting a Lightflow application release. [P246](https://github.com/jeremyrunningphotography/lightflow-studio/pull/246), [RDEP](https://github.com/jeremyrunningphotography/lightflow-studio/releases/tag/dependency-ffmpeg-9.0.1-6-g9d4ca21220).

### September 10 — workspace return, filmstrip and Details

**Record.** Browser/Player workspace restoration across relaunch, Browser-context filmstrip navigation and responsive accurate seeking, a shared sortable Details view, and approved startup/application identity merged as separate slices. These made review continuity a product concern across launch and navigation, beyond the earlier saved layout settings. Their validation reports include packaged review gates, but exact owner feedback should be attributed through recorded acceptance rather than imagined from the resulting design. [P248](https://github.com/jeremyrunningphotography/lightflow-studio/pull/248), [P249](https://github.com/jeremyrunningphotography/lightflow-studio/pull/249), [P251](https://github.com/jeremyrunningphotography/lightflow-studio/pull/251), [P252](https://github.com/jeremyrunningphotography/lightflow-studio/pull/252).

### September 14–17 — Premiere moves beyond the experimental helper

**Record and attributed decision.** The accepted UXP research in PR #262 recorded Jeremy's selection of a modern companion with an authenticated loopback HTTP bridge, Catalog identities and one-way reconciliation/conflict detection. The prototype's feasibility did not itself productionize integration. Production source-media handoff merged September 16; native Subclip handoff followed September 17. This was distinct from the experimental helper in the first Toolkit tree. [P262](https://github.com/jeremyrunningphotography/lightflow-studio/pull/262), [P264](https://github.com/jeremyrunningphotography/lightflow-studio/pull/264), [P268](https://github.com/jeremyrunningphotography/lightflow-studio/pull/268).

### September 14–16 — loading and shutdown investigations alter validation

**Record and report.** LUT refresh churn and a Preview navigation deadlock were fixed September 14. PR #266 then corrected repeated startup backups and slow shutdown. Its report describes matched storage-open reductions from roughly 87–93 seconds to 3.48–3.59 seconds and a shutdown harness reduction from 100.395 seconds to about 0.17 seconds. These were bounded measurements, not universal startup promises. The package smoke test began failing on graceful-exit timeout instead of treating forced cleanup as success: process lifecycle became a validation outcome. [P263](https://github.com/jeremyrunningphotography/lightflow-studio/pull/263), [P266](https://github.com/jeremyrunningphotography/lightflow-studio/pull/266).

### September 17 — isolated profiles and an exact release source

**Record.** PR #277 introduced explicit task-owned `--data-root` profiles for agent and packaged-test execution. Experimental binaries could now be exercised without using normal storage. The v0.40.0 version preparation was only one step: a shared-menu CI blocker was corrected in #278 before the accepted release source. Release planning retains abandoned candidate `21051d016545e823e072ef02203503ec8db294ed` separately from accepted source `129b52e190d1d74a539c5410d123168a36d8adb6`. The corrected unpublished tag, cancelled pre-publication run and subsequent published release must not be collapsed into one successful candidate. [P275](https://github.com/jeremyrunningphotography/lightflow-studio/pull/275), [P277](https://github.com/jeremyrunningphotography/lightflow-studio/pull/277), [P278](https://github.com/jeremyrunningphotography/lightflow-studio/pull/278), [D3: release source boundary](https://github.com/jeremyrunningphotography/lightflow-studio/blob/d1531a2f3d2caf282e1215b53615978a6ace5cd1/docs/RELEASE_PLAN.md).

v0.40.0 was published at 6:20 p.m. September 17, advertising an early-stage Windows media workbench with the smoother Browser/Player, contextual details and Premiere source/Subclip handoff. Release notes invited hands-on feedback; publication did not imply the later stable 1.0 designation. [R040](https://github.com/jeremyrunningphotography/lightflow-studio/releases/tag/v0.40.0).

### September 18 — maintenance lines and durable markers

**Record.** PR #283 documented `main` as development trunk and `release/<major>.<minor>` as maintenance lines, with reviewed reconciliation of release fixes into main. It did not reset main or move the published v0.40.0 source. Catalog timeline markers and Player review actions merged separately. Markers joined ranges and Subclips as authored preparation state; Premiere projection came later. [P283](https://github.com/jeremyrunningphotography/lightflow-studio/pull/283), [P280](https://github.com/jeremyrunningphotography/lightflow-studio/pull/280).

### September 21–22 — review aids, Settings and backup-on-exit

**Record.** Premiere point-marker projection, non-destructive video rotation and UI polish merged September 21. Visual Index timestamp navigation, a current-preferences Settings redesign, coherent Jobs cleanup/queue controls and explicit Catalog backup-on-exit followed September 22. The backup change used operation-level mutation draining; it did not turn Preview data into precious Catalog state. Rotation remained authored adjustment consumed by presentation and Export rather than source mutation. [P300](https://github.com/jeremyrunningphotography/lightflow-studio/pull/300), [P303](https://github.com/jeremyrunningphotography/lightflow-studio/pull/303), [P302](https://github.com/jeremyrunningphotography/lightflow-studio/pull/302), [P301](https://github.com/jeremyrunningphotography/lightflow-studio/pull/301), [P304](https://github.com/jeremyrunningphotography/lightflow-studio/pull/304), [P305](https://github.com/jeremyrunningphotography/lightflow-studio/pull/305), [P306](https://github.com/jeremyrunningphotography/lightflow-studio/pull/306).

### September 23 — loading feedback is made truthful

**Record.** PR #307 addressed Browser discovery activity and Preview startup evidence, following the earlier revisit optimization. This chronology treats the performance reports as successive bounded investigations, not proof that every loading issue disappeared. In October, owner-reported folder stalls would again require a separate unresolved issue. [P307](https://github.com/jeremyrunningphotography/lightflow-studio/pull/307), [I436](https://github.com/jeremyrunningphotography/lightflow-studio/issues/436).

### September 24 — camera-profile discovery is abandoned

**Attributed decision and report.** Issue #299 records the final product disposition: abandon ExifTool/camera-profile discovery and salvage low-cost FFprobe improvements. Research had found technical possibilities, but owner real-library testing did not establish sufficient cross-camera value. The recorded provider study added no normalized Profile/Gamut facts for 168 decoded clips in the tested camera families. That is bounded provider coverage, not proof that original cameras never store useful metadata. Dependency, licensing, packaging and runtime burden were not justified by the observed benefit; the experimental implementation was rejected, not merged as accepted work. [I299](https://github.com/jeremyrunningphotography/lightflow-studio/issues/299).

The decision deliberately avoided accumulating vendor parsers around a weak product result. #311 received dependency-free technical normalization, and #312 received the separately reproduced pre-existing rotation crash. Automatic Camera/Profile rules #149 remained a product question; closing #299 did not fulfill its original Definition of Done or unlock those rules. This preserves an abandoned approach and useful salvage without turning rejection into a character judgment. [I311](https://github.com/jeremyrunningphotography/lightflow-studio/issues/311), [I149](https://github.com/jeremyrunningphotography/lightflow-studio/issues/149).

### September 24–25 — Smart Collections and technical metadata

**Record.** Source-backed Smart Collections merged September 24 using shared Browser queries, separating saved defining membership from transient view refinement. A cross-thread decoder crash during Preview rotation was fixed that day. September 25 brought component-depth/chroma normalization, selection-aware video/Subclip Export, a README refresh and long-path backup/restore protection. Technical FFprobe improvements shipped without resurrecting abandoned camera-profile discovery. [P310](https://github.com/jeremyrunningphotography/lightflow-studio/pull/310), [P313](https://github.com/jeremyrunningphotography/lightflow-studio/pull/313), [P314](https://github.com/jeremyrunningphotography/lightflow-studio/pull/314), [P316](https://github.com/jeremyrunningphotography/lightflow-studio/pull/316), [P317](https://github.com/jeremyrunningphotography/lightflow-studio/pull/317), [P319](https://github.com/jeremyrunningphotography/lightflow-studio/pull/319).

### September 25 — Resolve and Favorites remain planned

**Record of planning.** The DaVinci Resolve Epic #322 and Browser Favorites issue #323 were created September 25 local time. Resolve sought a preparation handoff analogous in product outcome to Premiere, beginning with supported capability/architecture research rather than assuming UXP or identical native objects. Favorites proposed quicker location access. Neither is established as implemented by the inspected merged history. Their existence extends the roadmap, not the shipped capability list. [I322](https://github.com/jeremyrunningphotography/lightflow-studio/issues/322), [I323](https://github.com/jeremyrunningphotography/lightflow-studio/issues/323).

### September 27–28 — stable 1.0 and an immediate Preview hotfix

**Record and report.** Bounded automatic Preview retries and exclusion of owned cache sources merged September 27. Test fixture synchronization followed September 28. The 1.0 preparation report records upgrade, Catalog/Preview migration and isolated package qualification, with publication still separately gated. v1.0.0 was published September 28 at 8:16 a.m. Its notes presented a stable Windows workbench combining browsing, organization, review, Color, Export and Premiere handoff. [P324](https://github.com/jeremyrunningphotography/lightflow-studio/pull/324), [P327](https://github.com/jeremyrunningphotography/lightflow-studio/pull/327), [P325](https://github.com/jeremyrunningphotography/lightflow-studio/pull/325), [R100](https://github.com/jeremyrunningphotography/lightflow-studio/releases/tag/v1.0.0).

The same day, explicit regeneration of displayed Previews was fixed where WPF retained a file handle; an unnecessary confirmation was removed. v1.0.1 was published at 11:00 a.m. This was a maintenance correction, not a schema change or a new application architecture. Test-isolation reconciliation later that evening separated synthetic surface clicks from desktop movement. [P330](https://github.com/jeremyrunningphotography/lightflow-studio/pull/330), [P331](https://github.com/jeremyrunningphotography/lightflow-studio/pull/331), [R101](https://github.com/jeremyrunningphotography/lightflow-studio/releases/tag/v1.0.1), [P338](https://github.com/jeremyrunningphotography/lightflow-studio/pull/338), [P339](https://github.com/jeremyrunningphotography/lightflow-studio/pull/339).

### September 28–30 — Collections and conditional clean startup

**Record.** PR #335 fixed Collection creation refresh and targeted member loading. PR #341 introduced bounded clean-current-schema startup backed by matching durable completion evidence, preserving deep validation for uncertain shutdown, migration, restore and anomalies. It removed unnecessary Preview census work rather than certifying every untouched database page. v1.0.2 published September 30 at 8:15 a.m. combined these maintenance improvements. It was the latest application release returned by the release API at this edition's checkpoint; that live designation is an observation, not a promise about later releases. [P335](https://github.com/jeremyrunningphotography/lightflow-studio/pull/335), [P341](https://github.com/jeremyrunningphotography/lightflow-studio/pull/341), [P336](https://github.com/jeremyrunningphotography/lightflow-studio/pull/336), [R102](https://github.com/jeremyrunningphotography/lightflow-studio/releases/tag/v1.0.2).

## October: semantic input, disciplined qualification and Mac boundaries

### October 2–4 — keyboard ownership becomes semantic action architecture

**Record.** Collection Delete intent and Player Arrow stepping fixes merged October 2 local time. On October 3, semantic Player actions restored review keyboard ownership and expanded ranges, review, Subclips and markers; Browser navigation/classification and presentation/Export handoffs followed. Configurable shortcuts merged October 4. The shared action layer separated product meaning from local input ownership, an important foundation for alternate controllers and future platform adapters. [P347](https://github.com/jeremyrunningphotography/lightflow-studio/pull/347), [P348](https://github.com/jeremyrunningphotography/lightflow-studio/pull/348), [P355](https://github.com/jeremyrunningphotography/lightflow-studio/pull/355), [P356](https://github.com/jeremyrunningphotography/lightflow-studio/pull/356), [P358](https://github.com/jeremyrunningphotography/lightflow-studio/pull/358), [P357](https://github.com/jeremyrunningphotography/lightflow-studio/pull/357), [P359](https://github.com/jeremyrunningphotography/lightflow-studio/pull/359).

TourBox Console preset preparation remained Draft in PR #360. The mapping specification was not an authentic Console preset, and physical rotary/modifier/disconnect/Color-hold acceptance remained outstanding. Shared actions were delivered; hardware acceptance and deeper vendor integration were separate gates. [P360](https://github.com/jeremyrunningphotography/lightflow-studio/pull/360), [I354](https://github.com/jeremyrunningphotography/lightflow-studio/issues/354).

### October 5 — automated desktop boundaries and SQLite remediation

**Record.** PR #364 isolated automated WPF and package validation from the input desktop. Combined with independent clones and task-owned profiles, the boundary formalized how agents could validate native software without taking over the owner's visible desktop. This is evidence of an automated-validation policy; task-specific restrictions on Computer Use are not proof that no agent ever used it. PR #365 separately remediated bundled SQLite. Dependency correction, workflow configuration and reports of passing tests are different evidence from owner visual acceptance. [P364](https://github.com/jeremyrunningphotography/lightflow-studio/pull/364), [P365](https://github.com/jeremyrunningphotography/lightflow-studio/pull/365), [D4: noninteractive validation](https://github.com/jeremyrunningphotography/lightflow-studio/blob/d1531a2f3d2caf282e1215b53615978a6ace5cd1/docs/noninteractive-validation.md).

### October 5 — Mac direction and bounded proof work

**Attributed decision.** The surviving durable Mac planning record selected Apple Silicon/arm64, a shared Avalonia presentation with neutral C# domain/application logic and narrow native adapters, and continued WPF shipping during incremental migration. Signed/notarized direct download was the initial distribution direction; a packaged Mac product was not delivered by this decision. M0 planning and M1 Player, M2 Catalog and M3 UI/image proofs were distinct workstreams under Epic #366. The preserved initial research is earlier context, not runtime qualification. The absolute first private discussion of Mac support remains unknown. [P371](https://github.com/jeremyrunningphotography/lightflow-studio/pull/371), [I367](https://github.com/jeremyrunningphotography/lightflow-studio/issues/367), [I366](https://github.com/jeremyrunningphotography/lightflow-studio/issues/366).

### October 5–6 — Mac proof revisions retain negative evidence

**Record and report.** Initial Player evidence, central-NAS Catalog comparison, a central Catalog fencing gate, local P2 round-trip proof, G1b Player revisions and an Avalonia IOSurface composition proof merged across October 5–6. The selected Catalog direction became supported local active SQLite plus verified closed transfer; active NAS Catalogs were not qualified. The Player and IOSurface reports still had clock, acknowledgement and lifecycle gaps at their early checkpoints. Keeping those reports matters: subsequent bounded PASS did not mean each earlier approach had already met its gate. [P372](https://github.com/jeremyrunningphotography/lightflow-studio/pull/372), [P373](https://github.com/jeremyrunningphotography/lightflow-studio/pull/373), [P374](https://github.com/jeremyrunningphotography/lightflow-studio/pull/374), [P375](https://github.com/jeremyrunningphotography/lightflow-studio/pull/375), [P376](https://github.com/jeremyrunningphotography/lightflow-studio/pull/376), [P377](https://github.com/jeremyrunningphotography/lightflow-studio/pull/377).

### October 6–7 — bounded Mac Player and UI gates reach acceptance

**Record and accepted reports.** Player-completion proof in #378 was followed by protected native causal audio-clock qualification in #379. G1 acceptance concerned a bounded architecture proof, not a production Player or physical display/audio parity. G3 completion in #380 exercised UIAccepted frame identity, retained Details and image/UI/lifecycle findings, within documented corpus and packaging limits. The accepted evidence index preserves historical REVISE/FAILED records, simulations versus native tests, and estimates that were not approved budgets. [P378](https://github.com/jeremyrunningphotography/lightflow-studio/pull/378), [P379](https://github.com/jeremyrunningphotography/lightflow-studio/pull/379), [P380](https://github.com/jeremyrunningphotography/lightflow-studio/pull/380), [D5: convergence evidence](https://github.com/jeremyrunningphotography/lightflow-studio/blob/d1531a2f3d2caf282e1215b53615978a6ace5cd1/docs/architecture/convergence-evidence.md).

### October 8 — shared-product architecture and assignment naming

**Record and attributed decision.** PR #381 published the owner-selected shared-product architecture and incremental migration boundaries. It ruled out treating permanent separate platform behavior as the target, while preserving Windows continuity and explicit retirement gates. PR #382 established `LF-[PLATFORM]-[ACTIVITY]-[NUMBER]`, global allocation, session titles and independent task clones. Earlier XR/XC/XM and X-series names remain historical; the naming policy did not create new identities retroactively. [P381](https://github.com/jeremyrunningphotography/lightflow-studio/pull/381), [P382](https://github.com/jeremyrunningphotography/lightflow-studio/pull/382), [D6: assignment registry](https://github.com/jeremyrunningphotography/lightflow-studio/blob/d1531a2f3d2caf282e1215b53615978a6ace5cd1/docs/AGENT_ASSIGNMENTS.md).

The record now explicitly supports parallel named assignments, independent outputs, architecture gates and owner acceptance. It does not identify the model behind every earlier branch. This edition therefore follows the evolution of documented process without assigning undocumented model identities or private kickoff wording.

### October 8 — R1 extraction and Windows presentation qualification

**Record and accepted reports.** R1 shared Browser classification workflow merged in PR #385, with owner-accepted packaged behavior recorded in the closeout. Windows Avalonia GPU presentation proof #386 merged later that evening locally as CONDITIONAL technical PASS. One delivered behavior extraction and one bounded presentation proof are different outcomes; neither completed the migration or authorized Windows UI retirement. [P385](https://github.com/jeremyrunningphotography/lightflow-studio/pull/385), [P387](https://github.com/jeremyrunningphotography/lightflow-studio/pull/387), [P386](https://github.com/jeremyrunningphotography/lightflow-studio/pull/386).

### October 9 — R2 storage contracts and native assessment

**Record.** R2-A neutral storage roles/policy and R2-C native macOS location assessment merged as #401 and #404. The Mac assessor/qualification host did not provide the production Mac application or full Catalog lifecycle. Local/SMB and disposable-fixture observations were bounded; power loss, physical removal and integrated product lifecycle remained unqualified. Roadmap preparation #399/#400 tracked later R2–R7 work without authorizing all of it to start. [P399](https://github.com/jeremyrunningphotography/lightflow-studio/pull/399), [P400](https://github.com/jeremyrunningphotography/lightflow-studio/pull/400), [P401](https://github.com/jeremyrunningphotography/lightflow-studio/pull/401), [P404](https://github.com/jeremyrunningphotography/lightflow-studio/pull/404).

### October 9 — admission failures prompt independent review

**Record and report.** Agent 008's #408 review rejected skipping post-open SQLite companion checks or granting error-5 exceptions. It recommended coordinating checks with closed SQLite boundaries and a native main-file guard. Owner acceptance of that design preceded Agent 005's corrected Windows admission implementation #403, merged October 9 at 5:53 p.m. It retained full unsafe-filesystem rejection and per-operation pooled SQLite policy. Native fixtures and CI reports support the corrected boundary; the original CI failure's exact root cause was not established. This was a changed implementation strategy under independent review, not evidence that unsafe checks could simply be waived. [P408](https://github.com/jeremyrunningphotography/lightflow-studio/pull/408), [P403](https://github.com/jeremyrunningphotography/lightflow-studio/pull/403), [D6](https://github.com/jeremyrunningphotography/lightflow-studio/blob/d1531a2f3d2caf282e1215b53615978a6ace5cd1/docs/AGENT_ASSIGNMENTS.md).

### October 9 — physical Catalog portability remains conditional

**Accepted report.** PR #407 preserved bounded physical Mac/Windows fixture qualification and return-to-Mac verification. Copy, locking and identity checks did not qualify active ExFAT production Catalog use or an integrated Mac application. Research acceptance closed that bounded assignment, while the physical product qualification issue remained open. This distinction prevents a successful synthetic closed-fixture round trip from becoming a claim of general same-drive authoring support. [P407](https://github.com/jeremyrunningphotography/lightflow-studio/pull/407), [I406](https://github.com/jeremyrunningphotography/lightflow-studio/issues/406).

### October 10 — portable identity, closed transfer and Settings architecture

**Record.** Conservative portable-path identity validation #414 and accepted closed-Catalog transfer/Settings architecture #413 preceded verified transfer implementation #417. The design reused lifecycle, mutation, recovery and configuration owners, with manifests, verified staging and capability-dependent publication. Network transport was distinct from active network SQLite. Source retention and identities were preserved; closed transfer was not a multi-writer synchronization system. [P414](https://github.com/jeremyrunningphotography/lightflow-studio/pull/414), [P413](https://github.com/jeremyrunningphotography/lightflow-studio/pull/413), [P417](https://github.com/jeremyrunningphotography/lightflow-studio/pull/417).

Mac filesystem research #419, merged October 10 local time, recommended REVISE for transport / BLOCK for active ExFAT. AppleDouble companions were a bounded future adapter consideration, not a silent manifest exception. The R2 acceptance plan #420 separated component proof, closed transport and integrated physical-product acceptance. R2 remained incomplete. [P419](https://github.com/jeremyrunningphotography/lightflow-studio/pull/419), [P420](https://github.com/jeremyrunningphotography/lightflow-studio/pull/420).

### October 11 — owner review changes Catalog startup and Move presentation

**Record, report and retrospective acceptance.** Agent 012's earlier ownership probe found that relocated Catalogs could lose startup writer protection; work stopped for an explicit correction decision. The accepted continuation covered startup, Move, Open Existing and recovery ownership, and a gate before workspace authoring. Later owner hands-on feedback required meaningful Create diagnostics, red destination collision and a clean verified-success dialog. The original failing owner-selected path was not logged, so the diagnosis did not invent it. PR #422 merged October 11 at 6:35 p.m. PDT, despite a historical PR body still saying acceptance was withheld. The merged source and subsequent issue completion supersede that pending checkpoint. Registry closeout #423 remained unmerged. [P422](https://github.com/jeremyrunningphotography/lightflow-studio/pull/422), [I412](https://github.com/jeremyrunningphotography/lightflow-studio/issues/412), [P423](https://github.com/jeremyrunningphotography/lightflow-studio/pull/423), [D6](https://github.com/jeremyrunningphotography/lightflow-studio/blob/d1531a2f3d2caf282e1215b53615978a6ace5cd1/docs/AGENT_ASSIGNMENTS.md).

### October 12 — a Mac lifecycle blocker creates a bounded shared extraction

**Attributed decision and pending implementation.** Agent 015 found the production lifecycle still coupled to WPF/native Windows ownership. Issue #432 became a prerequisite for native Mac host #425; the Mac implementation remained paused. The owner approved one narrow host-consumer effects port and conservative Catalog-only Mac completion: without a qualified Preview peer, no paired clean certificate could be fabricated, and every reopen would take existing deep validation before authoring. This limited the extraction without creating a second Mac lifecycle or broadly pulling UI into shared code. [I432](https://github.com/jeremyrunningphotography/lightflow-studio/issues/432), [I425](https://github.com/jeremyrunningphotography/lightflow-studio/issues/425).

Draft PR #435 at `d1fa61cf69593f47c6450d3a059f32a602fe1119` reported implemented extraction and passing exact-head CI. Its handoff retained two local full-suite failures reproduced on accepted production source and recommended REVISE acceptance qualification. At the checkpoint it was Draft/unmerged; no owner packaged acceptance, completed R2 or production Mac host is claimed. The explicit stop and owner decision are part of the development history, not an interruption to be erased. [P435](https://github.com/jeremyrunningphotography/lightflow-studio/pull/435), [C432: handoff](https://github.com/jeremyrunningphotography/lightflow-studio/issues/432#issuecomment-6128769996).

### October 12 — Jobs ordering is fixed while Browser uncertainty remains

**Record and report.** Agent 018's #433 corrected stale checkpoint ordering so an older Running write could not overwrite a later Completed state. The reported deterministic old-order baseline failed; the corrected focused tests passed, and the bounded change merged. Historical CI interleaving remained unobserved. The separate owner-reported Browser stall became #436: later candidate/main loads succeeded, and a visit to Settings correlated with one successful load, but neither established cause or a fix. This is a useful limit on agent inference: a non-reproduction did not invalidate repeated owner observations or prove the Jobs change responsible. [P433](https://github.com/jeremyrunningphotography/lightflow-studio/pull/433), [I431](https://github.com/jeremyrunningphotography/lightflow-studio/issues/431), [I436](https://github.com/jeremyrunningphotography/lightflow-studio/issues/436), [P438](https://github.com/jeremyrunningphotography/lightflow-studio/pull/438).

### October 12 — origins research is accepted; the Chronicle begins

**Record.** PR #434 merged the accepted origins evidence package, followed by #437's assignment completion. It corrected local-time origin dates and distinguished conversation-derived reports from inspected source. This Chronicle is the next separate workstream #429 under #427. The downstream narrative #430 remains Backlog and depends on Chronicle acceptance; this draft does not fulfill it. [P434](https://github.com/jeremyrunningphotography/lightflow-studio/pull/434), [P437](https://github.com/jeremyrunningphotography/lightflow-studio/pull/437), [I427](https://github.com/jeremyrunningphotography/lightflow-studio/issues/427), [I429](https://github.com/jeremyrunningphotography/lightflow-studio/issues/429), [I430](https://github.com/jeremyrunningphotography/lightflow-studio/issues/430).

## Publication ledger

These are surviving published application releases, in publication order. Full peeled tag targets and UTC timestamps are retained in [SOURCES.md](SOURCES.md#release-records). Publication is independent of version preparation, internal packages, candidate validation and maintenance PRs. All six records have `prerelease=false`; v0.40.0's prose nevertheless describes early-stage hands-on testing. A GitHub boolean alone does not establish the project's editorial use of “stable.”

| Release | Published PDT | Accepted source (abbreviated) | Historical role |
| --- | --- | --- | --- |
| [v0.15.0](https://github.com/jeremyrunningphotography/lightflow-studio/releases/tag/v0.15.0) | August 10, 3:54 p.m. | `6bab60c7cf10` | Standalone media-utility checkpoint |
| [v0.39.0](https://github.com/jeremyrunningphotography/lightflow-studio/releases/tag/v0.39.0) | September 7, 12:31 a.m. | `579ad7a0a8d2` | Catalog/Browser/review expansion |
| [v0.40.0](https://github.com/jeremyrunningphotography/lightflow-studio/releases/tag/v0.40.0) | September 17, 6:20 p.m. | `129b52e190d1` | Browser/Player/Inspector and Premiere handoff; `release/0.40` |
| [v1.0.0](https://github.com/jeremyrunningphotography/lightflow-studio/releases/tag/v1.0.0) | September 28, 8:16 a.m. | `36fb96f1b8cc` | Explicit stable Windows workbench |
| [v1.0.1](https://github.com/jeremyrunningphotography/lightflow-studio/releases/tag/v1.0.1) | September 28, 11:00 a.m. | `03a02599c999` | Displayed-Preview regeneration hotfix |
| [v1.0.2](https://github.com/jeremyrunningphotography/lightflow-studio/releases/tag/v1.0.2) | September 30, 8:15 a.m. | `2242c22ec090` | Collection refresh/loading and conditional startup |

The September 9 FFmpeg dependency mirror is excluded from this application ledger. No July public release, missing intermediate release, undisclosed release candidate or October application publication is inferred.

## What the documented AI workflow changed

**Interpretation grounded in the dated entries.** The early record combines assistant-generated artifact claims with source and agent-prefixed PRs. By July 24, issues and capability Epics supplied durable planning. August brought issue-named implementation slices and formal roadmap hygiene. September made ownership boundaries, focused research, packaged owner review, task-owned profiles and release-source discipline increasingly explicit. October added input-desktop isolation, parallel platform proofs, architecture gates, global assignment naming, independent review and bounded extraction work.

Human direction is most directly visible where records attribute decisions: WPF in recovered summaries; Premiere architecture; abandonment of camera discovery after real-library review; shared Mac architecture; revised Catalog safety, startup and Move presentation; and the October 12 host-consumer boundary. Agent autonomy is constrained by durable specifications and stop conditions, with acceptance separate from a report of completion. The Chronicle does not equate tests, CI, package smoke, hands-on acceptance, merge and publication.

Engineering and process burden also shaped scope. The unused backlog script was removed early; camera discovery was rejected after its costs and coverage were evaluated; central active NAS Catalog work did not become the selected local/closed-transfer architecture; and the Mac host's coupling prompted a narrow extraction rather than a parallel lifecycle. These are supported changes of direction. A broader claim that “AI process overhead” caused a particular decision would require explicit contemporary owner evidence; no such general motive is assigned here. [P49](https://github.com/jeremyrunningphotography/lightflow-studio/pull/49), [I299](https://github.com/jeremyrunningphotography/lightflow-studio/issues/299), [P374](https://github.com/jeremyrunningphotography/lightflow-studio/pull/374), [P375](https://github.com/jeremyrunningphotography/lightflow-studio/pull/375), [I432](https://github.com/jeremyrunningphotography/lightflow-studio/issues/432).

## Unresolved historical questions and owner review

- Original July conversation IDs, exact wording, ZIP custody/execution and Kyno root cause remain unknown. The accepted [origins questions](research/OPEN_QUESTIONS.md) govern further retrieval; no private transcripts are reproduced.
- The repository rename date and absolute first Mac-support discussion are not established. Application rename and durable Mac planning have separate verified anchors.
- The interval July 26–August 8 has no substantial merged-main milestone in this survey. Private work or internal builds may have occurred; silence in the selected record is not proof of inactivity.
- Missing release tags, expired historical CI artifacts and early hands-on acceptance records limit reconstruction. The ledger records surviving publication metadata, not every build ever distributed.
- Later-edited issue/PR bodies can preserve conflicting checkpoints. #422's merge and completion supersede its pending body; #435 remains pending at the captured checkpoint. Claims about original failures stay bounded where their exact causes were not reproduced.
- Owner review should assess missing product milestones, balance between Windows maturation and the dense October migration record, technical detail, AI-workflow emphasis, and whether any private decision needs a short public source rather than retrospective attribution.
- No specific model identity is assigned to early agent branches. Full Mac application, signing/release, integrated physical portability, active ExFAT support, Resolve, Favorites and TourBox physical acceptance are not claimed delivered.

## Edition metadata

Prepared and last updated: **October 12, 2026**. Author: **AI / LF-ANY-DOC-020**. Specification: [#429](https://github.com/jeremyrunningphotography/lightflow-studio/issues/429); parent [#427](https://github.com/jeremyrunningphotography/lightflow-studio/issues/427). Status: **Draft for owner factual/editorial acceptance; no merge authorized.** Research checkpoint: **October 12, 10:16 a.m. PDT (17:16 UTC)**, main `d1531a2f3d2caf282e1215b53615978a6ace5cd1`, plus identified pending PR evidence. Maintenance policy and the separate narrative belong to #430 after Chronicle acceptance. Corrections should retain source provenance and distinguish newly recovered evidence from original contemporary records.


---

## Continuation: October 13–November 4, 2026

**AI-authored by LF-ANY-DOC-035 for [#477](https://github.com/jeremyrunningphotography/lightflow-studio/issues/477); Draft for Jeremy's factual and editorial review.** Everything above remains the original edition, including its October 12 checkpoint and historical Draft wording. The continuation's evidence checkpoint is **November 4, 2026, 2:54 p.m. PST (22:54 UTC)**, anchored to main `4fb5b3f9c2cdbce08befeac8f1896f08e252b242`. It does not cover the rest of November 4. Dates use America/Los_Angeles: October dates are PDT (UTC−07:00), November 1 onward PST (UTC−08:00). The original edition's timezone statement applies to that edition.

The period marked a major engineering and product milestone: Lightflow progressed from a Windows-first application with Mac architecture proofs to a functioning native Mac Browser built on shared application foundations. A production Catalog host became a runnable Avalonia shell; filesystem navigation and shared media discovery made it useful for browsing; the UI foundation and Finder-inspired Locations made it recognizably Lightflow on macOS. These were accepted, integrated product slices, while the complete Mac application remained unfinished. [H035-P443, H035-P452, H035-P461, H035-P464, H035-P467](SOURCES.md#continuation-evidence-october-13november-4-2026)

New source identifiers begin **H035-** in the [continuation index](SOURCES.md#continuation-evidence-october-13november-4-2026). Merge dates establish integration; owner decisions and runtime outcomes are attributed to their supporting records. Detailed validation evidence remains in the indexed issues, PRs and qualification reports.

### October 13 — the shared Catalog lifecycle gains a native Mac consumer

**Record and accepted report.** The shared extraction left pending in the original morning-of-October-12 account was subsequently accepted and merged later that morning. This is a retrospective bridge, not a revision of that edition. On October 13, PR #443 integrated a production-schema Apple Silicon Catalog-only CLI over the single shared CatalogLifecycle. Issue #425 records Jeremy's acceptance of create, inspect, Collection-add and reopen at `3635fff`. Native effects supplied storage assessment, identity, writer exclusion and recovery. The architecture could now support a real Mac process through the same Catalog authority used by Windows. [H035-BRIDGE, H035-P443, H035-I425](SOURCES.md#continuation-evidence-october-13november-4-2026)

The missing Preview peer imposed an important integration boundary: the native host could not declare a paired clean profile, so every reopen retained deep validation. Unqualified Catalog publication and Move remained refused. This delivered a working local Catalog foundation without declaring general cross-platform portability complete. [H035-Q425](SOURCES.md#continuation-evidence-october-13november-4-2026)

### October 20 — a runnable Mac application shell and first Catalog Browser

**Record and accepted reports.** PR #452 turned the native lifecycle into a runnable Avalonia application shell with Lightflow branding, readiness/recovery gates and safe shutdown/reopen. PR #455 added a read-only Browser of existing Catalog assets, nested folder navigation and stable single-AssetId selection. Jeremy accepted the Mac functional and visual behavior. These changes gave the shared architecture a user-facing application: Catalog content could be opened, navigated and selected on macOS while Windows WPF continued shipping. [H035-P452, H035-I451, H035-P455, H035-C454, H035-Q454](SOURCES.md#continuation-evidence-october-13november-4-2026)

**Consequential architecture limit.** Separate portability research had not resolved how verified file identity would remain safe through write-capable SQLite activation, its companion files and recovery. Its accepted disposition was **Research Complete / Production Portability Blocked**; PR #450 recorded that result without delivering a production portability correction. Separately authorized UI work could nevertheless use the accepted local APFS lifecycle. The shell and Browser therefore advanced without depending on unqualified publication or Move. [H035-P450, H035-R023](SOURCES.md#continuation-evidence-october-13november-4-2026)

### October 21 — Finder-style navigation opens the filesystem

**Record and attributed product direction.** PR #458 delivered #456's next-step requirements: Finder-style access to real filesystem locations, natural labels instead of “Media Root,” quiet leaf rows and Refresh that retained view context. Home, standard folders and mounted volumes could be navigated without first adding Catalog roots. Previously uncataloged folders were accessible, although their files were not yet ingested. Native location discovery fed a shared navigation model, keeping familiar Mac access within the common Browser architecture. [H035-P458, H035-I456, H035-Q456](SOURCES.md#continuation-evidence-october-13november-4-2026)

### October 22–26 — shared discovery turns navigation into media browsing

**Decision, record and accepted reports.** Shared repositories alone did not expose the shipping Windows reconciliation workflow. That integration gap required an explicit architecture decision: Jeremy authorized extraction within #460 on October 22. PR #461 merged October 26, placing the existing observation, reconciliation and recursive discovery behavior behind shared contracts consumed by both platforms. The Mac Browser could now discover and automatically catalog supported media in previously uncataloged folders, preserving identities and authored relationships through the common workflow. [H035-G460, H035-C460A, H035-P461](SOURCES.md#continuation-evidence-october-13november-4-2026)

This changed the product from a reader of existing Catalog content into a functioning folder-based media Browser. Native effects handled Mac filesystem facts, including opaque application bundles, while shared owners retained reconciliation, cancellation and safe treatment of unavailable sources. Jeremy accepted the bounded discovery milestone; broader visual redesign proceeded separately in #462. Preview generation, thumbnails and Player remained later work. [H035-I460, H035-C460B, H035-Q460](SOURCES.md#continuation-evidence-october-13november-4-2026)

### November 1 — a coherent Lightflow Browser surface on macOS

**Record and accepted reports.** PR #464 integrated #462's Mac Browser UI foundation: shared dark resources and branding, a flexible center with resizable side panes, a single right-panel toggle and consistent keyboard focus/navigation. Jeremy accepted the four-phase milestone at head `3fa23ee`. Familiar visual hierarchy and interaction made the working Browser recognizably part of the same product as the Windows application. [H035-P464, H035-I462, H035-Q462](SOURCES.md#continuation-evidence-october-13november-4-2026)

Visual parity concerned the implemented foundation. The provisional filename list and read-only Selection surface did not deliver full Details, Inspector, Preview/thumbnails or Player. Finder-inspired Locations hierarchy and stable folder expansion followed as the next product slice in #465. [H035-Q462P4](SOURCES.md#continuation-evidence-october-13november-4-2026)

### November 1–3 — Locations connects the Browser to the Mac environment

**Decisions, record and accepted reports.** PR #467 merged November 3 after owner acceptance of #465's Locations work. Permanent Favorites, Devices & Volumes and Network headings organized expandable built-in user locations, local devices and mounted network shares. Complete, stable folder rows replaced the observed labels-before-icons expansion. Native volume facts supplied truthful names and classification; verified server identity allowed grouping shares, with a flat-share fallback when that relationship was uncertain. [H035-P467, H035-I465](SOURCES.md#continuation-evidence-october-13november-4-2026)

Automatic mount, unmount and rename updates made Locations follow the live Mac environment. Those events reconciled the location list without starting media scans or silently redirecting an unavailable current path. The work preserved the already accepted discovery workflow. Browsing a mounted share remained distinct from permission to host an active Catalog there. [H035-I465, H035-C465DISC](SOURCES.md#continuation-evidence-october-13november-4-2026)

Safe local access also became more useful: resident iCloud-managed media could be browsed without automatically downloading cloud-only files, expected unavailability received distinct feedback, and trustworthy native evidence separated unrelated offline mappings from healthy mounts. Catalog identities and authored state remained protected. The final Subfolders control and recursive folder indications reused Windows semantics. Together, these changes connected the shared Browser to everyday Mac locations while leaving cloud-only previews, network connection/discovery UI and user-managed Favorites for later work. [H035-Q465, H035-I465](SOURCES.md#continuation-evidence-october-13november-4-2026)

### November 2–4 — routine handoffs become simpler

**Attributed decision and record.** During #465, Jeremy selected a self-contained, copyable Markdown report as the routine implementation handoff, with screenshots and ZIPs available for significant visual redesign or material uncertainty. The policy commit dated November 2 reached main through #467 on November 3. Owner hands-on acceptance and explicit merge authority remained. [H035-I465, H035-WORKFLOW](SOURCES.md#continuation-evidence-october-13november-4-2026)

**Emerging direction.** By the November 4 checkpoint, #475 proposed completion records in original PRs where practical and a conservative documentation-only CI path. LF-WIN-DEV-034's Draft PR #476 reported branch implementation but remained unmerged at inspected head `35bafe6`. This records a proposed development-practice change, not an operational main-branch capability at the checkpoint. [H035-I475, H035-P476](SOURCES.md#continuation-evidence-october-13november-4-2026)

### Position at the continuation checkpoint

**Record and interpretation.** A functioning native Mac Browser was now an accepted part of Lightflow's development source: the same Catalog and discovery foundations supported a distinct platform's shell, filesystem access and coherent product surface. This was a substantial advance beyond architecture proofs. Windows WPF continued shipping, while Preview, Player, full Inspector, broader Catalog portability and Mac distribution remained separate work. R2, R3 and the wider R4/migration requirements remained incomplete. [H035-P443, H035-P461, H035-P464, H035-P467, H035-STATE](SOURCES.md#continuation-evidence-october-13november-4-2026)

The release API still showed v1.0.2 as the latest application publication. Merged Mac milestones and runnable branch packages did not establish a signed/notarized Mac release, WPF retirement or TourBox physical acceptance. The original July evidence gaps also remain unchanged. [H035-STATE, H035-PUBLICATION](SOURCES.md#continuation-evidence-october-13november-4-2026)

**Editorial scope.** This continuation follows major product and architecture milestones and meaningful changes in development practice. The [maintenance guidance refinement](DEVELOPMENT_HISTORY.md#editorial-refinement-for-future-maintenance) records Jeremy's subsequent editorial direction without extending the historical checkpoint. Detailed validation evidence remains in the Source Index and original records; owner outcomes are attributed, and no private conversation or hardware experiment was independently reconstructed for this writing.

**Subsequent maintenance status.** Jeremy approved the revised narrative at `2991a2bb03d2efaf0c1ff0c4482865f1d4447dd1`, superseding its pending editorial status above. The [current maintenance policy](DEVELOPMENT_HISTORY.md#editorial-refinement-for-future-maintenance) requires qualifying progress to be documented by the delivering assignment within its existing PR, with no separate routine editorial gate. This later policy/status note does not extend the historical checkpoint; the overall PR remains Draft pending normal acceptance and explicit merge authorization.


## November 5 — shared Browser thumbnail foundation implemented for review

**Implementation record; acceptance and merge pending.** Under the owner-approved
architecture for [#481](https://github.com/jeremyrunningphotography/lightflow-studio/issues/481),
LF-MAC-DEV-036 moved Preview contracts, schema-4 persistence and generation/scheduling
workflows into shared assemblies while retaining Windows WIC/FFmpeg adapters. Mac
adapters add resident still/RAW/video thumbnails and a minimal Browser proof surface.
This advances the Browser's shared derived-media foundation; it does not deliver the
later Grid, Details, query or metadata-parity issues. The [qualification report](../qualification/browser-thumbnail-foundation-036-phase-b.md)
distinguishes Mac automated evidence from outstanding owner acceptance and independent
Windows qualification. The implementation is not yet an accepted, merged or released
milestone. [H036](SOURCES.md#h036--browser-thumbnail-foundation-implementation).


### November 5 — Retained Mac acceptance data separated from disposable validation

**Implementation report; not merged or released.** LF-MAC-DEV-036 establishes a
stable task-owned Lightflow Test Catalog reused by compatible Mac acceptance packages,
while automated tests and package smoke checks retain disposable roots. Supported
creation and conservative compatibility preflight preserve ordinary Catalog admission,
recovery and single-writer authority; retained data is excluded from evidence ZIPs.
The convention is documented in root agent instructions and the Mac handoff. Owner
functional acceptance of the preceding Mac implementation is reported; acceptance
of this workflow, independent Windows qualification and merge remain separate gates.
[H036-Acceptance](SOURCES.md#h036-acceptance--retained-mac-acceptance-workflow)

### November 5 — Local-first acceptance and a single implementation PR

**Local implementation checkpoint, not accepted or merged.** LF-MAC-DEV-038
reconciles the owner-directed workflow: local source, validation, runnable package
and portable evidence precede hands-on acceptance and independent Windows
qualification; routine implementation, qualification, registry and history then
share one PR. Exact-head CI, explicit merge authorization, post-merge CI and
issue-scoped retained Catalog protection remain required. The same assignment
implements native Mac Preview/Info/Hybrid Grid composition over the existing
shared selection and Preview foundation; later Browser slices remain separate.
[H038](SOURCES.md#h038--local-first-grid-implementation)

### November 6 — Native Mac Grid modes reach owner acceptance

**Owner-accepted, integration pending; not a release.** LF-MAC-DEV-038's accepted
`e941fabefde207878d88690000a624bab8853cae` supplies Preview, Info and Hybrid Grid
compositions, responsive virtualized rows and stable shared selection/Preview state.
Two local acceptance iterations finalized keyboard selection chrome and permanent
bottom-right mode controls. The owner accepted all eight final Mac checks, preserving
nine earlier accepted behaviors. Independent LF-WIN-TST-039 Windows qualification
and six owner Windows checks were accepted with a documented inconclusive Catalog
exception; the original full Release failure remains in qualification evidence.
The same implementation PR will carry workflow, tests, qualification, registry and
history, with exact-head CI and post-merge verification still required. Details,
query/filter/sort and complete indicator parity remain later Browser slices; R4 and
Mac compatibility are not completed. [H038-Accepted](SOURCES.md#h038-accepted--native-grid-owner-acceptance)

### November 7 — Mac Details and presentation persistence implemented locally

**Local implementation checkpoint; not accepted, merged or released.** LF-MAC-DEV-040
adds custom retained Details rows over the existing shared Browser snapshot,
selection and Preview services, with Grid/Details switching and profile presentation
preferences. Conservative last-location restoration uses exact Catalog/root mapping
and cached records, deferring reconciliation to explicit Refresh. Native hierarchy
and Project reconciliation place the separately scoped unified thumbnail sizing
issue #489 under #480; sizing remains outside #483. Owner Mac acceptance and subsequent
independent Windows qualification precede one implementation PR. [H040](SOURCES.md#h040--mac-details-local-implementation)

### November 8 — Details presentation reaches cross-platform owner acceptance

**Owner-accepted; final integration and CI pending, not a release.** The owner
accepted LF-MAC-DEV-040 I04 and the four bounded Windows checks after
LF-WIN-DEV-042's corrections. Independent LF-WIN-TST-041 qualification applies to
the original accepted Mac source; the corrected combined source preserves every
Mac production file. Details, three remembered Grid modes, configurable columns,
cached-first restoration and visible Preview activity now form the accepted #483
slice. LF-WIN-ADM-043 owns fresh qualification and single-PR closeout under explicit
normal-merge authorization. Unified sizing, search/filter/sort, further metadata
and NAS scan performance remain separate work; wider Mac compatibility remains
incomplete. [H043](SOURCES.md#h043--details-owner-acceptance-and-closeout)


### November 30 — Unified Browser thumbnail sizing reaches owner acceptance

**AI-authored continuation.** The shared sizing contract gives Windows and
macOS one remembered six-level preference across Grid and Details. Both
platforms scale Details rows and center Previews within automatic or manual
columns using the existing cache. macOS also corrected the selection outline
during arrow navigation. The owner accepted Mac I03 and all 26 Windows I01
checks. Integration and CI provenance belong to the #489 delivery record.
[H057](SOURCES.md#h057--unified-browser-thumbnail-sizing)

### December 1 — Browser query parity reaches cross-platform owner acceptance

**AI-authored continuation.** Browser search, filters and sorting gained a shared
query engine over indexed media facts. Windows kept its original tiles and
selection behavior through an adapter. macOS gained scope-wide query projection
while retaining its own selection rules. The owner accepted both platforms.
The delivery record preserves the measured performance limits and remaining
qualification gaps. [H059](SOURCES.md#h059--browser-query-parity)
