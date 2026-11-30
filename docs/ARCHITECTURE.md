# Architecture

## Current system map and authority index

This map describes accepted `main`. GitHub issues define current product requirements;
native issue relationships and the [Roadmap Project](https://github.com/users/jeremyrunningphotography/projects/4)
define work structure and disposition. Follow [AGENTS.md](../AGENTS.md) when changing them.
The focused contracts linked below and the implementation describe delivered behavior;
an older issue-specific paragraph is not a new product commitment.

| Boundary | Current owner and invariant | Detailed authority |
| --- | --- | --- |
| Catalog | SQLite lifecycle/session services own durable AssetId, logical roots, authored organization, Color, ranges, Subclips and markers. Previews never own authored intent. | [Persistence ADR](decisions/0001-lightflow-catalog-persistence.md), [storage](#storage-locations-and-catalog-persistence), [backup/recovery](catalog-backup-272.md) |
| Browser | One navigation/discovery/reconciliation pipeline feeds the shared Grid/Details model, query and selection. Known Catalog content may appear provisionally before filesystem revalidation. | [Revisit architecture/evidence](performance/browser-131.md), [Grid/Details](performance/browser-227.md), [Browser actions](BROWSER_ACTIONS.md) |
| Player | PlayerViewerHost consumes one playback-coordinator lease; decoded timestamps, source generations and range policy remain authoritative. Review controls do not create another decoder or durable edit intent. | [Playback](#interactive-video-playback), [filmstrip/review set](performance/player-111.md), [review controls](performance/player-199.md), [rotation](VIDEO_ROTATION.md) |
| Preview / metadata | Separate rebuildable SQLite/cache storage owns normalized/raw provider metadata and generated pixels. Bounded demand, source/work identity and conditional publication reject stale work. | [Preview persistence](#rebuildable-preview-persistence-and-cache), [technical video metadata](FFPROBE_TECHNICAL_METADATA.md), [retry boundaries](#preview-work-bounds-321), [explicit regeneration](#explicit-preview-regeneration-329) |
| Jobs | JobsAdmission owns application-wide starts/slots and queue pause. Capability adapters retain execution, cancellation, recovery and provenance; shared compact/full Jobs are projections. | [Unified Jobs](#unified-jobs-presentation), [command policy](#jobs-command-eligibility-and-cleanup-297), [Export scheduler](#independent-global-export-scheduler) |
| Export | Owned setup/preflight modal materializes immutable per-file intent; GlobalExportScheduler owns reservations, durable queue and recovery. Encoding owns FFmpeg execution and safe partial publication. | [Focused Export](#focused-export-action-and-background-ownership), [scheduler](#independent-global-export-scheduler), [output lifecycle](#encoding-output-lifecycle), [semantic handoffs](REVIEW_PRESENTATION_ACTIONS.md) |
| Color | AssetId-keyed Camera then Creative intent is renderer-independent. Live Player, rebuildable Previews and immutable Export snapshots consume it through their own adapters. | [Live Color](#live-player-color), [materialization](#browser-color-materialization-and-encoding) |
| Collections / Smart Collections | Catalog services own hierarchy and authored membership/query definitions. Smart defining membership and transient Browser view refinement remain separate stages of the same query pipeline. | [Smart Collections](SMART_COLLECTIONS.md), [organization contracts](#logical-media-roots-and-machine-mappings) |
| Inspector | Shared Right Panel consumes authoritative Browser/Player context and bounded shared metadata/Catalog reads. Descriptive editing is Catalog-owned; Inspector owns no probe, decoder or persistence engine. | [Shared Right Panel](#shared-right-panel-inspector-subclips-and-global-jobs-223--225--238), [descriptions](#creator-authored-descriptions-216) |
| Settings / persistence | Saved profile preferences, workspace presentation, Export defaults and keyboard overrides have distinct owners. Storage operations use explicit transactional boundaries. | [Settings authority](#settings-authority-291), [workspace restoration](performance/workspace-247.md), [keyboard persistence](KEYBOARD_SHORTCUTS.md), [storage relocation](#configurable-catalog-and-preview-storage) |
| Semantic actions / input | Platform-neutral Lightflow.Actions defines discoverable typed actions and target/session policy. Windows local input ownership precedes semantic resolution; application ports call existing services. | [Player actions](PLAYER_ACTIONS.md), [Browser actions](BROWSER_ACTIONS.md), [review/presentation/Export](REVIEW_PRESENTATION_ACTIONS.md), [shortcuts](KEYBOARD_SHORTCUTS.md) |
| NLE integration | Accepted Premiere companion/bridge owns handoff reconciliation and native Subclip/marker projection. Proxy attachment was Not Planned; Resolve handoff remains backlog research/product work. | [Premiere companion](premiere-companion.md), [markers](premiere-markers-259.md), [accepted Epic #255](https://github.com/jeremyrunningphotography/lightflow-studio/issues/255), [Resolve Epic #322](https://github.com/jeremyrunningphotography/lightflow-studio/issues/322) |
| Platform | WPF shell/input and Flyleaf/D3D11 playback are Windows adapters; durable semantics contain no platform runtime objects. macOS replacement boundaries remain explicit. | [Platform boundaries](#platform-boundaries), focused action contracts above |

### Startup and storage validation authority

The accepted [conditional clean-startup contract](performance/startup-340.md) governs
Catalog and Preview activation: matching durable evidence from both stores and the
completed session permits bounded current-schema readiness without global scans or
an unsolicited usage census. Missing/uncertain evidence, interruption, migration,
restore or readiness anomalies select the protected deep paths. This does not certify
untouched pages or weaken migration, backup, restore, identity or mutation safety.
[Packaged isolation/evidence](performance/startup-isolation-340.md) records validation
conditions; original evidence SHAs and task paths remain historical.

### Reading the retained detail

The sections below retain accepted implementation contracts and their evolution.
Use focused documents for capability detail rather than copying those contracts into
new summaries. Issue-specific scope statements such as “#91 adds no scheduling” describe
that slice, not everything delivered afterward. Earlier Browser presentation ordering
is superseded by #131; batch runtime descriptions apply to retained legacy compatibility,
while modern Export uses independent Jobs. Historical validation/research records retain
their original acceptance state, SHAs and paths; final disposition lives in merged PRs
and issues. The roadmap snapshot is [historical planning](ROADMAP.md).

## Shared Windows/Mac target and migration status

The owner selected one shared product architecture and authorized its documentation on 2026-10-08. This section records target direction, not delivered migration. The retained production sections below remain current Windows authority.

| Status | Meaning in this package |
| --- | --- |
| Current implemented production | WPF/WinForms Windows app, neutral Actions plus accepted R1 Domain/Application classification execution, Flyleaf/D3D video plus FFmpeg/WaveOut audio, SQLite Catalog and rebuildable Preview |
| Owner-accepted bounded research | G1 Player, G2 selected P2 portability, G3 Avalonia/UI/image PASS; exact scope and limits in immutable evidence |
| Accepted target architecture | One shared neutral C# application/workflow/actions and Avalonia UI, narrow Windows/Mac adapters, incremental Windows continuity |
| Proposed implementation | Assembly names/ports, R1–R7/WQ, enforcement/CI details and all engineering estimates; separate acceptance/authorization required |
| Deferred or unqualified | Product toolchain/OS/hardware matrix, numeric tolerances, Windows GPU seam, full accessibility/display/audio/lifecycle/packaging qualification |

Publication is a documentation review gate. It does not authorize R1, WQ, M4+ or release, and does not close Epic #366. Its GitHub combined checkbox remained open when inspected; the latest owner instruction selects the direction and documentation scope without silently reconciling issue/Project state.

Target authorities:

- [Shared product and incremental migration ADR](decisions/0002-shared-product-incremental-migration.md).
- [Ownership/dependency ADR](decisions/0003-ownership-dependency-direction.md) and [current-to-target map, dependency diagram and governance](architecture/shared-product-boundaries.md).
- [Player identity/acknowledgement/resource ADR](decisions/0004-player-frame-ownership.md): preserve operation-specific Decoded/RenderReady/UIAccepted, independent release and same-token capture. Windows presentation still needs early WQ.
- [Catalog portability/storage ADR](decisions/0005-catalog-portability-storage-roles.md): Catalog-owned metadata, logical IDs/per-machine root mapping, local active SQLite, P2 closed transfer, distinct NAS media/backup roles; no multi-writer inference.
- [Image/Preview/Color ADR](decisions/0006-image-preview-color-boundaries.md): common owned pixels/Skia, narrow format gaps, exact-once orientation and shared Camera→Creative intent; physical parity remains qualification.
- [Qualification/release ADR](decisions/0007-cross-platform-qualification.md), [proposed migration and acceptance gates](architecture/migration-and-qualification.md) and [immutable evidence/status index](architecture/convergence-evidence.md).

Future features normally have one shared domain/application behavior owner, workflow, action architecture and Avalonia view implementation. Platform adapters supply capabilities and native resources, not independent product behavior. Shared application contracts cannot expose WPF/WinForms/native presentation/graphics/audio objects. Selection stays shared with stable AssetId and visible anchors; realization and Preview demand remain bounded. The preferred shared Details architecture is a custom retained-cell control; its budget and completion are not approved by direction acceptance.

WPF remains shipping during incremental extraction. Compatibility adapters consume one shared behavior owner; each slice identifies legacy replacement/retirement and retains existing contracts. Windows retirement requires explicit functional, visual, performance, packaging and owner hands-on acceptance. No big-bang rewrite or permanent dual architecture is selected.

### First completed production extraction: R1

Jeremy accepted R1 architecture, automated validation and packaged hands-on behavior at `63fb05f594c140cdd94b2cd328a0f158df780620`; [PR #385](https://github.com/jeremyrunningphotography/lightflow-studio/pull/385) merged normally as `589beb399208cb574cb6f5e5f5b5ef29815f7f24`. net8.0 `Lightflow.Domain` owns classification values and `Lightflow.Application` owns the existing policy/store contracts and captured Browser mutation execution. The WPF adapter retains scope checks/publication; concrete Catalog storage, session serialization, mutation lifecycle and existing Actions authority are unchanged. See [Browser authority](BROWSER_ACTIONS.md) and [accepted R1 validation](validation/shared-classification-r1.md). This supersedes the R1 planning disposition above only for the bounded completed extraction; broader project/port proposals remain gated. Epic #366 remains Open / In Progress. Mac application support and R2/later migration are not authorized by this completion.

## Technical video metadata (#311)

The existing FFprobe path normalizes component depth and chroma through generated,
pinned pixel-format descriptors, with no extra per-asset process. Inspector labels
YCbCr coefficients as Matrix; serialized `colorSpace` remains compatible. Selected
generic tags and orientation side data stay in the existing raw payload. FFprobe
metadata version 2 refreshes independently of Preview pixels; WIC image metadata
remains version 1. See [authority, cache behavior and validation](FFPROBE_TECHNICAL_METADATA.md).

## Non-destructive video rotation (#287)

Catalog rotation is an AssetId-keyed clockwise quarter-turn adjustment after source orientation. The shared
`VideoRotation` contract feeds native Player presentation, source-oriented cached-frame presentation, and
immutable Export materialization. Migration 18 stores only authored degrees/revision/timestamps. Cached
frames retain source orientation and use `OrientedPreviewImage` for the adjustment, so rotation is immediate
without regenerating Previews. Native snapshots and baked Export pixels already include the adjustment.
See [the orientation contract and adapter research](VIDEO_ROTATION.md) for composition, geometry, concurrency,
cache ownership, Export reproducibility, and explicit Premiere limitations.

## Application identity and startup presentation (#241)

`App` owns the splash window and shutdown. After acquiring the primary-instance mutex, it shows
`StartupSplash` and yields through a WPF render/layout dispatcher pass before starting storage.
The splash only decodes its embedded artwork; it does not initialize Catalog, playback, Preview, or LUT services.
Verifier-only processes and secondary launches do not show it. Startup temporarily uses explicit shutdown,
then assigns the real MainWindow and switches to `OnMainWindowClose`. Success, startup failure, dispatcher
failure, and exit close the splash; error dialogs are shown after cleanup.

MainWindow owns `PresentationReady`, distinct from its existing broader `StartupCompletion` task.
It completes after the normal #247 Browser scope/query/selection/tree restoration and optional Player
open, paused seek, review controls, and a final layout/scroll pass. Missing/offline media retain #247's
existing fallback and user-input cancellation rules. The real main HWND is DWM-cloaked during this work,
allowing Loaded, WPF layout, and native Player presentation to initialize without exposing the default shell.
App then restores taskbar visibility, uncloaks/activates the main window, and closes the splash. No minimum
duration or timer defines readiness. Non-blocking Preview generation, LUT discovery, reconciliation, and
unrelated shell initialization retain their existing ownership and do not extend splash lifetime.

Runtime artwork lives in `LightflowStudio/Assets/Branding`; its README links the approved sources.
The v2 480×96 raster lockup renders at 240×48 DIPs in the existing 60-DIP header. The unchanged 1280×720
splash uses Jeremy's accepted (300,110,680,480) viewport at 440 DIPs wide, preserving glow and text.
The accepted v4 ICO is the project ApplicationIcon and packaged `LightflowStudio.ico`. WPF rejected its
encoding, so Window.Icon uses the supplied unchanged v4 256×256 PNG for window/taskbar identity.
This is decoder compatibility, not alternate branding. Inno Setup consumes the packaged ICO; uninstall
identity and shortcuts consume the executable. No runtime icon padding or artwork generation is applied.
The old JR core header/icon treatment is retired; the JR source remains solely for the unchanged About image.
Jeremy accepted this implementation hands-on; future icon aesthetic work is outside #241.

Packaging verifies actual EXE and installer icon frames against the approved ICO, checks the packaged ICO
hash, and requires the startup process to report `presentation-ready; splash-closed`. This report adds
handoff verification to the existing process-survival/Jobs activation smoke test; it does not await the
broader shell/background initialization tail. Smoke-test timeout limits test execution, not splash duration.

## Browser discovery activity (#130)

`BrowserNavigationSession.WorkingGeneration` represents one active folder discovery/reconciliation operation,
including direct and recursive scope and workspace restoration. Begin/cancellation/finally own the transitions;
obsolete completion cannot retire another generation. Preview batches have an independent lifetime.
The shell rechecks that authority after dispatcher delivery and a 150 ms display-only debounce, and presents
the existing Jobs radial visual with rotation in the existing status bar. Completion/cancellation has no
minimum display duration. There is no blocking overlay, recursive percentage, or traversal for counting.
Known Catalog results stay usable while the ring is visible. The tooltip explicitly distinguishes scope
discovery/reconciliation from later Preview generation. Tests awaiting navigation use operation state,
never the debounced visual's visibility as a completion signal.

The #180 investigation leaves Preview scheduling unchanged: each successfully reconciled folder immediately
submits to the existing bounded scheduler, including during an unfinished recursive walk. Metadata precedes
thumbnail generation where required; cached components are reused. The historical 10–20 second delay was
not reproduced. See [the evidence and disposition](performance/browser-loading-130-180.md).

## Catalog-backed Browser revisits (#131)

`BrowserNavigationSession` can now present a provisional Catalog snapshot before its existing authoritative
filesystem reconciliation completes. This updates the earlier filesystem-first presentation ordering below;
filesystem discovery remains the eventual source authority. The provider-neutral Media Asset service exposes
a RootId + relative-folder query, implemented with the Catalog's root/path index. Direct and Include Subfolders
scopes use that same query and the same Browser model, query/filter/sort, selection and Preview hydration.

`KnownContentAvailable` carries an explicitly `IsRevalidating` folder state. The grid shows known media and a
“Checking for changes” status; artifacts must match the stored Catalog source identity, component state and
generator version. It does not claim that source files have been revalidated. Cold/empty Catalog scopes continue
to await discovery; there is no invented folder-completeness cache. Root availability checks still precede
presentation and offline observations never delete retained Catalog/Preview data.

The same request then runs the existing direct reconciliation or bounded recursive discovery, committing its
final state as a refresh without adding history twice. Missing files disappear, changed source observations
invalidate old derived presentation, and surviving selection/query remain intact. Reconciliation identity is
carried independently of the optional derived-work batch. A Current Preview row with a missing physical
thumbnail is repaired by the existing scheduler/generator boundary. Freshly generated thumbnails replace
provisional ones once; overlapping progress notifications share one hydration operation.

Initial, final, scope and progress delivery are generation/cancellation guarded, including after dispatcher
queueing and Preview reads. A delayed tree reveal may focus only the still-selected node, since WPF focus itself
can trigger navigation. Watcher hints during initial loading/revalidation are coalesced and replayed through
authoritative refresh after completion, including saved-location restoration. Failed validation remains visibly
unverified and retryable. No second Catalog, Preview, Browser query or recursive discovery pipeline is created.

Opt-in `LightflowStudio.Browser` activities expose path-free stage durations without production log spam.
See [the investigation and measured evidence](performance/browser-131.md) for methods, limitations and scenarios.

## Shared Right Panel: Inspector, Subclips, and global Jobs (#223 / #225 / #238)

Home owns one reusable `ContextualRightPanel` beside the live Browser/Player center. Surfaces register a stable key,
title, and retained content control. `WorkspaceLayoutState` persists open state, preferred width (280–600 DIPs), and
active surface; responsive clamping preserves that preference when a narrow window temporarily reduces space.
Opening, closing, or resizing the panel never rebuilds Browser or Player. Jobs remains globally owned and uses the same host.
Subclips registers one retained `SubclipsView` through the same host seam. Generic surface availability hides the tab
outside a Catalog-backed Player video and falls back to Inspector without overwriting the preferred surface.
Opening a video with saved Subclips or creating/revealing one selects Subclips and opens the shared panel; empty
videos preserve the shared panel's open state. Switching tabs or closing the panel preserves current-asset selection
and review; changing assets retires them through Player's existing cancellation/generation lifecycle.

`SubclipsView` reuses the existing cards, posters, inline rename, extended selection, and action controls. Its event
forwarding returns commands to `PlayerViewerHost`, which retains the existing Catalog, Preview, playback/range,
and typed Export handoffs. The view and generic host own no domain services. The old fixed-width Player column,
Subclips pull, visibility flag, drawer-state event, and Jobs/Subclips mutual-exclusion coordinator are removed.

`MainWindow.Inspector` adapts the authoritative Browser selected tiles or `PlayerViewerHost.CurrentAsset` into immutable
inspection inputs. Current-asset notifications publish transitions without a second Player context. Video activation
from Inspector uses the same Browser-to-Player path, central host, playback coordinator, and lease. The panel presents
cached still/video Preview images through the existing WIC orientation/decode helper, never source probing or another
decoder. Inspector retains that cached image during Player context; Player owns the actual video presentation.
Video inspection prefers the Browser thumbnail because #205 preferred-frame/color regeneration publishes that artifact,
while a standard Preview may still show the automatic frame. Existing regeneration completion invalidates Inspector,
which reads the committed path again and decodes fresh bytes; it owns no poster intent or additional playback lease.
The Relative path folder action resolves the current root/relative path through `IMediaRootService` at action time,
then passes only the containing directory to Explorer. Offline/unavailable folders produce an actionable message.

`MediaInspectorService` reads #70 `IPreviewStoreService` normalized snapshots and `IAssetClassificationStore`.
It reads selections in batches of 128 and aggregates off the dispatcher into one row per field. Missing/not-applicable
counts and known size/video-duration coverage prevent partial data from appearing complete. It does not schedule
probes, write Catalog data, or build a multi-asset raw matrix. Existing discovery/derived-work completion invalidates
the view. Missing, stale, failed, and offline source states remain explicit, and cached artifacts can be retained offline.

The Inspector does not parse or display raw provider metadata. The underlying #70 raw contracts are retained for
other consumers. Friendly groups reflect the existing normalized contract; no Location/Creator data is invented where
#70 does not supply it. Catalog classification is a separately labeled read-only group. Metadata export (#224)
and richer analysis (#207) remain backlog work. Descriptive editing (#216) is delivered through Catalog-owned contracts described below.

Hydration is cancellable, debounced, and generation-guarded, including cached-image completion. Hiding the panel
retires pending work. Inspector focus prevents shell Browser file actions and Player shortcuts from consuming its
text/navigation keys. One right-panel icon toggles open/closed state, also available through Ctrl+I in Home.
Normal hydration has no status chatter; loading text appears only after 750 ms, and durable pending/error states remain
explicit. Same-asset refreshes retain the displayed Preview while generation checks reject obsolete results.

## Current platform

- Native Windows desktop application
- C# / .NET 8
- WPF user interface
- FFmpeg and FFprobe as bundled processing dependencies
- Installer and portable release packaging
- Local JSON settings and state
- Rotating local activity logs

Lightflow Studio is evolving from a video-focused application into a capability-based media utility. The architecture changes incrementally: existing capabilities move onto shared contracts as they mature instead of requiring a flag-day rewrite.

## Unified Jobs presentation

Browser filesystem operations introduced by #206 use immutable `FileOperationIntent` and terminal
`FileOperationResult` records. One centralized `FileOperationPromotionPolicy` decides whether an ordinary operation
executes directly or appears in Jobs; command semantics do not change at that boundary. Promoted filesystem work
projects into the same Jobs drawer through capability-neutral card/lifecycle vocabulary. Each card carries a typed
capability detail projection: Export and filesystem DataTemplates are selected by that type in both the drawer and
full Jobs workspace, so filesystem work cannot fall through an Export-shaped detail body. Typed filesystem intent
stays separate from Export definitions, FFmpeg scheduling, and Encoding history. A small active-intent
checkpoint becomes an explicit Interrupted provenance record on restart; transfers are never claimed to have resumed.

`WindowsFileOperationPlatform` contains Recycle Bin mechanics; normal Delete never silently falls back to permanent deletion.
`BrowserDeleteOperation` captures and preflights the complete selection before confirmation or Jobs admission.
`WindowsRecycleCapability` queries the actual volume and performs a shell planning pass whose `PreDeleteItem` sink
always aborts before mutation. If any target cannot safely recycle, one styled decision explicitly authorizes permanent
deletion of the entire selection or cancels without creating work. The execution sink also vetoes permanent deletion.
Lightflow-authored moves update `RootId + relative path` on the existing Catalog asset after filesystem success, so
all `AssetId`-keyed user state remains attached. Copies enter new-asset reconciliation and never inherit the source
`AssetId`. Filesystem watcher events remain hints and cannot become an alternative owner of these mutations.

The full Jobs workspace is a keyed presentation/query layer over two existing authorities. `GlobalExportScheduler`
remains the sole owner of modern current execution, queue order, progress, concurrency, reservations, commands, and
recovery. `JobHistoryStore` remains the durable terminal-record boundary. The workspace never polls FFmpeg or
reconstructs non-terminal state from History.

Modern terminal Jobs are written as one-item History records with the same `JobId`. While such a Job remains in the
scheduler snapshot, the combined projection emits one row keyed by that `JobId`, uses scheduler state for live
presentation, and attaches the matching History record only for durable Review & Rerun/removal actions. After restart,
terminal modern Jobs naturally project from History alone. Progress reconciliation updates keyed rows without
replacing the entire historical collection.

Legacy multi-item History records are projected as individually inspectable media rows, but every row retains its
backing historical record identity. The record stays indivisible for Review & Rerun and deletion and is never rewritten
into modern Jobs. `EncodingHistoryRerun` continues to revalidate source identity and reconstruct a reviewable Encoding
setup; it never executes directly.

Durable History removal is exposed only through `IJobHistoryStore`. The store atomically rewrites the versioned History
document for explicit record IDs. It does not touch the modern scheduler checkpoint, legacy unfinished-runtime
checkpoint, exported/partial media, reservations, or output-identity artifacts. This is distinct from the compact
drawer's session-only dismissal.

### Jobs command eligibility and cleanup (#297)

`JobActionState` projects each adapter's lifecycle and typed command contracts for both compact cards and full
workspace rows. Selection aggregates each operation independently: selected removal requires every selected row
to be removable, without requiring matching capability or result payloads. Context menus target their own stable
JobId and recheck eligibility when invoked; right-clicking a selected row preserves the existing selection.

Compact **Clear all** dismisses represented terminal cards for the session, independently of **Cancel all**;
active and recoverable NeedsAttention work remains visible. Full **Clear all terminal Jobs** applies to the current
search/filter and leaves nonterminal rows intact. Full removal delegates Export records to `IJobHistoryStore` and
filesystem records to `FileOperationHistoryStore`, then suppresses removed terminal IDs in the session projection.
Legacy Export records remain indivisible. Export History addition and removal share a store lock so background
completions cannot overwrite a concurrent user deletion or lose an unrelated completion. Filesystem removal never
touches the active-intent checkpoint. Neither action deletes media, output identity, reservations, or recovery.

Visual Index results remain session-only. Premiere's handoff journal is required reconciliation provenance, so
full-view clearing of those rows is explicitly session-only; the confirmation explains they can return after
restart. That journal is never deleted as Jobs cleanup. No second persistence/history authority is introduced.

Retry retains capability-owned semantics: Export NeedsAttention retries through scheduler revalidation; saved
terminal Export records offer Review & Rerun, with existing immutable-history reconstruction and current validation;
Visual Index retries the original AssetId through its current-source/Color adapter. Filesystem and Premiere have
no generic Retry. Queue pause eligibility now follows the shared admission authority; an already-paused queue
remains resumable even when empty. Running operations continue; individual Export pause still holds waiting work.

The later #297 hands-on decision replaces Export-only concurrency with **Active jobs**. `JobsAdmission` is the
single application-wide start/slot authority used by modern Export, Visual Index, promoted filesystem operations,
and Premiere Jobs. Adapters retain lifecycle, result, cancellation, reservation and durable recovery ownership.
Waiting work acquires one slot per Job in admission order; it does not report Running or accrue execution time.
Premiere's exclusive lane preserves serial dispatch without occupying slots for its waiting handoffs. Queue pause
holds starts for all these capabilities. Lowering the ceiling drains existing work without interrupting it;
increasing it starts additional eligible work. Completion, failure and cancellation release capacity. Export waiting
reorder swaps its pending admission positions. The saved `MaxSimultaneousExports` and `IsExportQueuePaused` keys
are retained for compatibility but now configure this shared policy. Foreground Player derived-frame demand and
direct operations outside the Jobs queue remain independent; #293's foreground priority is preserved.

Hands-on refinement: both surfaces merge capabilities by immutable creation/acceptance time, oldest first, with
new Jobs appended at the bottom. Completion/start timestamps and terminal-state grouping never change row order.
Explicit Export scheduler ordering is retained within its existing list slots, including after waiting work starts.
Inline lifecycle controls are visible only while applicable to unfinished work; terminal cards expose only Clear.
Typed terminal Retry/Review & Rerun remain context actions. The shared Export output path opens Explorer with the
existing output selected; missing files and shell failures produce a styled explanation. Legacy Review & Rerun
uses the existing LUT catalog selection helper (No LUT has an empty path, not a null path).

## Platform boundaries

Lightflow Studio is Windows-first, not Windows-entangled. Shared product semantics remain platform-neutral wherever practical. Platform-specific implementations belong behind explicit boundaries; platform and runtime concepts must not leak into durable domain models or shared contracts.

### Application instance ownership

Normal desktop startup acquires stable per-user/session application ownership before storage configuration, Catalog
open/migration/recovery, Preview initialization, background monitoring, Jobs recovery, or `MainWindow` construction.
The Windows implementation is isolated at the application boundary and uses a named mutex for crash-safe ownership
plus a current-user-only named pipe for versioned launch requests. Its identity is product-stable rather than derived
from the executable path, so installed and portable copies cannot become competing owners. A losing process either
forwards its launch request and exits or records a bootstrap diagnostic and exits safely; it never falls through into
normal initialization. The current request handler restores and activates the existing WPF window without changing
workspace state. Future argument behavior can extend the launch-request contract without introducing Windows handles,
mutexes, pipes, or WPF types into durable domain state or feature services.

- **Domain models stay platform-neutral.** Catalog data, Asset identity, Media ranges, Color intent, Preview identity, Encoding jobs/history, and capability handoffs do not depend on WPF, HWND, Flyleaf, D3D11, DirectShow, or other platform-specific runtime objects.
- **Playback is an adapter boundary.** Lightflow owns playback semantics; Flyleaf and D3D11 provide the current Windows implementation. Another platform backend could implement the same semantics without redefining Catalog, Color, or range intent.
- **Color intent is renderer-independent.** Camera/technical and Creative LUT assignments are Lightflow domain state. GPU resources, shader objects, and renderer handles are transient implementation details and never become Catalog state.
- **Preview generation is independent from live playback.** Rebuildable Browser Previews and future Preview derivatives do not depend on the Windows Player implementation merely because both can render Color.
- **Encoding stays engine-neutral at shared boundaries.** Job contracts describe media transforms; FFmpeg syntax and process details remain behind Encoding implementation boundaries.
- **Presentation does not become application logic.** WPF may collect choices and present state, while reusable behavior lives behind typed services and contracts where practical.
- **Filesystem identity is logical, not OS-path identity.** Stable `RootId + relative path` and `AssetId` semantics remain authoritative. Absolute Windows paths are runtime resolution details rather than durable asset identity.
- **Subclips snapshot working ranges.** The Catalog's single `MediaAssetRanges` primary row remains mutable per-asset review intent. A durable `Subclip` copies an explicit saved In and Out into its own stable `SubclipId`, keyed only to `AssetId`, with an independent name. Exact `(AssetId, InTicks, OutTicks)` uniqueness is enforced by the Catalog service and database. Legacy `Ordinal` storage and typed reorder compatibility remain intact for migration/history safety, but current-product presentation and Export order is authoritative In timestamp ascending, then stable `SubclipId`; no schema rewrite is needed for that policy. Revision-checked mutations reject stale changes. Paths, output planning, Jobs, and Preview pixels never enter Subclip identity.
- **Subclip review remains transient.** The Player keeps a desktop-style selected-ID set for management/future Export handoff plus one active Subclip review target layered over the existing playback range policy; activation seeks to its authoritative In and supplies its Out only while playback is armed. Double-click uses that same decoder and boundary path to seek and play immediately. Neither selection writes the asset's mutable working range or saved Subclips. The shell hosts the retained Subclips view beside Inspector in one shared Right Panel; Jobs is a globally owned Browser-only peer tab, and only the shared panel owns width and open state. Posters are bounded, cancellable Preview work cached beneath the configured Previews root by observed source identity, stable `SubclipId`, generator version, and exact In ticks. Rename therefore reuses pixels, while source or In identity changes rebuild them.
- **Platform-specific dependencies are isolated and documented.** Adding a Windows-only dependency or API requires recording the boundary that owns it, the shared contract it implements, whether durable state depends on it, and what another platform would need to replace.
- **macOS is a near-term platform requirement (#345).** Shared semantics remain reusable while Windows adapters ship first. Avoid speculative duplicate implementations and premature abstraction. The architectural smell test is: *Could this platform-specific implementation be replaced without changing Lightflow's durable product semantics or migrating user intent?*

This boundary discipline preserves product semantics while future macOS input, playback and presentation adapters are developed. The first #345 action slice establishes that boundary without completing the macOS port.

### Portability review checklist

- [ ] Durable state contains no platform-specific runtime concepts.
- [ ] Shared contracts do not expose WPF, Flyleaf, or D3D11 types.
- [ ] Platform-specific code is behind an adapter or service boundary.
- [ ] Replacing the platform implementation would not require redefining Catalog or user intent.
- [ ] No unnecessary cross-platform abstraction was introduced before it was needed.

## Layers

### Live Player Color

The Player resolves durable Camera/technical and Creative assignments through the Catalog Color contracts and
builds one ordered, renderer-independent runtime pipeline. The Windows playback adapter translates that pipeline
into a device-scoped D3D11 processor installed through Flyleaf's generic post-process seam; Flyleaf remains unaware
of LUTs and Lightflow Color semantics. The pass runs after Flyleaf's video conversion and built-in processing for
both live presentation and native snapshots. An empty/default pipeline and momentary Original bypass use the same renderer-targeted GPU draw
with zero active LUT stages; this is essential for live swap-chain targets, where copying before Flyleaf's final
render-target/state restoration does not produce a presentable frame.

Player Color accepts the same validated UTF-8 3D `.cube` resources as the folder-backed library: sizes 2–256,
optional `DOMAIN_MIN`/`DOMAIN_MAX`, RGB rows in standard red-fastest `.cube` order, and trilinear interpolation.
One-dimensional and combined 1D/3D files remain unsupported. Values outside the declared input domain are clamped;
LUT output is passed to the next ordered stage without an implicit color-space conversion. Camera is evaluated once
before Creative. GPU buffers and shader state are transient playback-adapter details and are never durable Catalog
state; Preview generation and Encoding remain independent consumers of the same intent.

The Player opens Flyleaf, restores an optional saved-In position, attaches presentation, and publishes transport
controls without waiting on LUT discovery, Catalog Color intent, runtime LUT preparation, selector construction, or
GPU Color setup. It immediately projects the current immutable cache snapshots (at minimum `No LUT`) into both
selectors. A generation/revision-guarded continuation then restores durable per-asset Color intent and applies
Camera → Creative without reopening or interrupting playback. A new asset defaults to Original with independent
Camera and Creative `No LUT` selections. Those selectors are the persistent controls and remain available when the
Player controls publish; choosing a LUT makes Color active and clearing both stages returns to Original. Hold-C is a
momentary renderer bypass only. Neither selector interaction starts or waits on discovery.

### Browser Color materialization and Encoding

Catalog Color is durable per-asset user intent: optional Camera/technical and Creative assignments remain keyed to
stable `AssetId` values, and current active state is derived from any non-default assignment. The Browser-to-Encoding capability handoff is
the materialization point for that intent. Alongside the independent saved-range snapshot established by #144,
each Browser input receives an engine-neutral `MaterializedColorPipeline` containing the derived active state
and ordered Camera then Creative resource identities. Changing Catalog Color later cannot mutate the prepared
Encoding input, running job, history record, or rerun.

Encoding owns execution and reproducibility. During handoff every currently available assigned LUT is validated,
checked against its content SHA-256 identity, and copied into the application-owned content-addressed Encoding LUT
resource store. Job definitions record stable LUT identity, stage, descriptive name, content hash, and the relative
resource key; they do not use the configured live LUT folder path as durable identity and do not embed FFmpeg
syntax. Moves or renames of identical content retain the same identity and store object. Planning resolves and
revalidates the saved content before execution. A missing, invalid, unreadable, or hash-mismatched required Camera
or Creative resource is an input/stage-specific preflight error and never falls back silently to Original.

Browser-originated batches with assignments expose two mutually exclusive modes. **Render assigned Color** uses
each input's saved pipeline; either Camera or Creative intent makes current Catalog Color active, while both stages at
`No LUT` means Original. Current Catalog assets cannot independently disable Color while retaining LUT assignments.
**Original / manual Export LUT**
bypasses every assigned pipeline and preserves the existing global No LUT/manual LUT workflow. Assigned Color and
the global manual LUT cannot be composed implicitly. Heterogeneous batches therefore render each input's materialized
Camera → Creative stages without per-file reconfiguration, while inputs materialized with no assignments remain Original.

The centralized Encoding filter builder applies video stages deterministically as trim → Camera LUT → Creative LUT
→ deinterlace → frame-rate conversion → scale/pad. Materialized Color is serialized in the ordinary job definition,
included in output/resume identity and diagnostics, and restored directly by Review & Rerun. Historical and running
jobs never query current Catalog Color or rescan configured LUT folders. Older history records omit the optional
per-item snapshot and deserialize as the legacy Original/manual mode. Historical serialized snapshots retain their
recorded enabled/disabled value for deterministic reruns and backward compatibility; that legacy snapshot field does
not restore an independently editable disabled-with-assignments state to current Catalog assets.

The Browser-to-Export source context is a directory identity, not a media-asset identity. Handoff therefore
resolves the current `MediaRootInfo`, applies segment-aware containment to the context's relative folder, and
validates the resulting directory with directory semantics. Individual selected inputs continue through the
stricter asset resolver. This distinction keeps ordinary and recursive Browser scopes exportable while retaining
root/offline safety and preserving each input's output-relative path beneath the originating folder.

Browser selection operations share one capability evaluation and one action implementation across the persistent
selection toolbar and tile context menu. Export and typed Camera/Creative LUT assignment require identified video
assets; Preview regeneration accepts identified video or still assets; unavailable Rename remains visibly disabled.
LUT menus read the current cache snapshot and never start discovery. Right-click preserves an existing
multi-selection or replaces it with the previously unselected tile before opening the shared menu.

### Presentation

WPF views and code-behind currently own navigation, dialogs, accessibility behavior, and control updates. Presentation code may gather user choices and display plans, progress, and results. It must not put UI controls into durable job definitions or construct FFmpeg syntax itself.

`MainWindow` still coordinates the Encoding page while that feature is migrated incrementally. Its process pause/close behavior is intentionally retained rather than introducing a broad MVVM rewrite.

`MainWindow` is the permanent Lightflow application shell, with Browser/Player as its stable home rather than one peer module among many. Focused actions such as Export open owned modals without replacing or rebuilding that home. The global bottom Jobs affordance opens the secondary full Jobs destination; its explicit Back action returns to the already-live Browser/Player context. The Browser-only Right Panel Jobs tab exposes compact global activity using the same width, toggle, and resize boundary as Inspector/Subclips. A restrained upper-right application menu exposes Settings and About without recreating a module strip or capability launcher. `ShellDestination` maps only these supported transitions; retired or unknown tab identities resolve to Home. Legacy Review & Rerun alone may enter a hidden compatibility review surface after `EncodingHistoryRerun` revalidation, and that surface has no permanent navigation or persisted shell identity.

The earlier Settings layout described here is superseded by [Settings authority #291](#settings-authority-291) and [configurable shortcuts #353](KEYBOARD_SHORTCUTS.md). Settings remains a lightweight shell utility hosted alongside the live Home surface. Its presentation uses a compact
keyboard-navigable category list with one contextual page for General folders, Color, Export, Storage, or Tools.
Ordinary preferences are separated from Catalog/Preview maintenance, and uncommon encoder and recovery controls use
progressive disclosure. The existing explicit Save boundary remains intentional: a save validates the complete
preference set, atomically persists `AppSettings`, applies Export defaults, refreshes only changed LUT collections and
their live Player selectors, and re-evaluates processing dependencies. Storage relocation, Catalog recovery, and
Preview maintenance retain their own explicit transactional actions and never masquerade as ordinary preference saves.
Entering or leaving Settings changes only `ShellDestination`; it does not reconstruct Browser/Player state or disturb
the global Jobs scheduler.

The shell is intentionally dark-only. Shared neutral canvas, surface, panel, raised, divider, focus, and selection resources live in `Themes/LightflowShell.xaml`; existing reusable control styles remain application-scoped. Warm brand color is reserved for focus, primary action, small identity details, and status—not broad content surfaces—so photography and video can remain visually authoritative. Keyboard focus, redundant selected-state weight, minimum window dimensions, and resizable grid regions are part of the shell contract. See [Dark-only design system](DESIGN-SYSTEM.md).

Issue #107 adds Explorer-familiar, filesystem-first navigation without changing Catalog identity. `IBrowserStorageProvider` presents ready/unavailable local, removable, and mapped volumes alongside managed/pinned Media Roots; the editable current-path control also accepts eligible absolute local, mapped, and UNC/share paths. `IBrowserLocationResolver` converts every absolute folder transition into a logical `RootId` plus normalized relative folder before reconciliation. It reuses the most-specific existing containing mapping; otherwise it establishes one stable natural anchor at the volume root or UNC share root. Automatic anchor creation is idempotent and does not enumerate or index anything. Only the explicitly visited folder is passed to `IMediaDiscoveryRefreshService` and the #98 enumerator, so establishing an anchor never triggers recursive drive/share indexing.

Natural volume/share anchors may coexist with a more-specific managed library. Resolution always selects the most-specific containing root, preserving that library's stable asset identity within its boundary while the broader anchor serves other folders. Manual overlap protection remains for unrelated managed roots; natural anchors are the narrowly scoped exception needed for low-friction browsing and managed-root reconnect. Catalog assets continue to use stable `RootId + relative path`; WPF never writes Catalog rows directly.

`BrowserNavigationSession` retains accepted logical locations and history while the user visits other Lightflow workspaces. Back, Forward, Up, and Refresh operate on filesystem-familiar absolute locations but resolve through the logical-root boundary again when crossing folders. Refresh does not add history. A per-request generation and linked cancellation token make navigation latest-request-wins and suppress late results. Unavailable volumes/roots, bad paths, and provider-neutral enumeration failures remain non-destructive workspace states. Path containment and reparse-point rejection stay behind existing services.

Preview schema 3 adds an allowlisted `PreviewFailureReason` to the existing thumbnail component record, migrating
schemas 1 and 2 in place. Grid and Details project the same persistent failure badge and sanitized tooltip; unknown
and legacy failures use the generic message. Only the decoder boundary classifies engine output, and detailed
diagnostics are written to Activity Log. Generating state suspends the badge; successful retry clears it. The failure
classification is rebuildable Preview data, not Catalog intent. Source invalidation makes it stale with the component.

Shared scrollbar templates use WPF Track's supported minimum metrics (56-DIP button metrics produce a 28-DIP thumb,
24 DIPs of visible chrome). Track retains proportional sizing and computes drag mapping using the rendered length;
scroll extents, input commands and virtualization are unchanged. Browser search removes its local vertical padding
inside the 34-DIP toolbar chip; the shared TextBox template and search behavior remain unchanged.

The Browser's left navigation owns the complete folder hierarchy. Selecting or expanding a drive, share, managed library, or child folder loads that location through the same authoritative navigation pipeline. Accepted Back, Forward, Up, and direct-path transitions expand and select the corresponding hierarchy node, including dynamically presenting an eligible UNC share first reached through the path field. The central #107 surface filters enumeration results to supported files only; directories never appear as central rows. `BrowserTreeModel` keeps this synchronization and file filtering independent of WPF. Issue #107 deliberately does not add thumbnail presentation, media selection, sorting/filtering/search, Player/Viewer presentation, Inspector/Color, or Browser-to-Encoding handoff; Issues #108–#112 extend this workspace.

Materializing a folder's tree node requires its own real folder enumeration; `BrowserTreeModel` deliberately keeps that boundary (it holds no `IMediaFolderEnumerator` reference and performs no I/O). Disclosure expansion requests a listing independently of selection/navigation. For a never-visited Location without a Catalog identity, the handler first uses the existing `BrowserLocations.ResolveAsync` boundary to resolve or establish its natural volume/share anchor, then enumerates through `IMediaFolderEnumerator`. Direct-path entry and other programmatic navigation that jump straight to a deep, never-visited folder do not have that per-level opportunity: `BrowserTreeModel.EnsurePathChain` still needs to create identity nodes for every intermediate segment immediately (so the target is selectable and scrollable right away), but those intermediate nodes start as `IsMaterialized = false` structural stubs — each has only the single child leading toward the target, not that folder's real sibling list. `BrowserTreeNode.IsMaterialized` distinguishes a real listing (set by `BrowserTreeModel.ApplyDirectoryListing`, which backs the existing `ReplaceDirectories` reconciliation) from that structural stub. After every successful navigation, `MainWindow.RevealBrowserTreeAncestorsAsync` calls `BrowserTreeModel.GetUnmaterializedAncestors` and, for each returned node only, performs one `IMediaFolderEnumerator.EnumerateAsync` call (the same reusable #98 enumerator navigation already uses — no second enumeration path) and applies the result. Ancestors already materialized by ordinary navigation are skipped, so this is a no-op in the common case; it only does real work the first time a never-visited deep path is reached directly.

Issue #108 turns the central surface into a virtualized media thumbnail grid without introducing any parallel enumeration, Catalog, Preview, or filesystem-watching path. Lightflow's Browser is a media browser, not a general-purpose file browser: `BrowserGridModel.IsPresentable` reads the classification the existing #98 `IMediaTypeRegistry`-backed registry already assigned to each entry and admits only supported still image, RAW image, and video categories into the grid; folders, standalone audio, and unknown/unsupported files (documents, archives, executables, sidecars such as DJI's `.LRF`/`.SRT` companions, etc.) are excluded from presentation entirely rather than shown as a placeholder tile. This is a presentation-only filter over the existing classification — it does not maintain a second, WPF-owned extension list, and it does not change which entries become Catalog assets or which folder entries `BrowserTreeModel`/the current-path toolbar show.

`BrowserNavigationSession` already calls `IMediaDiscoveryRefreshService.RefreshAsync` at `DerivedWorkPriority.Visible` for every folder it loads; `BrowserFolderState` now also carries the `IDerivedWorkBatch` that call schedules, so the grid consumes the batch navigation already produced rather than resubmitting work. `BrowserGridModel` builds one `BrowserGridTile` per presentable entry in the existing deterministic enumeration order, matches each tile to its stable Catalog `AssetId` using `IDerivedWorkBatch.Reconciliation.Items` (no separate `IMediaAssetService` lookups), and applies a generated thumbnail's resolved absolute path for any asset the batch reports with a `Succeeded`, `Current`, or `NotNeeded` thumbnail-component outcome — `NotNeeded` is what a previously-cached, still-current thumbnail reports, since the scheduler skips calling the generator again rather than reporting `Current`, and the grid must still resolve that already-existing cached path rather than leave the tile on its placeholder — read once through `IPreviewStoreService.GetAsync`. Thumbnails update tiles in place; `BrowserGridModel.Populate` reuses existing tile instances by stable `RelativePathKey` across a non-destructive refresh so already-resolved thumbnails and selection survive it. RAW assets are presentable but currently never receive a generated thumbnail (and permanently show their category glyph instead), since thumbnail generation remains scoped to `image`/`video` `MediaAsset.MediaType` values; a supported asset that later becomes missing/offline/corrupt keeps whatever representation existing Catalog/Preview durability behavior already gives it — Issue #108 does not add new handling for that case.

Issue #138 adds a separate tile-facing projection for durable user-authored Catalog state. `BrowserAssetState` is an extensible flags vocabulary rather than a trim-specific tile property; `CatalogBrowserAssetStateStore` projects Catalog-owned facts without changing thumbnail generation or moving rebuildable Preview facts into the Catalog. The Browser reuses the reconciliation batch's stable `AssetId` values and reads state for those IDs in bounded SQLite batches, then updates existing tile instances in place. Player saves publish committed semantics without referencing Browser presentation controls; the Browser host maps those changes into flags after commit. Per-asset revisions prevent an older asynchronous folder-state read from overwriting a newer committed change without allowing an unrelated or previous-scope save to invalidate the rest of the folder's projection. Thumbnail files and Preview rows remain untouched throughout. #138's original single aggregate diamond presentation was superseded by #161's state-specific shared vector vocabulary and three presentation modes.

Issue #205 adds one more Catalog-owned per-asset user intent without making Preview pixels authoritative: an optional exact decoded media timestamp selects the preferred Browser Preview frame. The Player may commit or reset that timestamp only while video is already paused, using the displayed decoded timestamp (including a retained backward-stepped frame) without seeking, FPS-derived addressing, or implicit pause. The existing Color-aware thumbnail generator reads the intent after entering its generation gate, uses it instead of automatic representative-position selection, and folds timestamp plus Catalog revision into the ordinary Preview visual identity. It rechecks that combined Color/frame identity before publishing, so older asynchronous work cannot overwrite a newer choice. Reset removes the intent and regenerates only that asset through the same automatic Preview path; Catalog stores no image bytes or thumbnail path.

Issue #161 extends that projection with durable saved-Subclip presence (`EXISTS`/distinct `AssetId` rows in `Subclips`) in the same bounded batches as Review Range and Color. Successful first-create/final-delete mutations publish presence through the Player host boundary only after the Catalog commit; rename is deliberately silent. Every live durable-state mutation owns exactly one flag: Browser and Player Color, Player Review Range, and Player Subclips all pass their post-commit truth through MainWindow's shared single-flag publication boundary, which advances the per-asset revision before updating that flag in place and therefore cannot erase unrelated state. Only a bounded authoritative Catalog projection may replace the complete mask, and its captured revision is rejected if any newer live commit for that asset occurred while the read was in flight. `BrowserViewMode` is presentation-only state propagated across retained tiles without repopulation or query/selection changes. Preview makes the Preview surface the tile's only persistent content: no durable icons or Info frame, and the shared filename container is genuinely collapsed so it reserves no footer height (the unchanged outer tile tooltip/automation label still identifies the asset). Info reserves a quiet upper future-state frame, insets the Preview, places only active state vectors in a lower frame, and keeps the filename; Hybrid keeps the full Preview, overlays the same compact active-state cluster, and also keeps the filename. The shared bracket, stacked-range, and segmented-wheel vectors remain shape-distinct independent of selection color. One global view choice persists in tolerant `WorkspaceLayoutState` beside Preview size and follows the user unchanged across folder navigation and scope changes; it is never keyed by Catalog/folder identity and never touches reconciliation, filesystem enumeration, or Preview cache identity. Info and Hybrid share one dynamic icon-item spacing resource: compact at Small and more open at every larger size, while collapsed inactive presenters naturally close the row.

Issue #148 extends that separation to Color-aware visual derivatives. Catalog `AssetColorIntent.ColorIdentity` remains durable intent and never enters `PreviewSourceIdentity`, so LUT changes invalidate visual artifacts without reprobeing technical metadata. Preview schema 2 stores a distinct visual identity for both `Thumbnail` and `StandardPreview` artifact slots; this is a shared persistence/identity contract, not a claim that a separate `StandardPreview` renderer currently applies Color. The implemented Browser visual-generation path is the thumbnail-sized Browser Preview renderer, and #148 makes that path Color-aware. Its canonical Original identity is used when both stages are clear, while Camera-only, Creative-only, and ordered Camera→Creative intent produce their committed Color identity. Artifact paths include source plus visual identity, and generation re-reads both source and committed Color immediately before publication so stale work is discarded rather than overwriting newer intent. Video Browser Previews reuse the existing FFmpeg thumbnail renderer with ordered `lut3d` filters; unavailable LUTs retain honest prior pixels, persist a retryable failed state, and are never marked current. Startup LUT discovery and Browser restoration are independently asynchronous: after both cached LUT stages finish their initial refresh, the current Browser reconciliation is resubmitted once at visible priority (or audited when a later scope applies), ensuring an earlier attempt that honestly failed against not-yet-published LUT snapshots is retried and persisted Original→Color or Color-A→Color-B mismatches cannot wait for an in-session assignment event. Automatic/background and Color-triggered requests are ensure-current operations, while the explicit Regenerate Previews command remains force rebuild. A shared per-asset gate serializes overlapping UI batches; after that gate and the bounded renderer gate are acquired, ensure-current work resolves the latest committed Color and rechecks source, generator, and visual identity before taking an activity lease. Thus queued Camera→Creative bulk passes coalesce naturally: obsolete in-flight output still fails supersession, not-yet-started assets render only the latest pipeline, and later requests already satisfied by that render return Current without FFmpeg or a working-indicator flash. The existing bounded generation path publishes transient per-asset activity for genuinely rebuilding initial, background, Color-triggered, and manual work; tiles keep their current bitmap or placeholder under a small indeterminate indicator, cleared by lease disposal on every success, failure, cancellation, or supersession. Multi-asset regeneration reports each completed artifact at the shared batch boundary immediately after that asset's generation lease ends, so the Browser applies successful Preview pixels per tile without waiting for later assets while failures remain isolated and honest. `BrowserAssetState.Color` projects committed intent immediately through #138's bounded Catalog read and uses a compact six-hue segmented color-wheel marker with a gray unselected border and black selected border, independent of both artifact pixels and transient working state. The user-facing product term for these Browser images is Preview/Previews; established internal thumbnail generator/path contracts remain technical implementation names. Manual Regenerate Previews is a compact refresh icon immediately left of the Grid-only Preview-size controls in the Browser status/presentation area, targets the applicable selected image/video assets when selection exists, otherwise every applicable asset in the grid model's authoritative unfiltered current/effective recursive scope; invocation starts immediately without confirmation, and all targets still flow through the same bounded generator.

The grid is virtualized by grouping tiles into fixed-width rows (`BrowserGridLayout`) and letting a native `VirtualizingStackPanel` recycle only the realized rows; each row's own tile `ItemsControl` is a non-wrapping horizontal `StackPanel`, deliberately not a `WrapPanel` — a row already contains exactly as many tiles as `BrowserGridLayout.ComputeColumns` decided fit, and a panel that can independently re-wrap that content risks disagreeing with that count and producing a misaligned row. `ComputeColumns` sizes every tile's footprint as `TileWidth + TileSpacing`, matching that every tile's trailing WPF margin (including the last tile in a row) is real, counted layout space, not spacing that only exists between tiles. `MainWindow` recomputes the column count from the media canvas's available width on layout changes, so both application resizing and dragging the Locations splitter reflow the grid without introducing horizontal scrolling. Selection (`BrowserGridSelection`) is keyed by stable `RelativePathKey` rather than visual containers, so it survives recycling and refresh; single-click, Ctrl-toggle, Shift-range, Select All, and clear-on-empty-canvas are implemented directly against tile indices rather than relying on a `Selector`'s built-in multi-select model, since tiles are nested two levels below the virtualized row list.

`IMediaRootMonitoringService` gained a `FolderRefreshed` event, raised with the same `(RootId, RelativeFolder)` key it already computes internally when its debounced authoritative refresh completes. `MainWindow` subscribes and re-runs the existing `BrowserNavigationSession.RefreshAsync` path when the changed folder matches the one currently open, so external filesystem changes reach an open Browser view without any Browser-owned `FileSystemWatcher`; explicit Refresh remains the authoritative recovery path regardless. Issue #108 deliberately does not add sorting/filtering/search, Player/Viewer, filmstrip navigation, Inspector, Color/LUT controls, Collections, ratings/tags, Compare, or a user-facing thumbnail-size control; Issues #109–#112 extend this workspace.

Issue #109 adds indexed sort/filter/search and lightweight status entirely in the media-area toolbar, never the Locations sidebar (which stays scope-only, with no permanent Filters section). `BrowserQuery` (`SortMode`, `SortDescending`, `Filters`, `SearchText`) is a small, WPF-independent record with no dependency on how the current scope was reached — filesystem folders and delivered static/Smart Collections; Favorites remain backlog #323 — so a Smart Collection captures one as saved query intent through the accepted #217 contract without any transient UI control ever coupling directly to Collection persistence. `BrowserGridModel` now separates the full presentable set (`_allTiles`, the identity/thumbnail/metadata home, unaffected by the current query) from its query-applied projection (`_visibleTiles`, what `Tiles`/`Rows`/tile `Index` actually reflect); `BrowserQueryEngine.Apply` is a pure filter→search→sort function over already-resident tile data — faceted filtering over stacked `BrowserFilterPredicate`s (predicates for the *same* `Field` OR together, since they are alternative values of one facet; predicates for *different* fields AND together, each narrowing the previous group's result — ordinary faceted search, never exposed to the user as an explicit AND/OR choice, only which values are checked where), filename/path substring search, and sorting by name, capture date, filesystem modified date, media type, file size, or video duration — so applying a query never synchronously probes a source file. Capture date and duration are progressively populated from #91's existing metadata probe (already scheduled by the same discovery batch #108 already consumed for thumbnails) via `BrowserDerivedWorkProjection.AssetsNeedingMetadataLookup`/`BrowserQueryEngine.ExtractSortableMetadata`, mirroring the thumbnail-lookup projection including its `NotNeeded` case; items missing a sort-relevant value always sort to the end regardless of direction rather than jumping to the top on Descending. Because that metadata can still be arriving after a folder opens, `MainWindow` coalesces at most one re-sort roughly 800ms after any capture-date/duration-relevant change settles, rather than resorting per asset while a large folder streams in.

The revised interaction model (still #109) replaces a row of permanent one-off filter `ComboBox`es with progressive disclosure: `BrowserFilterPredicate` is plain, equatable data (`Field` plus a per-field value — only `MediaType` is implemented; the enum exists so later fields such as date, file size, duration, camera, lens, resolution, frame rate, rating, labels, flags, and keywords extend the same shape rather than requiring a redesign) with computed, non-stored `Label`/`Matches`/`RemoveAutomationLabel` members, so two predicates describing the same condition stay structurally equal without a hand-written `Equals`. `BrowserQuery.WithFilterAdded`/`WithFilterRemoved` are the only ways `Filters` changes, each returning a new immutable query (`WithFilterAdded` is a no-op if the predicate is already active; `WithFilterRemoved` returns the same instance — `Assert.Same`-testable — if it was never active). Because `Filters` is a list, `BrowserQuery`'s auto-generated record equality cannot reliably compare two queries for content equality (list members compare by reference, not sequence), so `BrowserGridModel.SetQuery` no longer short-circuits on an "unchanged" query — recomputation is cheap enough that this is a deliberate simplicity-over-micro-optimization tradeoff rather than a hand-rolled `Equals` override.

`Filter ▾` is a `ToggleButton` opening a `Popup` (mirroring the existing `RequirementHelpButton` pattern, but `StaysOpen="False"` for standard click-outside-to-dismiss dropdown behavior rather than a hover tooltip). `MainWindow.ApplyBrowserQuery(Func<BrowserQuery, BrowserQuery> transform)` is the single place that calls `BrowserGridModel.SetQuery`, and always finishes by calling `SyncBrowserQueryToolbarVisuals`, which reflects the model's current `Filters` onto the removable-chip `ItemsControl` (each chip is a real `Button`, not a bare clickable `TextBlock`, so removal stays keyboard-reachable and -activatable), quick media-type buttons, advanced-clear state, and sort-direction glyph. The chip row (and the space it would occupy) is `Visibility.Collapsed` whenever no advanced predicate is active, keeping the everyday toolbar a single quiet row.

A follow-up mockup-driven revision (still #109) adds a persistent All/Images/RAW/Video `ToggleButton` row alongside `Filter ▾`. Each media-type button is an **independent toggle**, not a mutually-exclusive pick: clicking an inactive button adds that predicate (`WithFilterAdded`), clicking an active one removes it (`WithFilterRemoved`) through the guarded `ToggleBrowserMediaTypeFilter` helper. `WithoutField` clears a facet entirely ("All", a no-op returning the same instance if the facet was already empty — the same `Assert.Same`-testable shape as `WithFilterRemoved`). `SyncBrowserQueryToolbarVisuals` checks "All" only from there being zero active media-type predicates, never from every individual button happening to be checked: "no explicit filter" and "every type explicitly selected" render the same tiles but are deliberately kept as two distinct, faithfully-preserved selections rather than normalized into one. `MainWindow.InitializeBrowserQuickFilterButtons` (called once from the constructor) generates one button per `BrowserGridModel.PresentableCategories` — the same list `IsPresentable` itself is built from — so the toolbar can never silently omit a category the grid actually presents; only "All" (not a media type) is hand-declared in XAML. Because the permanent buttons communicate the complete media-type facet, #210 removes Media Type from the advanced dropdown and `SyncBrowserQueryToolbarVisuals` excludes it from the active-filter chip row. The search box gained a placeholder ("Search assets…") via an overlay `TextBlock` (`IsHitTestVisible="False"`) bound to the box's own `Text` through a new `StringEmptyToVisibilityConverter`, and a window-level `PreviewKeyDown` handler focuses it on Ctrl+F, scoped to only act while the Browser tab is selected and the toolbar is enabled (a folder loaded) so the shortcut never steals focus from another workspace.

Issue #210 fills the extension seams #109 reserved without changing the query architecture. `BrowserFilterPredicate` now represents high-value normalized Preview facets (camera make+model, lens, capture-date range, minimum duration, exact resolution, and exact frame rate) plus durable Catalog facets (Color applied/Original color, Camera LUT presence, Creative LUT presence, saved working range, and saved Subclips). Same-field alternatives still OR and different fields still AND; active advanced predicates use the existing removable chips. Media Type exists only in the persistent toolbar, while the advanced dropdown gives Camera, Lens, Capture Date, Duration, Resolution, Frame Rate, and Lightflow State separate scannable groups plus an advanced-only Clear all filters action. Clear all retains toolbar Media Type and Search intent.

Advanced-choice discovery is contextual but non-recursive. `BrowserQueryEngine.ApplyAdvancedFilterContext` projects `_allTiles` through only current Media Type predicates and text search; it deliberately ignores every advanced predicate. Camera, lens, resolution, frame-rate, duration-threshold, and state presentation is then derived from that already-resident/hydrated set. Descriptive facets expose checkable predicates only when multiple known values can narrow the context; exactly one known value instead appears as quiet, non-selectable context, with coverage stated as all contextual items or only the known subset when other metadata is pending. Lightflow State remains a stable workflow-control group: its choices show counts computed only from tiles with an applied authoritative Catalog projection, and zero-count choices remain visible but disabled. An already-active zero-count choice stays enabled so it can be explicitly removed. Active predicates are never rewritten or removed when scope/search makes them temporarily unmatched: their chips remain explicit until individually removed or cleared through the deliberate advanced-only action. Duration uses compact creator-oriented thresholds that actually split the contextual duration set, and capture date accepts an inclusive optional-ended range. This remains transient `BrowserQuery` intent suitable for later #74 Smart Collection persistence; #210 adds no query persistence or second expression language.

Frame-rate filtering has one Browser-only canonicalization boundary: `BrowserFrameRate.Canonicalize`. Precise probed frame rate remains unchanged in authoritative Preview metadata and on the hydrated tile. Discovery, predicates, matching, chips, and single-value information all call the same function. The nearest standard nominal rate among 23.976, 24, 25, 29.97, 30, 50, 59.94, and 60 is selected only within 0.5% of that nominal value; overlapping neighborhoods deterministically choose the nearest nominal rate. Genuinely nonstandard positive rates remain distinct at the Browser's 0.001-fps presentation/query precision, while missing, non-finite, and non-positive values remain unknown and never form a bucket.

The hydration boundary remains explicit. `BrowserTechnicalMetadata` is a Browser-resident projection of #70/#91 normalized `PreviewRecords.MetadataJson`; `PreviewStoreService.GetManyAsync` reads requested Preview rows in bounded SQLite batches, replacing the earlier per-asset lookup loop, and streamed metadata changes share #109's roughly 800 ms coalesced query reapplication. `BrowserAssetQueryState` enriches #138's existing bounded `CatalogBrowserAssetStateStore` projection with Camera/Creative stage presence and Subclip count while retaining `BrowserAssetState` flags for presentation compatibility. Color, range, and Subclip services remain authoritative; committed live changes advance the existing per-asset revision, apply the coarse presentation flag immediately, then refresh that asset through the same Catalog projection so stage/count predicates stay current. Filter edits themselves are pure `BrowserQueryEngine.Apply` operations over `_allTiles`: no Preview/Catalog calls, source resolution, or synchronous probing occur per tile or per edit, and recursive scopes use the identical candidate-set → resident projection → query pipeline.

Missing semantics are deliberately not truthy defaults. A tile has separate `MetadataApplied` and `AssetStateApplied` hydration facts. A missing/not-yet-current Preview field matches neither an exact/threshold technical predicate nor a fabricated `0`; Catalog-backed negative predicates such as Original, no saved range, and no Subclips match only after the authoritative Catalog projection has applied, so a pending state read is not confused with a known negative. A current normalized metadata record may legitimately contain only some optional fields; each predicate requires its own value. This distinction stays entirely in Browser-resident projection state and does not create durable denormalized truth.

Issue #126 gives the Browser status line (`BrowserStatusText`) a permanent home in the application's existing bottom status bar rather than a Browser-only strip of its own. That bar (`Grid.Row="2"` on the outer `Window`, a sibling of `MainTabs` rather than nested inside the Browser tab's content) already carried app-wide health (`StatusText`, e.g. "Encoding tools ready") for every workspace; before #126 the Browser tab additionally stacked its own status card directly above it whenever Browser was open, which read as two unrelated status surfaces layered together and cost an extra `Auto` row (plus its `8`px spacer) in the Browser workspace grid — that grid is back to 5 rows now that `BrowserGridHost` is its last row again. `BrowserStatusText`, a divider, and `BrowserPresentationControls` (a `StackPanel` docked to the trailing edge, hosting #125's thumbnail-size slider — see below) now dock to the trailing edge of the *same* `DockPanel` the app-health segment fills, and `MainWindow.SyncBrowserStatusBarVisibility` shows or hides that whole trailing group based on whether the Browser tab is the one currently selected — called from `MainTabs.SelectionChanged` for ordinary tab switches, and once explicitly right after `InitializeComponent()` in the constructor for the initial state, since `MainTabs`' XAML-declared `SelectedIndex="0"` default means `SelectionChanged` can fire before later-declared elements in the file (`BrowserStatusText` among them) are connected — the same `InitializeComponent`-timing hazard already documented for `BrowserSortCombo`/the filter checkboxes, guarded here with a null check rather than `_synchronizingBrowserQuery` since it has nothing to do with the Browser query. `UpdateBrowserStatusText` itself is unchanged and unconditional: Preview-generation progress keeps it current even while the Browser tab (and therefore this segment) is hidden, so switching back mid-generation never shows a stale count.

Issue #125 occupies that reserved `BrowserPresentationControls` slot with a compact, notched thumbnail-size slider. `BrowserThumbnailSize` (`Small`/`Medium`/`Large`/`ExtraLarge`/`Huge`/`Maximum`) is the one semantic presentation-state value — deliberately not `BrowserQuery` state, Browser scope, Catalog, or Preview-generation policy — and `BrowserGridLayout.ThumbnailSizes` is the single ordered list every other piece of this feature derives from: the slider's `Minimum`/`Maximum`, a persisted level's valid clamping range, and `TileWidthFor`/`ThumbnailAreaHeightFor`'s per-level pixel dimensions (Medium is exactly the fixed 168×108 footprint that existed before #125, so a missing/legacy persisted value or an untouched slider renders pixel-identical to pre-#125 behavior). `Huge`/`Maximum` (384×248 and 512×330) were appended after hands-on testing found the original four-stop range topped out too small — declared *after* `ExtraLarge` in the enum specifically so every already-persisted level (0-3) keeps meaning exactly the same pixel size. `Maximum`'s 512px width sits exactly at the #70 thumbnail generator's `maximumPixelDimension` ceiling (`WicImageThumbnailRenderer`/`FfmpegVideoThumbnailRenderer`, both 512), the largest a landscape-oriented cached thumbnail can fill without any upscaling — the practical quality ceiling this revision works within rather than introducing a second, higher-resolution Preview tier; every level stays at or under that same ceiling on both axes. Each step from one level to the next grows the tile width by at least 20% (Small→Medium→Large→ExtraLarge→Huge→Maximum: 120→168→224→288→384→512), so every notch — including the two new top ones — reads as a clearly perceptible size change rather than a token increment. `MainWindow.ApplyBrowserThumbnailSize` is the single authoritative apply point: it tracks `_browserThumbnailSize`, pushes the value to the slider (guarded against re-entering `BrowserThumbnailSizeSlider_ValueChanged`), sets two `Window.Resources` entries (`BrowserTileWidth`/`BrowserTileThumbnailHeight`) every tile's `Border.Width`/thumbnail-`Border.Height` bind to via `DynamicResource` — not `StaticResource`, since a `DynamicResource` binding re-resolves for every realized/recycled tile whenever those resources change, including tiles the slider changes while virtualized out of view — and calls the existing `UpdateBrowserGridColumns` (now `BrowserGridLayout.ComputeColumns(width, BrowserGridLayout.TileWidthFor(_browserThumbnailSize))` instead of the old fixed-default overload) to reflow. Changing size never touches `BrowserGridModel.Populate`, `SetQuery`, or any Preview/Catalog API: the grid's tile *objects* and their `ThumbnailPath` are completely unaffected by a size change, so an already-cached thumbnail is simply redrawn at the new element size by WPF's existing `Image`/`Stretch="Uniform"` handling — reusing the #70 cache exactly as the issue requires, with no second thumbnail pipeline. `SetColumns`' existing no-op-if-unchanged check and `Rebuild`'s reuse of existing tile instances (unchanged from #108) mean selection, ordering, and item count all survive a size-driven reflow the same way they already survive a window/Locations-pane resize. The chosen level persists as a plain clamped level index, `WorkspaceLayoutState.BrowserThumbnailSizeLevel`, read/written only at `SaveWorkspaceState`'s existing shutdown/debounce point (mirroring how `BrowserLocationsPaneWidth` is only captured there too) — not on every slider tick. Adding this second `WorkspaceLayoutState` property exposed a latent bug in the two setters: `SetBrowserLocationsPaneWidth`/`SetBrowserThumbnailSizeLevel` both used to replace `Layout` outright with a brand-new record, which was harmless while only one property lived there but would have silently dropped whichever property was set first now that `SaveWorkspaceState` calls both setters back-to-back — fixed so both setters merge into the existing `Layout` section instead.

The glyphs flanking the slider are one-step decrease/increase `Button`s, not decorative. Both route through the identical `ApplyBrowserThumbnailSize` call the slider itself uses — via `BrowserGridLayout.StepLevel(current, ±1)`, a pure function that reuses `ThumbnailSizeFromLevel`'s existing clamp rather than a second bounds check — so a button click, a slider drag, and workspace restoration are three callers of one apply path, never three separate sizing mechanisms. `StepLevel` works directly off `BrowserThumbnailSize`'s own underlying enum value, which is declared in exactly the same order as `ThumbnailSizes`, so the enum value already *is* the list index with no separate lookup needed. The buttons' `IsEnabled` is likewise derived from that one authoritative list (`(int)size > 0` / `(int)size < ThumbnailSizes.Count - 1`) inside `ApplyBrowserThumbnailSize`, not a hardcoded boundary, so it can never drift if levels are added again. Persistence is unaffected: a button click updates `_browserThumbnailSize` and the live UI exactly like a slider change, and is only ever written to disk at `SaveWorkspaceState`'s existing shutdown/debounce point — no click handler touches `WorkspaceStateService` directly.

Selection is a property of the item (tracked by stable key against `_allTiles`), not of the current view: changing sort/filter/search never drops a selection just because an item is temporarily hidden, and `SelectedTotalSizeBytes` sums the whole selection regardless of visibility — only an explicit Select All/Clear, or genuine folder navigation, changes what is selected. `BrowserGridSelection.ResetAnchor` clears only the shift-range anchor on a query change, since the old visible positions it referred to no longer apply. The toolbar itself resets to defaults only when the Browser's actual scope (RootId + relative folder) changes — a same-folder refresh (monitoring, explicit Refresh) preserves the chosen view. `BrowserStatusPresentation.Describe` is a pure formatter for the toolbar's status line: visible/total counts, selected count/size, and live Preview-generation activity read from the same `IDerivedWorkBatch.Progress` #108 already tracks.

Issue #121 adds a versioned, WPF-independent `WorkspaceStateService` over `workspace-state.json` (alongside `settings.json`/`state.json` under the same `ApplicationDataDirectory`, never inside `CatalogDirectory`/`PreviewsDirectory`) as the one reusable abstraction for per-user/per-machine UI state; `WorkspaceStateStore.Load`/`Save` are tolerant of a missing, malformed, or partially unusable document (a bad `Browser` section alone does not discard `Window`/`Layout`) and `Save` writes through the same same-directory-temp-file-plus-`File.Replace` pattern as `AppSettingsStore`. The service holds one in-memory `WorkspaceState` that callers update cheaply and often (on every successful Browser navigation, on `Window_Closing`); an actual disk write only happens at `Window_Closing` and from a short debounced timer after a Browser navigation, never synchronously on every resize/navigation event. Browser location identity is deliberately root-agnostic — `WorkspaceBrowserLocationState` stores `RootId` plus `RelativeFolder`; the paired `LastResolvedAbsolutePath` is retained only as fallback/diagnostic text and is never consulted for navigation, so a remapped root's stale physical path can never steer restoration.

`BrowserLocationRestoration.RestoreAsync` is the sole Browser-restoration orchestrator and drives only the existing `BrowserNavigationSession.NavigateToRootAsync`/`NavigateToPathAsync` methods — the same calls a manual root click or direct-path entry already makes — so restoration adds no parallel enumeration/reconciliation/monitoring path. An offline or unmapped saved root resolves through `NavigateToRootAsync`, which already preserves and surfaces the honest `RootUnavailable` state a manual click on that root would show. An online root walks `AncestorRelativeFolderCandidates` — the saved folder, then each ancestor up to the root itself — calling `NavigateToPathAsync` for each candidate in turn; a missing/renamed folder fails at `BrowserLocationResolver`'s cheap existence check before ever reaching Catalog reconciliation, so only the one candidate that actually resolves triggers real reconciliation work, giving a deleted folder graceful, side-effect-free fallback to its nearest still-valid ancestor. `MainWindow.RestoreBrowserLocationAsync` runs this once after Locations storage entries are populated (so an offline root already has a tree node to show its unavailable state against) and feeds a successful result through the same `ApplyBrowserState`/`RevealBrowserTreeAncestorsAsync` path ordinary navigation uses; any outcome that resolves nothing leaves the Browser in its normal default empty state rather than blocking startup. The original #121 did not restore media selection; #247 supersedes that policy through the workspace continuation section described below.

Issue #247 extends the same per-user `WorkspaceStateService` to schema version 2. `Continuation` stores the existing typed `BrowserQuery` and query lock, logical expanded folder identities, shared sidebar offsets, AssetId selection/Shift anchor, a top-asset/within-row grid scroll anchor with pixel fallback, and optional Player continuation. Window/layout/Collection persistence remains in its existing sections. Final #124 recursive-root configuration remains Catalog-owned; normal navigation derives Include Subfolders rather than reading the obsolete workspace toggle. JSON section recovery isolates malformed Player data from otherwise valid Browser/window/layout state; writes retain the same atomic replacement and two-second debounce/shutdown lifecycle. Input schedules a debounced snapshot of current domain state, never per-frame or per-pixel disk writes.

`MainWindow.Workspace.cs` hydrates query/presentation intent before the first visible scope. Catalog-known content still uses #131's normal early presentation and Preview/state readers; selection intersects the restored result set. The existing pixel-virtualized rows provide extent/row metrics for content-anchored scroll restoration when layout becomes valid. `WorkspaceTreeRestoration` materializes only recorded branches and their required prefixes through `IMediaFolderEnumerator`, without Browser navigation, media reconciliation, or recursive descendant walks. Individual missing branches are skipped; saved flags restore collapsed ancestors as well as unrelated expanded branches. Startup reveal does not assign focus or scroll over the saved viewport.

Both normal Browser opens and continuation use `OpenResolvedBrowserPlayerAsync` and the same `PlayerViewerHost.OpenAsync`. Continuation resolves AssetId through `IMediaAssetService`, so current root/path relocation remains authoritative. Missing media falls back to the surrounding Browser; unavailable roots retain the host's existing honest unavailable presentation. For video, the existing normalized display timestamp is clamped to current duration and sought while paused before attaching the media surface. The host restores #199 Fit/pixel zoom, clamped pan, Loop, speed, source-valid rational cadence, mute/volume, and surviving Subclip selection through their existing owners. No range/Subclip/Color intent is copied into workspace state. Fullscreen, autoplay, input/focus/drag state, overlays, animations, and unfinished dialogs are excluded.

A revocable `WorkspaceRestorationRequest` supplies cancellation across navigation, folder materialization, identity resolution and Player opening. Actual mouse/key/wheel input and normal navigation revoke startup intent before their own actions; every delayed continuation publication checks cancellation, with normal Browser/Player generations remaining authoritative. The initial saved Player presentation is prepared before the window appears, avoiding a visible populated Browser-to-Player transition. Queued Browser scroll restoration is also discarded by new Browser input after Player startup has completed; image decode checks cancellation before publishing its surface. Inventory and final acceptance validation are recorded in `docs/performance/workspace-247.md`.

Hands-on testing of #121 surfaced a noticeable dead period before the restored folder/tree/media appeared. Instrumented timing on real hardware (a real, previously-Catalogued folder, not a synthetic empty one) found the delay had two independent causes, addressed separately rather than papered over with a spinner. First, `MainWindow`'s `Loaded` handler previously ran `RefreshDependencyHealthAsync` (~640-780ms — it spawns real `ffmpeg`/`ffprobe` subprocesses), `RefreshHistory`, `RefreshBatchFiles`, and `RefreshLuts` — all Encoding/History-tab work invisible on the Browser-default startup screen — sequentially *before* Browser restoration was ever kicked off; reordering so `RefreshBrowserStorageAsync` and `RestoreBrowserLocationAsync` run first cut the delay before restoration starts from roughly 1.1s to roughly 0.16s, a genuine reduction in serialized work rather than a perceived-only fix. Second, the reconciliation `BrowserLocationRestoration.RestoreAsync` itself performs for a real, already-Catalogued folder (source fingerprinting/observation over its files) remained roughly 2.2s for a real multi-clip video folder in testing; that cost is inherent to #99's reconciliation design and is not addressed here — instead, `MainWindow.ShowBrowserRestoringState` reflects the saved destination (`BrowserLocationRestoration.DescribeSavedLocation`, a pure function reading only the already-loaded `RelativeFolder`'s last segment or the diagnostic `LastResolvedAbsolutePath`, no I/O) as `Loading <folder>…` with a subtle indeterminate `ProgressBar`, reusing the existing in-canvas `BrowserLoadingOverlay` rather than a modal dialog or splash screen. This is set in `MainWindow`'s constructor immediately after `ApplyRestoredWorkspaceLayout`, before `Loaded` even fires, so it is part of the window's first rendered frame. Ancestor/sibling tree materialization was already fire-and-forget via `RevealBrowserTreeAncestorsAsync` before this change and needed no further deferral. Every non-success restoration outcome (offline root, unresolvable folder, cancellation, or an unexpected exception) explicitly restores an honest terminal state — `ApplyBrowserNavigationFailure` for a diagnosable failure, or `MainWindow.ShowDefaultBrowserEmptyState` otherwise — so the loading overlay and its custom label can never linger.

`WorkspaceWindowPlacement.Clamp` is a pure function validating saved window bounds against the currently connected monitors' work areas (supplied as plain `ScreenWorkArea` rectangles, independent of WPF or `System.Windows.Forms.Screen`) before `MainWindow`'s constructor applies them, ahead of `Show()`. Bounds are enforced to the window's declared minimum size and, when no connected monitor shows enough of the saved position to be usable (monitor removed, resolution/DPI changed), are recovered centered on the primary work area instead of reopening off-screen. Only maximized/normal state is tracked (`WorkspaceWindowState` has no minimized concept at all), and `MainWindow` seeds its last-non-minimized `WindowState` immediately after applying a restored value rather than waiting on `StateChanged`, since that event does not fire for the window's initial programmatic state. The Locations-pane and shared Right Panel widths follow the same restore-before-show, capture-at-`Window_Closing` pattern by reading/writing their shell columns' `GridLength` directly; future workspace splitters (Player filmstrip height, Compare divider position) add further nullable properties to the same `WorkspaceLayoutState` record without any architectural change.

Issue #124 adds recursive Browser scope — Include Subfolders. Its final design (a product/architecture course correction after hands-on use of an earlier continuous-outline revision, described further below) separates four distinct concepts that are easy to conflate: (1) the **selected Browser location** — the one folder actually open, always `BrowserNavigationSession.State.Location`; (2) **Catalog recursive-root configuration** — durable, user-authored `BrowserRecursiveRoot` rows, each an "Include Subfolders was turned on here" marker, root-agnostic (`RootId` + normalized relative folder, never an absolute physical path) and independent of whatever folder happens to be open; (3) **effective inherited scope mode** — whether the *selected* location is itself a stored root or a descendant of one, derived fresh on every navigation via `BrowserRecursiveRootLogic.IsEffectivelyRecursive`, never cached or manually toggled; and (4) `BrowserQuery` — sort/filter/search, which this feature never touches at all. The pipeline these four compose into is `selected location + effective mode (derived from Catalog recursive roots) → candidate media set → BrowserQuery → visible ordered result set`, extending #108/#109's pipeline rather than replacing it.

A stored recursive root is **inherited** by every descendant folder beneath it: enabling Include Subfolders at `2026` makes every folder under `2026` (`2026/August`, `2026/August/Wedding`, ...) show as effectively recursive without a separate root for each. But the **selected folder is always the discovery base** — never the stored root. Selecting `2026/August` while `2026` is the stored root shows the toggle ON (inherited) and browses `2026/August` plus *its* descendants only, never `2026/January` or `2026/December`; this is what lets a future multi-folder selection (each selected folder independently evaluating its own effective mode, with candidate sets unioned before `BrowserQuery` — explicitly out of scope for this PR) stay straightforward rather than needing this seam redesigned later. Navigating to a folder outside every stored root's coverage (e.g. `2025`, unrelated to the `2026` root) shows the toggle OFF and browses that folder directly — this never deletes or disables the `2026` root, which simply keeps governing its own subtree; returning to a folder under `2026` later shows ON again with no extra step, since effective mode is always freshly derived rather than remembered per visit.

`BrowserNavigationSession.SetIncludeSubfoldersAsync(bool)` is the only way to change recursive-root configuration, replacing the earlier standing-mode `SetScopeModeAsync`/`ScopeMode` field entirely. Turning it ON establishes the selected folder as a new stored root (`IBrowserRecursiveRootService.EnableAsync`). Turning it OFF while the selected folder is itself a root, *or* while it merely inherits one, removes whichever root currently governs it (`DisableAsync`) — deliberately never a per-folder "off" override or any hierarchical exception rule: recursive behavior is inherited from stored ON roots only, and disabling from an inherited descendant removes the whole governing ancestor root, so every other descendant of that root (siblings never individually toggled) reverts to direct-folder scope at the same time. Either way, the operation calls `Begin()` before touching the Catalog — not only inside the eventual reload — so a slow Catalog mutation itself immediately supersedes/cancels a still-in-flight prior request, then reloads the same folder as a same-folder `NavigationKind.Refresh` through the exact generation/cancellation/latest-request-wins machinery every other navigation already has, never pushing a back-stack entry and never touching `BrowserQuery`.

`IBrowserRecursiveRootService`/`BrowserRecursiveRootService` (`BrowserRecursiveRoots.cs`) enforce four deterministic normalization rules purely over an already-fetched root list, independent of SQL/Catalog/WPF and therefore directly unit-testable: (1) enabling a folder already covered by an existing root is a no-op — no redundant child root; (2) enabling an ancestor of existing root(s) removes those now-redundant descendant roots; (3) disjoint roots (e.g. `2025/Fair` and `2026`) persist independently; (4) disabling anywhere inside an inherited subtree removes the governing root, never a per-folder flag. Both "is this folder covered" and "which root(s) does disabling this folder need to remove" reuse `BrowserScope.IsWithinFolderScope` — the same segment-aware ancestry answer #101 monitoring relevance already uses (so "Trip" is never treated as an ancestor of "Trips") — one answer, now three consumers.

Persistence is Catalog-backed migration 2 (`CatalogMigrations.ApplyVersion2`), a `BrowserRecursiveScopes` table (`ScopeId`, `RootId` FK to `MediaRoots` with `ON DELETE CASCADE`, `RelativeFolder`, a case-insensitive `RelativeFolderKey` with a `UNIQUE(RootId, RelativeFolderKey)` constraint making re-establishing an already-recursive folder idempotent at the database level too) reachable only through `CatalogBrowserRecursiveRootRepository`, mirroring `CatalogMediaAssetRepository`'s exact conventions: a `Func<CatalogDatabaseSession?>` closure so the same instance keeps working across Catalog reopen/relocation, and `InvalidOperationException("The Catalog is unavailable.")` when the session is null — the same exception type `BrowserNavigationSession`'s existing generic Catalog-failure handling already converts into an honest Browser failure state, so this feature needed no second Catalog-unavailable UI path. Because identity is `RootId` + normalized relative folder only, a recursive root survives a Media Root physical-path remap unaffected (remapping only ever touches `MediaRootMappings.PhysicalPath`; `RootId` — the only thing `BrowserRecursiveScopes` references — never changes), application restarts, and navigating away entirely, independent of whichever Browser folder happens to be open when Lightflow closes. `WorkspaceBrowserLocationState.IncludeSubfolders` — the earlier revision's workspace-state field — is no longer written by `WorkspaceStateService.SetBrowserLocation` and never read to control effective mode; it is kept declared only so a document written by that short-lived earlier revision still deserializes without error, with no migration into the Catalog (the feature had not shipped to real users yet).

Recursive discovery is entirely service-layer and unchanged from its original design: `RecursiveMediaDiscoveryService` (`IRecursiveMediaDiscoveryService`) walks descendant folders by calling the *exact same* `IMediaFolderEnumerator.EnumerateAsync` + `IMediaDiscoveryRefreshService.RefreshAsync` pair per folder that a direct-folder view already uses for its one folder — there is no second reconciliation strategy, no parallel probing/thumbnail path, and no WPF-owned filesystem walk or watcher. The walk fans out with `Task.WhenAll` gated by a small `SemaphoreSlim` (default 4) around each folder's actual enumerate/reconcile pair, bounding concurrent filesystem/Catalog work regardless of how many folders exist, plus a total-visited-folder safety valve (default 20,000) that truncates pathologically large/looping trees gracefully (a noted diagnostic, not a failure) rather than walking unbounded. A descendant folder that individually fails (access denied, transient I/O, reconciliation failure) is skipped with a recorded diagnostic and its siblings still contribute — only a failure at the base folder itself fails the whole scope, matching "offline/unavailable roots remain non-destructive." Every visited folder's media files, reconciliation items, and (if scheduled) derived-work batch fold into one `RecursiveScopeResult`; `AggregateDerivedWorkBatch` combines the per-folder `IDerivedWorkBatch`s into the single `IDerivedWorkBatch` `BrowserFolderState.DerivedWork` already carries, so #108's existing grid/thumbnail/metadata hydration (`BrowserGridModel.ApplyAssetIdentities`, `BrowserDerivedWorkProjection`, `MainWindow.ApplyBrowserDerivedWorkResultsAsync`) needs no recursive-specific branch at all — it is simply handed a bigger batch. Because every folder's derived work still schedules onto the one shared `IDerivedWorkScheduler` instance (fixed worker pool, per-`AssetId` dedup) `MediaDiscoveryRefreshService` already uses, thousands of descendant assets entering scope cannot create unbounded Preview/metadata work merely by existing.

`BrowserFolderState.RecursiveMediaEntries` (populated only in `IncludeSubfolders` mode) is the flattened, files-only candidate set across every visited folder; `Entries` (this folder's own direct listing) is left untouched and keeps feeding `BrowserTreeModel.Synchronize`'s direct-child folder listing, since the Locations tree always reflects direct children regardless of scope mode — recursion is a media-canvas concern, not a navigation-tree concern. `MainWindow.ApplyBrowserState` populates the grid from `state.RecursiveMediaEntries ?? directFiles`, so `BrowserGridModel`/`BrowserQueryEngine`/`BrowserQuery` remain completely unaware recursion exists — and, by extension, completely unaware Catalog recursive-root configuration exists at all; `IsPresentable`'s existing #108 filtering (folders, standalone audio, and unsupported files excluded) and #109's full sort/filter/search/status behavior apply identically to the larger recursive set with no special-case query code.

Scope changes and query changes are deliberately asymmetric. `_browserQueryScope` (keyed on `RootId`+`RelativeFolder` only, unchanged from #109) still decides whether `BrowserQuery` resets — toggling Include Subfolders never touches it, so search/filter/sort survive a scope change exactly as #124 requires even though the candidate set itself changed. Selection uses a separate identity, `_browserScopeIdentity` (`RootId`+`RelativeFolder`+`BrowserScopeMode`): any change there — folder navigation *or* toggling Include Subfolders, even while staying in the same folder — calls `BrowserGridModel.ClearSelection()` before `Populate`, so an asset outside the newly active scope can never survive invisibly selected (relevant for future #75 capability actions). Because `RelativeFolder` is part of this identity, navigating between two folders that happen to inherit the very same stored Catalog root (e.g. `2026` → `2026/August`) is still a `RelativeFolder` change and therefore still clears selection via the normal folder-navigation rule — selection is never preserved merely because both folders share one inherited root. A true same-scope refresh (explicit Refresh, a relevant monitoring event) leaves `_browserScopeIdentity` unchanged and therefore preserves selection through `Populate`'s existing key-based retention, exactly like #108's non-destructive refresh.

Monitoring extends without a new watcher. `BrowserScope.IsWithinFolderScope` answers "is this monitoring event's folder inside that base recursive scope" (equal, a descendant, or the base is the Media Root itself); direct mode keeps #108's exact-folder match unchanged. Relevance is always keyed off the *currently open* `location` — the selected folder's own effective candidate scope — never the wider stored Catalog root: with root `2026` stored but `2026/August` selected, only `2026/August` and its descendants are relevant, not `2026/January` or `2026/December`. Because a burst of filesystem activity across many descendant folders can raise several `IMediaRootMonitoringService.FolderRefreshed` events in quick succession, and each one would otherwise re-run the entire recursive scope, `MainWindow` coalesces relevant recursive events through a dedicated debounce timer into one authoritative refresh rather than one per event — a refresh-storm guard layered on top of #101's own per-folder debounce, using the same debounce convention. Either way a watcher event remains a hint only; explicit Refresh stays authoritative.

A follow-up UX revision (still #124) moves Include Subfolders into the media toolbar, immediately before the All/Images/RAW/Video group — scope narrows the candidate set first, so it now reads left-to-right as *scope → media type → search → filter → sort*, matching that pipeline. It keeps its own `BrowserScopeToggleButtonStyle` (a two-folder icon composed entirely from the same verified folder glyph the Locations tree already renders, plus a text label) rather than the segmented group's or Filter ▾'s style, and a wider gap than the toolbar's other spacing is the only thing separating it from the media-type controls — enough to avoid reading as one of those segments without reading as unrelated to them. Its meaning under the final Catalog-backed model is the effective mode of the *currently selected* folder, exactly as described above — not a standing session-wide preference.

This revision also turns the recursive loading indicator from a decorative indeterminate accent line into a truthful progress bar, unchanged by the later Catalog-backed persistence revision. `RecursiveMediaDiscoveryService.DiscoverAsync` accepts an optional `IProgress<RecursiveScopeProgress>`; `RecursiveScopeProgress` (`FoldersDiscovered`, `FoldersVisited`) is deliberately not a final total — a true total is unknowable without a separate traversal this service does not perform — but an honest "done vs. currently known" pair computed from the same counters the walk already maintains (`WalkState.TryReserveFolder`/`MarkVisited`), reported once per folder discovery and once per folder completion with no extra filesystem work. `BrowserNavigationSession.RecursiveScopeProgressChanged` re-raises reports for whatever recursive walk is current, gated by the exact same generation check `Commit` already uses, so a report from a walk superseded by a newer toggle/navigation is silently dropped rather than ever reaching a subscriber — no separate staleness check is needed at the `MainWindow` layer. The session hands the discovery service a plain `SynchronousProgress<T>` rather than `System.Progress<T>`: `Progress<T>` posts its callback through the `SynchronizationContext` captured at construction — asynchronously, via the thread pool, whenever none is present — which made exactly when a report becomes observable non-deterministic; `MainWindow` marshals onward to the UI thread itself, explicitly, exactly like every other cross-thread signal in this file, so nothing depends on `Progress<T>`'s own marshaling. `MainWindow.ApplyRecursiveScopeLoadingProgress` stays indeterminate until `FoldersDiscovered` grows past the trivial single-folder case (so a small recursive scope never flashes a near-instant, uninformative "1 of 1"), then sets `Maximum`/`Value` directly from the reported counts — never a fabricated percentage. Direct-mode navigation never receives progress events at all, so its indicator stays indeterminate throughout, exactly as before.

A later revision replaced an initial continuous outline around the Locations-tree scope group — drawn only while the underlying model was a settable per-session `ScopeMode` field rather than durable per-folder Catalog data — with per-row iconography, since a group boundary stopped making sense once recursive mode became something individual folders inherit independently. That revision's own first two icon treatments (a two-folder stack, then a single glyph swapping between U+E8B7 and U+E838) both proved too subtle in hands-on use — every available Segoe Fluent Icons/MDL2 Assets folder codepoint read as an "open" folder rather than a genuinely filled one at this size. The icon is now a small hand-authored `Path` silhouette (straight-edged, no arcs, so its rendering can never depend on font/curve fidelity) shown in place of the outline glyph: a folder's icon is FILLED when it is active in Browser scope semantics — either it is the selected direct folder, or its effective Include Subfolders mode is ON (the stored recursive root or a visible/materialized inherited descendant) — and OUTLINE (still U+E8B7) otherwise. `MainWindow.xaml`'s `FolderIcon` (outline `TextBlock`) and `FolderIconFilled` (filled `Path`, `Data="M1,2 L6,2 L7.5,4 L15,4 L15,12 L1,12 Z"`) are overlaid in the same fixed-width icon column and toggled via `Visibility` (not a `Text` swap) by a single `DataTrigger` bound to `BrowserTreeNode.IsFilledFolderIcon` — a computed property (`IsSelected || IsRecursiveScope`) that both setters raise `PropertyChanged` for. An earlier revision used two independent `DataTrigger`s, one on `IsSelected` and one on `IsRecursiveScope`, each setting the same `FolderIcon`/`FolderIconFilled` `Visibility` — hands-on testing found this let a stored recursive root's icon incorrectly revert to outline whenever tree selection moved to an unrelated folder, even though the root's own `IsRecursiveScope` never changed, since two triggers independently mutating the same properties has no guaranteed precedence when one flips and the other doesn't. Deriving one authoritative boolean in the model and binding a single trigger to it removes that dependency on WPF trigger-precedence ordering entirely. Selection remains an entirely separate row concern (background/outline) from this icon, so a recursive subtree can show many filled icons while exactly one row is selected, and a recursive descendant is never itself made selected merely because its icon is filled. `MainWindow.SyncBrowserTreeRecursiveIcon` derives each node's `IsRecursiveScope` purely from its own already-carried `RootId`/`RelativeFolder` identity (set once, at the same points `AbsolutePath` identity is established — `BrowserTreeModel.AddCurrentRoot`, `ReplaceDirectories`, `EnsurePathChain`) against the full stored root list, and walks only already-materialized nodes (a collapsed branch's `Children` is just its one lazy-load placeholder, which this skips) — never forcing expansion or filesystem work, so a later-materialized descendant simply receives the correct icon the next time `SyncBrowserTreeRecursiveIcons` runs. `BrowserScopeToggleButtonStyle` (the toolbar toggle) shares this exact same outline/filled vocabulary and the identical `Path` geometry, toggled the same way on `IsChecked`, for one coherent icon language across toolbar and tree.

Presentation of effective recursive mode is deliberately decoupled from media discovery's completion. `BrowserNavigationSession.EffectiveScopeDetermined` fires immediately after `LoadAndCommitAsync` fetches the Catalog's stored recursive roots and derives effective mode — before the (potentially slow) recursive discovery or authoritative reconciliation that follows even begins — generation-gated exactly like `RecursiveScopeProgressChanged`/`Commit`, so a determination from a navigation superseded before reaching that point is silently dropped. `MainWindow.BrowserNavigation_EffectiveScopeDetermined` applies it immediately: updates `_browserRecursiveRoots`, resyncs every currently-materialized tree icon, reflects the toolbar toggle, and — see below — reveals/selects/scrolls the Locations tree to the location that is actually loading, all while the loading overlay and progress bar are still running underneath. `ApplyBrowserState` still redundantly reapplies all of this once the full state commits (cheap, and a safety net), but the tree/toolbar were already correct well before that point. This is what makes enabling/disabling Include Subfolders, and navigating into or out of an existing recursive subtree, read as immediate: tree selection and Catalog recursive-root configuration determine toolbar/icon presentation on their own, never gated on the eventual media result set. Because a Catalog mutation failure (`EnableAsync`/`DisableAsync` throwing) happens before `LoadAndCommitAsync` is ever called, `EffectiveScopeDetermined` never fires for a failed toggle attempt either — so a failed persistence attempt never visually commits a recursive-mode change the Catalog doesn't actually hold; the toolbar toggle instead reverts to whatever the last successfully committed state actually was, the same way `ApplyBrowserNavigationFailure` already handles every other Catalog-backed navigation failure.

`EffectiveScopeDetermined` also drives Locations-tree reveal now, fixing a startup-restoration gap: the tree previously stayed collapsed at the top-level storage list until the *entire* remembered navigation — including its media load — committed, even though the remembered location itself was known and valid much earlier. `BrowserNavigation_EffectiveScopeDetermined` calls the exact same `RequestBrowserTreeSelection(BrowserLocation?)`/`RevealBrowserTreeAncestorsAsync`/`BringBrowserTreeNodeIntoView` machinery every interactive tree click or direct-path navigation already drives — never a second, restoration-only tree implementation — as soon as the location is confirmed resolvable, materializing/expanding its ancestor chain, selecting its row, and scrolling it into view before the (potentially slow) content load that follows. Because this now fires for every navigation, not only restoration, ordinary interactive navigation gets the same early ancestor-reveal benefit; `ApplyBrowserSuccessState`'s existing later reveal call remains as an idempotent safety net (`GetUnmaterializedAncestors` is a no-op for anything already materialized). A location that later turns out invalid (deleted folder) never reaches this point with a false Ready status — `EffectiveScopeDetermined` fires once root/resolution succeed, before the folder-existence check that would produce `FolderNotFound`, so restoration's own ancestor-fallback loop naturally corrects the tree to the accepted candidate as each subsequent attempt runs.

That early reveal itself introduced a regression: for a folder never visited before — routine for startup restoration, especially several levels deep — setting `BrowserTreeNode.IsSelected`/`IsExpanded` does not synchronously produce the `TreeViewItem`-side `IsSelected`/`Expanded` state the `TreeView.ItemContainerStyle` bindings drive `SelectedItemChanged`/`Expanded` from; that only happens once WPF actually generates a container for the node, deferred to a later layout pass, unlike an already-realized row (an ordinary click, or a Back/Forward/Up target revisiting somewhere already materialized). `_synchronizingBrowserTree` — the existing #107/#108 reentrancy guard `BrowserFolderTree_SelectedItemChanged`/`BrowserFolderTreeItem_Expanded` check to distinguish "this change is ours" from "the user did this" — used to be reset back to `false` synchronously, immediately after `BrowserTreeModel.RequestSelection` returned, so that later, deferred `SelectedItemChanged`/`Expanded` slipped past it unprotected, got mistaken for a real interactive action, and re-triggered navigation through the ordinary click path — bumping `_browserUiGeneration` and silently invalidating whatever restoration navigation was still genuinely in flight, so it never reached `ApplyBrowserSuccessState`/`ApplyBrowserState` at all (an empty restored folder was left with the loading overlay gone but the toolbar still disabled and no empty-state message, since nothing had actually finalized it). The fix keeps the guard open longer rather than weakening the generation check that correctly caught the resulting staleness: `RequestBrowserTreeSelection(BrowserLocation?)`/`RequestBrowserTreeSelection(string)` now defer the reset, via `MainWindow.DeferBrowserTreeSynchronizingReset`, to the same `DispatcherPriority.Loaded` pass `BringBrowserTreeNodeIntoView` already waits for — by which point container generation for a freshly revealed node has reliably caught up — so the deferred WPF-side event lands while the guard is still up and is correctly ignored. The interactive-click overload, `RequestBrowserTreeSelection(BrowserTreeNode)`, is unchanged: its target row is already realized, so its selection always applies synchronously.

Hands-on testing found that guard-timing fix insufficient on its own: `BrowserTreeModel.EnsurePathChain` sets `IsExpanded = true` on every ancestor while revealing a deep location (restoration or a direct-path/programmatic reveal alike), and `MainWindow.BrowserFolderTreeItem_Expanded` — the handler wired to `TreeViewItem.Expanded` — used to treat *any* expansion, including one it triggered on itself while silently walking the ancestor chain, as "the user expanded this folder, so select and navigate into it." For an already-realized ancestor (typical for a shallow or previously-visited path) that firing was synchronous and genuinely happened *during* `EnsurePathChain`'s own loop, calling `RunBrowserNavigationAsync` for a shallower ancestor while a deeper restoration was still legitimately resolving — canceling it via the ordinary `Begin()` latest-wins path and explaining both the empty-folder toolbar lockup and a restored deep folder (`J:\Photography\DJI Neo 2`) settling on its own Media Root (`J:\Photography`) instead. The same mechanism explained a second, independently reported symptom: clicking the disclosure chevron on any collapsed folder also selected that row and replaced the Browser grid, since `Expanded` fired for that exact click too, and a third: an active recursive scan's progress resetting to zero for each descendant folder, since the *ancestor chain the scan's own tree materialization walked* could likewise fire spurious `Expanded` events that restarted the whole scan with a fresh `WalkState`. `BrowserFolderTreeItem_Expanded` no longer calls `RunBrowserNavigationAsync`/selects the row at all — it materializes the folder's real children directly (one `IMediaFolderEnumerator.EnumerateAsync` call plus `BrowserTreeModel.ApplyDirectoryListing`, the same primitive `RevealBrowserTreeAncestorsAsync` already uses for ancestors), so expansion and selection/navigation are now fully independent actions, matching a conventional tree control, and cannot race or restart anything regardless of WPF's container-realization timing. (#281 removes the remaining first-selection dependency: an unanchored Location resolves through the existing location service on expansion intent, without navigating or selecting.)

A second, independent contributor to the recursive-progress-reset symptom: `MainWindow`'s monitoring-driven debounce timer (`_browserRecursiveRefreshDebounceTimer`, coalescing #101 `FolderRefreshed` hints into one authoritative refresh) could itself restart an already-in-flight load, since some drives/watchers — particularly removable or network media, exactly what a folder like `J:\Photography` sits on — report a recursive scan's own folder reads back as spurious "changed" notifications. Ticking the timer while a load is already visible in the loading overlay now no-ops rather than calling `RunBrowserNavigationAsync` again: the in-flight load already performs a full, current enumerate+reconcile pass over the same scope and will reflect the change once it completes, so restarting it would only cancel it mid-walk and reset its progress. This is scoped narrowly to the monitoring-driven trigger; an explicit user action (Refresh, navigating elsewhere, toggling Include Subfolders) is never guarded and always wins immediately, exactly as before. `RecursiveMediaDiscoveryService`'s own `WalkState` was independently confirmed correct throughout — one shared, monotonically-increasing counter pair for the whole walk, never reset mid-`DiscoverAsync` — so the "reset" was always an extra top-level navigation being started, never a service-layer aggregation bug.

The filled-icon color was changed from a hard-coded amber (`#E4B85A`, the tree's own pre-existing, Explorer-adjacent folder color, which the outline state keeps unchanged) to `{StaticResource ShellFocusBrush}` — the same warm accent (`#FF9A66`) `BrowserScopeToggleButtonStyle`'s own checked-state `Chrome` border already uses, reused rather than introducing a second, independent accent value. Both `MainWindow.xaml`'s `FolderIconFilled` (tree) and `ScopeGlyphFilled`'s checked-state `Fill` (toolbar) now read from that one resource, so a filled folder — selected direct, recursive root, or inherited descendant — and the active Subfolders toggle read as one coherent, distinctly-Lightflow accent language rather than a generic filled-folder color.

The `Expanded`-handler fix above closed the most common trigger for the startup-fallback/toolbar-lockup symptom but, per further hands-on testing, was not the only one. `TreeView.SelectedItemChanged` fires whenever `TreeView.SelectedItem` changes for *any* reason, including a purely passive, programmatic `BrowserTreeNode.IsSelected` push from `RequestBrowserTreeSelection(BrowserLocation?)`/`RequestBrowserTreeSelection(string)` (the two "sync the tree to a navigation already happening elsewhere" call sites `BrowserNavigation_EffectiveScopeDetermined` and direct-path entry use) — and for a node whose container WPF has not yet realized, that event is deferred to a later, unpredictable layout pass rather than firing synchronously, so no fixed `DispatcherPriority.Loaded` delay can reliably still be "inside" a synchronization window by the time it lands; a sufficiently deep or cold-start reveal can still slip past it. `MainWindow._browserTreeRevealedNode` closes this gap independent of timing: it records the specific node the most recent passive reveal targeted, and `BrowserFolderTree_SelectedItemChanged` ignores (and consumes) a matching event outright rather than treating it as a fresh interactive selection — regardless of how long WPF defers it — since that reveal's own navigation, if any, is already being driven independently through `BrowserNavigationSession` and must never be raced by a second, competing one started here. The field is set only by the two passive-reveal overloads, never by the interactive-click overload (whose target is always already realized, so its own selection always applies synchronously), and is cleared the first time it matches, so a later, genuinely new interactive selection of that same row is never suppressed.

The recursive-progress bar's indeterminate→determinate transition was also smoothed: `MainWindow._browserRecursiveProgressLastDiscovered` tracks the previous report's `FoldersDiscovered`, and `ApplyRecursiveScopeLoadingProgress` now stays indeterminate not only below the trivial single-folder threshold but for as long as the denominator is still actively growing report to report. Flipping to determinate the instant `FoldersDiscovered` first reached 2 previously produced a jarring visual — a brief, misleadingly high percentage immediately followed by a hard leftward jump moments later as the rest of a wide folder's siblings arrived in the very next report. Waiting for discovery to hold steady keeps the percentage honest without ever showing a value about to be immediately superseded by a much larger denominator; it can still legitimately dip determinate-to-indeterminate-and-back if a deeper level of subfolders is discovered later in the same walk, which is deliberate rather than a regression.

The Browser center presentation (`BrowserEmptyState`/`BrowserGridRows`/`BrowserLoadingOverlay`) represents exactly one authoritative state at a time, owned by `_browserUiGeneration`. `MainWindow.ShowBrowserLoadingState` is the single entry point into the Loading state — used by both `RunBrowserNavigationAsync` (every ordinary navigation) and `ShowBrowserRestoringState` (startup restoration) — and is what retires a completed scope's empty/failure/content presentation the instant a new navigation generation begins, before that generation's own loading, failure, or empty presentation is decided. Its absence previously let a stale `BrowserEmptyState` message remain visible (through `BrowserLoadingOverlay`'s semi-transparent background) alongside a new navigation's "Scanning folder and subfolders…" progress; hands-on testing found the same was true of `BrowserGridRows` itself — navigating A → B left A's populated media tiles faintly visible beneath the overlay while B was still loading, since the overlay's transparency was never meant to substitute for actually hiding the previous scope's content. `ShowBrowserLoadingState` now collapses `BrowserGridRows` alongside `BrowserEmptyState`; `BrowserGridModel`'s underlying tile data is untouched (only its visual presentation is collapsed), so nothing needs re-fetching once a state that should show it again is reached. `ApplyBrowserState` (the newly-accepted scope's content/empty state) and `ApplyBrowserNavigationFailure` (restoring the previous, still-loaded folder's content behind its failure message — consistent with that method's own "The previous folder remains loaded" diagnostic text) are the only two places allowed to make `BrowserGridRows`/`BrowserEmptyState` visible again, and both already run only for their own generation (the same `_browserUiGeneration` check every other post-navigation UI update already uses), so an obsolete generation's completion — success, empty, or failure — can never become visible over whatever the current generation is showing.

A further #124 stabilization pass investigated three additional reports before merge: (1) a stored recursive root's icon losing its filled state when an unrelated folder was selected, fixed as described above via `IsFilledFolderIcon`; (2) the stale-grid-during-loading issue just described; and (3) a report that turning Include Subfolders off could move tree selection away from the folder that was open and leave its governing root still configured as recursive. Investigation of (3) empirically proved both the session layer (`BrowserNavigationSession.SetIncludeSubfoldersAsync`/`ApplyIncludeSubfoldersAsync`) and `BrowserTreeModel.Synchronize` already correct — `SetIncludeSubfoldersAsync_ToggleOffSequence_PreservesTreeSelectionAndRevertsIconsAcrossSessionAndTreeLayersTogether` (`BrowserNavigationTests.cs`) exercises the full session-plus-tree-plus-icon sequence together (not each layer in isolation) and confirms the same tree node stays selected, `IsRecursiveScope` reverts correctly on both the toggled folder and its now-former governing root, and the root is actually deleted from the repository, not merely hidden from view. `BrowserRecursiveRootTests.cs` independently proves `GoverningRoots`/`DisableAsync` correct across every scenario a governing-root resolution needs — the folder itself, a direct child, a deep descendant, disjoint roots, no root, a path-segment collision (`Trip` vs `Trips`), and a remapped physical root sharing the same `RootId`. No MainWindow-layer defect was found or fixed for (3) in this pass: the toolbar click handler (`BrowserIncludeSubfoldersButton_Click`) only calls `SetIncludeSubfoldersAsync` and never touches tree selection directly. The leading hypothesis is that the previously reported symptom was substantially explained by (1) — a governing root's or an unrelated folder's icon visually flickering between filled/outline states independent of actual Catalog/selection truth reads, at a glance, like "selection moved" or "the root is still recursive" — but this is not proven with certainty and should be re-confirmed hands-on now that (1) is fixed.

A follow-up pass, after (3) was reported to still reproduce live despite that empirical proof, added `BrowserToggleOffLiveInteractionTests.cs` — two tests that drive the actual, real `MainWindow` (a real temp-directory Catalog via `LightflowStorageCoordinator.StartAsync`, real filesystem folders, a real `System.Windows.Application`/`Window`/generated `TreeView` visual tree pumped on a dedicated STA `Dispatcher`, and a real `Click` routed event on the real toolbar button) rather than any fake/model surface, specifically to close the gap between "the session/tree-model layer is proven correct in isolation" and "the live WPF interaction is proven correct end-to-end." Both pass, across two different ways of reaching the descendant (direct-path entry, and real tree-row clicks — including a real chevron-expand — through the recursive root), and neither could reproduce the reported symptom. Constructing these tests surfaced a genuinely useful methodological finding in the process: `ToggleButtonAutomationPeer.Toggle()` (`IToggleProvider`, the interface UI Automation tooling normally uses) calls `ToggleButton.OnToggle()` directly, which flips `IsChecked` but never raises the `Click` routed event at all — using it to simulate the click produced a failure that looked exactly like the reported bug (the governing root never got removed) purely because the real `BrowserIncludeSubfoldersButton_Click` handler, wired to `Click`, never ran. The tests instead set `IsChecked` and then raise `Click` explicitly, reproducing the exact order a real mouse click produces. No product-code defect was found for (3) despite this considerably more rigorous seam; see the #124 PR history for the standing hypothesis and open questions about what might still differ between this harness and the live report.

The same follow-up pass fixed a related, confirmed-live defect: the Locations tree's selected-row accent border (`ShellFocusBrush`, `App.xaml`'s `BrowserTreeItemStyle`) was keyed to `IsKeyboardFocused` — true only while that exact `TreeViewItem` literally holds keyboard focus — while the row's background fill (`ShellSelectionBrush`, `#282129`) is deliberately subtle and, alone, reads as barely distinguishable from an unselected row against this dark theme. The instant keyboard focus moved anywhere else in the window (the media grid, toolbar, search box), the current Browser location's row lost its only strongly visible "selected" cue even though it was still, correctly, the open location. The border is now also keyed to `IsSelected` (two `DataTrigger`s targeting the identical `BorderBrush`/`ShellFocusBrush` Setter — not competing, since both conditions produce the same value), so the selected treatment persists for as long as the row actually is the current location, independent of where keyboard focus sits; the `IsKeyboardFocused` trigger is kept alongside it, unremoved, for genuine keyboard-navigation accessibility feedback.

A third #124 stabilization pass, after further hands-on testing, fixed three more issues and refined the earlier hypothesis about (3) above. **Media-canvas background artifacts**: hands-on testing found faint vertical seams across the Browser media canvas visible with populated thumbnails, not only the empty state. Two contributing structural issues, fixed together rather than papered over with an opaque overlay: several layers between `BrowserGridHost`'s own opaque background (`#0D0F13`) and each tile's own card chrome — the row `ScrollViewer`, the row-virtualizing panel, and each row's own tile-`StackPanel` — had no `Background` at all, implicitly transparent in practice but never guaranteed so by anything beyond the absence of a Setter; and `UseLayoutRounding` was never set anywhere in this subtree, so adjacent same-color panels/rows positioned at fractional device-pixel offsets (this `Grid.Row` is `"*"`-sized alongside several `"Auto"` toolbar-row siblings) could render a faint anti-aliased seam between them even when their fill colors matched exactly. `BrowserGridHost` now carries `UseLayoutRounding="True"` (scoped to this subtree, deliberately not the whole Window) and every intermediate layer is explicitly `Background="Transparent"`, so `BrowserGridHost`'s own background is the one, unambiguous, authoritative paint source for the whole canvas in every presentation state. This investigation could not be visually confirmed in this environment — `RenderTargetBitmap` produces blank output here even for a trivial, `MainWindow`-independent visual (confirmed via a throwaway sanity test), consistent with the disconnected-RDP-session rendering limitation already noted elsewhere in this document — so the fix rests on structural/compositional reasoning rather than a pixel-level before/after comparison; `UiLayoutTests.BrowserGridHost_IsTheOneAuthoritativeMediaCanvasBackgroundWithEveryDescendantSurfaceLayerExplicitlyTransparent` locks in the composition invariant itself.

**First Location expansion (#281)**: expansion resolves missing Catalog identity before listing children, so a never-selected Location or descendant can open immediately. Already-materialized nodes are reused; one pending load per node coalesces rapid collapse/re-expand. Completion preserves current expansion intent and ignores detached/remapped nodes or nodes that navigation has already materialized. Unavailable locations/listings collapse back to a retryable state. No selection, Browser query, discovery reconciliation, Delete or drag/drop policy is invoked by expansion. `BrowserTreeExpansionLiveInteractionTests` exercises the actual disclosure toggle, selection independence, row input, keyboard expansion, descendant lazy loading, stable children, drop-highlight independence and persisted restoration.

**Subfolders capability**: Include Subfolders now disables itself when the selected folder definitively has zero immediate child folders and is not already effectively recursive — `BrowserTreeNode.HasSubfolders` (a `bool?`: `null` while only the lazy-load placeholder is present, otherwise a real answer) reuses the same direct-child listing `BrowserTreeModel.Synchronize` already populates from `BrowserFolderState.Entries` for whichever folder is currently open, so `MainWindow.SyncBrowserSubfoldersCapability` (called from `ApplyBrowserState`, after `Synchronize`, never from the fast `EffectiveScopeDetermined` path — so an as-yet-unknown answer never flashes the button disabled and back) never performs a filesystem probe of its own. Effective recursive mode always wins regardless of the selected folder's own child count: an inherited recursive descendant with zero children of its own must stay enabled, since turning it OFF is how its governing ancestor root gets removed (see the toggle-off behavior above) — narrowing capability by folder contents must never remove that escape hatch. A concise "No subfolders" tooltip replaces the default explanatory one only while actually disabled for that reason.

A fourth #124 stabilization pass fixed a genuine, proven root cause: a stored recursive root's icon (and every sibling under it) could permanently fail to show filled specifically when the SUBTREE containing it was the one just reached via startup restoration — reported as persisting even after disabling and re-enabling Include Subfolders on that tree. Root cause, found by re-reading `RevealBrowserTreeAncestorsAsync` line by line rather than by reproduction (three separate live-WPF lifecycle reproductions — simple subfolder root, Media-Root-is-the-root variant, and the OFF→ON persistence sequence — all passed even before this fix, meaning the race is real but narrow): that method's ancestor-materialization loop checks `generation == _browserUiGeneration` twice per ancestor (correctly, to stop wasted work once a newer navigation supersedes this one) and, in the previous revision, called `SyncBrowserTreeRecursiveIcons()` only once, after the whole loop finished. A generation change landing between one ancestor's `ApplyDirectoryListing` (which sets that node's real `RootId`/`RelativeFolder` identity — freshly materialized, `IsRecursiveScope` still at its default `false`) and the loop's end meant that ancestor's icon state was never computed for this call, and nothing downstream was guaranteed to revisit it: a later navigation elsewhere in the same recursive subtree re-syncs every node *already known* to the tree, but a node that only became known moments before this exact abort was never covered by that safety net either. This is specific to the very first visit to a subtree in a session — exactly startup restoration into a recursive descendant — because an already-visited subtree's ancestors are already materialized, making `GetUnmaterializedAncestors` return empty and this whole loop (and its race window) a no-op; every other recursive tree the user might click into during the same session, once already visited, is equally immune. The fix moves the `SyncBrowserTreeRecursiveIcons()` call to run immediately after each individual `ApplyDirectoryListing`, inside the loop, so every ancestor this method successfully materializes gets a correct icon state before any later generation check can ever skip it — satisfying the invariant that a `BrowserTreeNode`'s recursive presentation state must be derivable from the current Catalog configuration the moment it becomes materialized, never dependent on whether it happened to exist during an earlier synchronization pass. `BrowserRecursiveIconStartupRestorationLiveInteractionTests.cs`/`BrowserRecursiveIconStartupRestorationTopLevelLiveInteractionTests.cs` exercise the full startup-restoration-then-reselect-within-subtree lifecycle (including the OFF→ON governing-root-transfer sequence) end to end in both tree shapes; `BrowserTreeInteractionRegressionTests` pins the ordering (sync-inside-the-loop, not deferred to the end) directly in source.

Issue #244 confines Browser asset drag initiation to `BrowserGridRows`; the shared workspace ancestor retains drag feedback but cannot initiate tile drags from Player, Inspector, or other chrome. `SetBrowserPresentationMode` retires the tile origin and deferred single-selection gesture before switching visibility, while preserving Browser selection/query/scroll context. A new mouse-down, mouse-up (including handled releases outside the tile), grid capture loss, window deactivation, and close also retire the gesture. A consumed origin carries a generation checked after asynchronous file-source resolution and the initial adornment render, so a release or rapid presentation round trip cannot revive an old drag. Tile initiation owns no mouse capture and never releases capture belonging to Player controls. Native file/Collection payloads, drop destinations, and Player command/keyboard ownership remain unchanged.

Issue #110 turns the Browser's central content area into two mutually-exclusive presentation states — Grid (unchanged #108/#109/#124/#125 thumbnail browsing) and Player/Viewer — rather than a second host elsewhere in the shell. `BrowserPresentationMode` (`BrowserPlayerViewer.cs`) is the one field (`MainWindow._browserPresentation`) deciding which of two `Grid.Row="4"` siblings is visible: the existing `BrowserGridHost` (with its own `BrowserEmptyState`/`BrowserLoadingOverlay` overlays, all untouched) or a new `BrowserPlayerHost` `ContentControl`. The Locations tree, navigation bar, query toolbar, and application-wide status bar are outside that row entirely and stay exactly as they are while it switches — the "surrounding application shell and contextual side-panel host" #110 requires stay intact by construction, not by extra code that has to remember to preserve them. `MainWindow.SetBrowserPresentationMode` is the single place that flips both `Visibility`s together, and also re-runs `SyncBrowserStatusBarVisibility`, which now additionally hides `BrowserPresentationControls` (#125's thumbnail-size slider, Grid-only) while the Player/Viewer is showing.

Double-click, Enter, and the Browser context menu Open command enter the shared Player. Enter/Open choose the first selected asset in Browser order. Double-clicking a selected member preserves the deliberate multi-selection through its ordinary first-click selection collapse. Issue #111 defines the captured review set and return-selection behavior below.

Issue #111 captures a `PlayerReviewSet` from the already ordered Browser projection. A single-open review includes compatible video, still, and RAW results in the current folder or Collection after its existing query/filter/sort. A multi-selection includes only its compatible selected subset. Membership and order stay fixed for the open review; stable AssetId is authoritative, and each navigation resolves its current Catalog mapping. Each thumbnail binds the original notifying Browser Preview projection. There is no second query model, thumbnail cache, decoder, or neighbor predecode.

Ctrl+Left/Right, Previous/Next Asset buttons, and filmstrip selection all call `SelectReviewAssetAsync` through the same traversal path. Plain Left/Right keep frame stepping, including filmstrip focus; text entry retains ownership of its keys. Traversal never wraps. Requested selection advances synchronously, cancels the previous review/source request, and increments the host generation before path resolution. The old source pauses and releases its existing playback lease/presentation before the destination opens through `PlayerViewerHost.OpenAsync`. New videos remain paused at their own durable #133 In (source beginning when unset); no previous playhead is passed. Stale resolution, source loads, classifications, and queued playback callbacks cannot publish into a newer generation. Missing members use the existing unavailable presentation and can still be traversed past.

The compact horizontal filmstrip uses a recycling virtualized ListBox and coalesced current-item reveal. Previous/Next controls flank it. The toggle sits between timestamp and frame controls; hiding collapses the strip's layout space and exposes the count and compact navigation beside the toggle. Review membership/current item survive hiding. `WorkspaceLayoutState.PlayerFilmstripVisible` defaults true and participates in #247 capture/restore. Restoring Player reconstructs a review from the restored Browser projection/selection and current AssetId (appending the current asset if absent). The existing interrupted-session position is restored only for that current source; subsequent traversal follows paused-at-In. No per-asset playhead history or serialized duplicate review set is introduced. #199 fullscreen collapses all filmstrip chrome regardless of this preference and remains media-only. See `docs/performance/player-111.md` for coverage and acceptance evidence.

Reuse of #53's playback engine is structural, not incidental: `MediaPlaybackLeaseSession` (`MediaPlaybackLeaseSession.cs`) is the one lease wrapper around the app-wide `MediaPlaybackCoordinator` (`App.Playback`) both `TrimEditorPlayback` (which derives from it to add trim-boundary seeking) and `PlayerViewerHost` (which uses it directly — Browser review has no In/Out concept to add) now share, replacing what would otherwise have been a second, near-identical copy of the same acquire/open/dispose mechanics. `PlayerViewerHost` (`PlayerViewerHost.xaml`/`.xaml.cs`) consumes it exactly as `TrimEditorWindow` consumes `TrimEditorPlayback`: acquire the lease, embed a fresh `MediaPlaybackView` over the returned `IMediaPlaybackService`, wire Play/Pause/seek/Previous-Frame/Next-Frame to that same service, release the lease on close. No second decode path, backend, or coordinator is created anywhere in this feature; opening a video always goes through `App.Playback`, the one global playback session the rest of the application already shares. Still images bypass playback entirely — `PlayerViewerHost.DecodeImage` reads the source directly via WIC (`BitmapDecoder`/`BitmapFrame`), reusing `WicImageThumbnailRenderer.ReadOrientation`/`ApplyOrientation` (both widened from `private` to `internal` for exactly this reuse) so EXIF-rotated images display correctly without a second orientation implementation. Unlike the ≤512px cached Preview thumbnail, this is a full-resolution decode of the original file — the Browser has no existing "displayable full-size bitmap" service to reuse, since #70's Preview pipeline was never meant to serve that purpose — done on a background thread (`Task.Run`) with the resulting `BitmapSource` frozen before crossing back to the UI thread, so a large source file cannot block the WPF thread even though #53's own UI-thread guarantees are specific to video.

The single-lease architecture means `PlayerViewerHost` must cope with losing ownership without warning: `MediaPlaybackCoordinator.AcquireAsync` forcibly closes the previous owner's source the instant a different owner acquires (e.g. opening `TrimEditorWindow` on an unrelated file while a Browser video is still open). `PlayerViewerHost.ReleaseCurrentAsync` always unsubscribes `StateChanged` before its own intentional close, so an `Empty` snapshot arriving while `_service` is still assigned can only be that external takeover — `HandleStateChanged` treats it as such, closing its own stale reference and raising `BackRequested` so the Browser returns to Grid rather than showing enabled transport controls over a source that no longer exists (`PlayerViewerHostLeaseTests` proves this against a fake backend). Switching to another workspace tab is deliberately handled differently from losing the lease outright: `MainTabs_SelectionChanged` pauses (not closes) an actively playing video via `PlayerViewerHost.PauseIfPlayingAsync` when the Browser tab stops being visible, since #110's context-preservation requirement extends to tab switches too — the open asset and its position are exactly as left, just no longer producing background audio in a hidden tab.

`PlayerViewerHost` takes only a `MediaPlaybackCoordinator` and, per open, a host-agnostic `PlayerViewerAsset` (`BrowserPlayerViewer.cs`: `RootId`/`RelativePath`/`Key`/`Name`/`MediaPresentationKind`) plus a `MediaPathResolution` — nothing from `MainWindow` or Browser-specific types like `BrowserGridTile` ever crosses into it. `MainWindow.OpenBrowserPlayerViewerAsync` resolves a tile's stable `RootId`+`RelativePath` identity to a physical path through the same `IMediaRootService.ResolveAsync` every other Catalog-identity consumer already uses (no second resolution mechanism), builds the host-agnostic asset, and only then calls `PlayerViewerHost.OpenAsync` — this is the seam #112 is expected to reuse: a future floating-window host embeds the identical `PlayerViewerHost` and only needs its own equivalent of that one call site, never a reimplementation of playback wiring, transport controls, or keyboard handling. A resolution failure (offline root, missing file) does not keep the Browser on Grid — the Player/Viewer still opens and shows the resolution's own diagnostic with Back/Esc available, since a reusable component's own consumers (a future floating window included) each need graceful-failure presentation regardless of which host embeds it, and centralizing it once here is simpler than every host reimplementing the same fallback.

Opening the Player retains the Browser scope, query, sort, tiles, selection snapshot, and scroll position. Returning from a selected-subset review restores the opening multi-selection. Returning after traversal of a single-open result set selects the current asset and reveals its Browser row; without traversal, the opening selection/scroll remain. A genuine Browser scope change returns to Grid through the existing source teardown.

Keyboard handling is owned entirely by `PlayerViewerHost` itself (a single `PreviewKeyDown` handler), not the host window, so a future floating-window host inherits identical shortcuts for free: `Esc` and a visible Back button both raise `BackRequested` (`MainWindow` maps this to returning to Grid); `Space` toggles Play/Pause once the control has focus; and Left/Right request decoded-frame backward/forward steps through the shared service unless a text-entry control or slider owns the arrow key. `FrameStepQueue` bounds and coalesces input while the service serializes native work. Flyleaf's `ShowFrameNext()` synchronously updates `CurTime` before returning, or leaves it unchanged at the end boundary, so the backend returns that authoritative result directly rather than waiting for an event that cannot fire. Backward reconstruction remains bounded and publishes only its final settled predecessor.

### Application services

Application-level services coordinate planning and execution. Current examples include:

- `EncodingJobPlanner`
- `OutputDestinationPlanner`
- `EncodingPathPlanner`
- `ExistingOutputPolicy`
- shared job execution and progress types

Planning is separate from execution. Planners may inspect files and metadata, but they do not create outputs or start processing engines.

### Shared job model

The shared model lives in `JobModel.cs` and `JobExecution.cs`. It owns lifecycle concepts rather than media-engine details.

```text
User request
    ↓
JobDefinition<TOptions>
    ↓
Planning and validation
    ↓
JobPlan<TOptions>
    ↓
JobExecution<TOptions, TResult>
    ↓
Per-item JobItemResult<TResult>
    ↓
JobResult<TResult>
```

#### Durable concepts

These types contain data only and are suitable for later capability-specific serialization:

- `JobDefinition<TOptions>`: stable job ID, capability ID, creation time, typed options, and ordered item definitions.
- `JobItemDefinition`: stable item ID, source identity, optional source size, and optional media range.
- `JobPlan<TOptions>`: planned time, ordered item plans, output paths, validation issues, skip decisions, and work unit.
- `JobItemResult<TResult>` and `JobResult<TResult>`: terminal state, outputs, warnings, errors, typed capability result data, timestamps, and aggregate counts.

Definitions and results never contain WPF controls, delegates, cancellation sources, or process handles. Persistent history in Issue #35 can store capability-specific definitions and results without serializing runtime machinery.

### Persistent job history

Completed Encoding executions are recorded in the local, human-readable `job-history.json` beside settings and state. A schema-versioned document holds up to the 100 newest records in reverse completion order. Each record stores the shared durable typed definition and plan together with the terminal typed `JobResult<EncodingItemResult>`; it therefore preserves job identity and timing, Encoding options, ordered source identities, planned outputs, requested and resolved media ranges, effective durations, per-item states, warnings, errors, and aggregate summary counts. Runtime `JobExecution`, cancellation, process, playback, and presentation objects are never serialized.

### Storage locations and Catalog persistence

All per-user persistence defaults now resolve through the Lightflow-owned `ILightflowStorageLocations` boundary. `LightflowStorageLocations` provides the application-data root; current settings, state, trim history, job history, output-identity, and log paths; and separated Catalog, Catalog backup, Previews, and temporary-workspace locations. `CatalogDirectory` names the durable directory/relocation unit; `CatalogDatabasePath` names the actual `LightflowCatalog.db` file. Resolution is side-effect free. Catalog and Previews accept independent absolute-directory overrides for the protected configuration/migration workflow in #79; feature code must not construct these paths directly.

The durable Catalog architecture is defined by [ADR 0001](decisions/0001-lightflow-catalog-persistence.md). The central invariant is that Catalog identity and user-authored knowledge are precious, while Previews and temporary data are fully rebuildable/disposable. The local, single-process SQLite Catalog uses a pinned `Microsoft.Data.Sqlite` provider, explicit schema migrations, transactional writes, foreign keys, WAL plus Catalog-only `synchronous=FULL`, bounded lock waits, integrity checks, a SQLite-aware backup seam, and no silent fallback or empty-Catalog recreation when configured storage is unavailable or corrupt. Direct concurrent access to a live Catalog on network storage is unsupported; network backup/export destinations are a separate future concern.

`CatalogDatabaseService` now owns the first production Catalog lifecycle. Callers must choose either `CreateNewAsync` (explicit first-Catalog authority) or `OpenExistingAsync`; a missing file during ordinary open is never creation authority. Results distinguish creation/reopen, existing or missing Catalogs, unavailable or unreadable storage, corruption, foreign application identity, unsupported future schemas, and migration/backup failures. Catalog creation and open use `ILightflowStorageLocations.CatalogDatabasePath`, so #79 can supply a protected custom location later without moving path policy into the database layer.

SQLite remains behind Lightflow-owned lifecycle, session, identity, result, and backup-seam contracts. `CatalogSqliteConnectionFactory` opens pooled connections per operation and verifies `foreign_keys=ON`, WAL, Catalog-only `synchronous=FULL`, and a 5,000 ms busy timeout on every connection. Sessions retain no open database handle; disposal clears provider pools so #79 relocation and #83 restore can quiesce the file. SQLite commands, connections, readers, exceptions, and migration SQL remain internal to the database implementation rather than WPF or feature models.

Issue #145 establishes the folder-backed LUT resource foundation refined by #146 into two ordinary collection-root preferences: `Camera LUT Folder` and `Creative LUT Folder`. Each stage also has an `Include subfolders` preference that defaults Off, including when older settings omit it. Off inspects only files directly in the configured root; On uses bounded, cancellation-aware recursion and skips nested reparse-point files/directories to avoid traversal loops or escaping the selected tree. The filesystem remains the user's file-management surface. Camera presentation resolves only the Camera root and Creative presentation only the Creative root. The existing manual Encoding picker consumes the validated union of both published stage snapshots, de-duplicated by stable `LutId`; it does not create a third library. A legacy single `LutFolder` setting migrates both folder preferences to that path but does not enable recursion. The supported contract is UTF-8 3D `.cube` content with one `LUT_3D_SIZE` declaration, optional `TITLE`/`DOMAIN_MIN`/`DOMAIN_MAX`, finite RGB rows, exact declared row count, and a 16 MB limit; 1D and combined 1D+3D files are skipped because the established Encoding path uses FFmpeg's `lut3d` filter. Validation feedback stays human-readable and does not expose hashes, dimensions, or internal IDs in Settings.

`ApplicationLutLibraryCache` is the single authoritative runtime view of those roots. Application startup begins
both stage scans in the background; each published result updates consumers independently. A saved root or recursion
preference change cancels any stale scan and refreshes only that stage. Player Color,
Catalog assignment availability/path resolution, selectors, and Encoding's combined view consume immutable cached
snapshots and in-memory `LutId` lookups. They never initiate filesystem discovery. Consequently normal Player opens
perform zero LUT tree scans after startup, regardless of how many assets are opened. Filesystem changes are observed
only at startup, explicit refresh, or a saved root change; recursive watchers are intentionally outside #146.
Player media open and presentation publication never await this initialization: if discovery is still active, the
Player opens normally and a generation-guarded continuation publishes Color when the snapshots become available.
Catalog assignment reads, selector construction, runtime LUT preparation, and GPU-pipeline updates likewise remain
outside the playback-open critical path. Parsed `CubeLutData` is cached once per stable `LutId` across assets and
Player opens; a stage refresh retains entries whose content identity remains in either stage and removes only runtime
entries no longer present in the published Camera/Creative union. The runtime cache is therefore identity-bounded,
not path-keyed, and moves or duplicate content do not create redundant parsed payloads. It is also LRU-bounded to
16 parsed identities and a 256 MiB target (while retaining the currently requested entry), avoiding unbounded growth.

`MediaAssetColor` is the single durable per-asset Color intent. Camera and Creative `LutId` assignments are the
current editable state: either assignment means active; no assignments means Original. The schema-version-6
`ColorEnabled` column is retained temporarily for database compatibility, but reads ignore it as product truth and
stage writes normalize it to assignment presence (deleting an all-default row). This safely interprets legacy
Off-with-LUT rows as active and legacy On-with-no-LUT rows as Original without migration churn. Player selectors
read/write assignments asynchronously without initiating LUT discovery; hold-C remains presentation-only.

Catalog `LutResources` stores deterministic Lightflow identity derived from validated content plus content-hash metadata, not LUT payloads or an independently user-managed registry (the migration from the pre-correction schema preserves any IDs already referenced by assignments). Folder refresh hashes each valid file and reconciles it by content: renaming a file preserves its `LutId`; changing content in place creates a new resource identity; equal content across either folder collapses to one semantic LUT; equal display names with different content remain distinct and receive ordinary numeric disambiguation where combined. A Camera/Creative assignment continues to reference its original `LutId` and content hash, but availability is checked only in its stage's configured folder. Changing one folder therefore cannot disturb a valid assignment in the other. Engines resolve the freshly validated stage folder file rather than a Catalog blob or transient external-path assignment.

`MediaAssetColor` stores precious per-asset Color intent against stable `AssetId` as typed optional Camera/technical then Creative LUT references. `IAssetColorStore` provides single-stage and transactional bulk assignment mutation without source-media changes; clearing one stage preserves the other, and clearing both returns to Original. `AssetColorIntent.ColorEnabled` is a compatibility-named derived projection of `HasColor`, leaving one extension point for future native controls to participate in the same any-non-default rule. `AssetColorIntent.OrderedPipeline` is the engine-neutral Camera → Creative order later Player, Browser, and Encoding work consume. `ColorIdentity` hashes the versioned derived state, ordered LUT IDs, and immutable content hashes, so a presentation-affecting change alters visual identity while LUT renames and unrelated Catalog metadata do not. Rendered derivatives remain rebuildable Preview data and are intentionally not produced or invalidated here.

Self-contained packaging runs the published executable in a non-UI `--verify-catalog-runtime` mode. That smoke check creates, closes, reopens, and removes an isolated temporary Catalog and also persists/reopens a Preview record through the production services, proving that the locked managed provider and embedded native `e_sqlite3` library load from the actual packaged executable rather than merely compiling on the build machine.

Schema version 1 contains only `CatalogInfo`, append-only `SchemaMigrations`, `MediaRoots`, `MediaRootMappings`, and `MediaAssets`. Stable GUID strings are relational identity. Assets use a logical RootId plus a forward-slash relative path and a separately normalized lookup key; absolute filesystem mappings live only in the machine/root mapping table. Size, UTC last-write ticks, optional versioned source fingerprint, source/root availability status, and fixed UTC ISO-8601 timestamps establish the durable patterns consumed by #81 and #82. Foreign keys, root/path and root/machine uniqueness, status/path checks, and expected lookup indexes are database-enforced. Ratings, labels, collections, derived metadata, and Preview data are intentionally absent.

`PRAGMA user_version` is authoritative. Migrations are contiguous, ordered, forward-only, and run one version per explicit transaction; successful versions append a diagnostic ledger row inside the same transaction. Version 1 establishes both the SQLite header application ID and the `CatalogInfo` identity row in its transaction. New databases traverse the version-zero migration chain. Existing older Catalogs first receive a full integrity check and must pass the provider-neutral `ICatalogMigrationBackup` seam before any migration starts. `SqliteCatalogRecoveryService` now fills that seam with a validated SQLite online backup; a failed backup blocks migration. Ordinary open validates SQLite readability, the header-level Lightflow application ID, supported schema, migration ledger and Catalog identity row through read-only preflight before applying mutable runtime policy. Global `quick_check` is conditional under the accepted [clean-startup contract](performance/startup-340.md): eligible clean current-schema starts use bounded readiness; uncertain, interrupted, migration, restore and anomaly paths retain deep validation. Non-SQLite input is classified as unreadable, while a failed SQLite integrity check is classified as corruption; both preserve the original file and never trigger replacement creation.

#79 owns location persistence, destination validation, relocation, atomic configuration switching, and storage UI. #81 owns Media Root behavior and relative-path normalization APIs. #82 owns Asset repositories, fingerprint calculation, and source-observation semantics. #83 adds the recovery lifecycle described below.

#78 introduced the path/configuration contracts and #80 adds the database lifecycle and foundational schema. Neither exposes location UI, performs relocation, or starts Catalog-dependent product features; those responsibilities remain with #79 and #81–#83.

History deserialization dispatches by schema version and capability. The initial schema accepts the typed `video.encode` payload; future capabilities add explicit typed record adapters rather than generic property bags. A missing, malformed, inaccessible, or unsupported document produces an empty History view, while malformed individual records are skipped. Writes serialize to a same-directory temporary file and replace the destination, with temporary cleanup remaining best-effort.

The History page presents summaries and detailed per-item outcomes. **Review & Rerun** never executes work: it revalidates each original source against its recorded path, size, and last-write timestamp, restores only unchanged sources and their normalized ranges, restores Encoding choices, uses the historic resolved output root as an explicit destination, and returns to Batch Encode for normal validation and user review. Missing or changed sources remain excluded and are reported. Historic output success and identity are never treated as current validity.

#### Runtime concepts

- `JobExecution<TOptions, TResult>` tracks item state, aggregate state, progress, start time, and result construction.
- `JobItemExecution<TResult>` enforces allowed state transitions and supports retrying failed or cancelled work.
- `JobCancellation` owns the cooperative cancellation token used by application and adapter code.
- `SequentialJobRunner` remains available for simple one-at-a-time capabilities. `JobRuntime<TOptions,TData>` is the application-level, WPF-free operational runtime for live Jobs. It consumes an already immutable `JobPlan`, publishes typed job/per-item snapshots to observers, and owns only transient worker gates, cancellation, clocks, and callbacks.

#### Live Jobs runtime and recovery (retained batch compatibility)

Jobs deliberately have three layers. `JobDefinition`/`JobPlan` contain immutable, persistable materialized intent (including ordered item IDs, source identity, ranges, assigned Camera/Creative Color, planned output paths, and the file-level parallelism value). `JobRuntimeCheckpoint` contains versioned recoverable operational state. `JobRuntime` contains transient machinery and is never serialized. WPF, FFmpeg `Process` objects, cancellation sources, semaphores, observers, and callbacks do not cross those boundaries.

Export adds an explicit policy/materialization boundary. Job-global `EncodingJobOptions` may carry user policy, while each item stores `MaterializedExportSettings`: resolved supported video codec/container, source cadence/dimension traits, typed source-audio preference plus deterministic AAC fallback, and the final content-addressed Camera → Creative pipeline. Planning never chooses one representative file for a heterogeneous batch. FFmpeg consumes only the resolved item settings, and the complete record participates in output identity and serialized History/runtime recovery. The optional item field preserves compatibility with older JSON, which is interpreted through an isolated legacy adapter and is never re-probed merely to reinterpret an old Same-as-Source choice.

Encoder availability is also typed rather than Boolean. NVIDIA NVENC is implemented only when both H.264 and HEVC one-frame execution probes succeed against the selected packaged FFmpeg and current machine/driver; a service caches that initialization result. CPU, AMD AMF, and Intel Quick Sync remain explicit `NotImplemented` capabilities rather than misleading enabled choices.

File concurrency is bounded from 1 through 8, with 2 as the initial default; 1 preserves sequential behavior. Workers receive preplanned items and cannot derive names or read mutable Browser/Player configuration. Results and snapshots retain plan order regardless of completion order. Per-item progress is isolated and aggregate progress uses the existing work weights, is monotonic for a fixed plan, and counts completed work permanently. ETA is derived only after observed active throughput exists and is unavailable while pausing/paused or when work is indeterminate.

Pause uses **drain-and-pause** semantics. A pause request immediately closes the launch gate, reports `Pausing` while existing file exports finish, and reports `Paused` only after they drain. Drain time is active execution time; the active clock stops only on entry to fully `Paused`, excludes the fully paused interval, and resumes with the same accumulated throughput history. Resume reopens the gate for the same materialized waiting items. Lightflow does not use native process suspension for live Jobs: suspending several FFmpeg processes while redirected progress/error pipes and cancellation are active is not a reliable process-tree contract. Cancellation closes the launch gate, terminally cancels waiting items, and reports `Cancelling` only while active executors/process trees are cooperatively terminating; it becomes terminal `Cancelled` after all workers exit. Encoding adapters remain responsible for killing their child process trees and cleaning `.lightflow` partials.

`jobs-runtime.json` is a separate atomic, schema-versioned operational checkpoint from `job-history.json`. Checkpoints are serialized in observed lifecycle order whenever the job state changes, any per-item state changes (including entry to Running or any terminal result), the final completion timestamp appears, or aggregate progress crosses a coarse integer-percent boundary; arbitrary fractional progress callbacks inside the same bucket do not write. This guarantees a later parallel worker transition cannot be overwritten by an older checkpoint and terminal warnings, errors, and typed result data are durable with the item state. On restart, completed items remain completed and waiting or explicitly paused work retains that disposition after materialized sources, outputs, identities, and LUT resources are revalidated. An item recorded Running is never inferred complete from output existence and is surfaced as `NeedsAttention`; stale or unavailable materialized resources do the same. Retained batch recovery requires explicit review; the delivered #170/#171 surfaces expose modern per-file recovery through the scheduler below. Shutdown cancels/drains runtime executors, which in turn terminate FFmpeg process trees and persist truthful unfinished state before process exit.

Jobs and History remain distinct. Jobs represent current/recent operational state and may be cleared without changing History. History receives one final typed result, not a record per runtime transition, and remains the durable provenance and Review & Rerun surface. The delivered #170 compact surface and #171 workspace project runtime/scheduler snapshots; they do not inspect FFmpeg processes or own scheduling. Modern per-file Export follows the scheduler section below.

Runtime objects are transient and are not part of persisted job definitions.

#### State vocabulary

Job and item states use one vocabulary:

- `Planned`
- `Queued`
- `Running`
- `Completed`
- `CompletedWithWarnings`
- `Skipped`
- `Cancelled`
- `Failed`

Items transition explicitly. Failed and cancelled items may return to `Queued` for retry. Aggregate job state is derived from item states; failures take precedence over cancellation, cancellation over warnings, and warnings over clean completion. Result summaries retain every per-item count so mixed outcomes are not hidden by the aggregate state.

#### Progress semantics

Each plan selects a meaningful `JobWorkUnit`:

- `Items`
- `Bytes`
- `MediaDuration`

Items carry a determinate or indeterminate `JobWorkEstimate`. Aggregate progress weights each item by that estimate rather than assuming equal file counts. Encoding uses effective media duration when all durations are known and falls back to item weighting when they are not. Other capabilities can choose bytes or item counts without changing the lifecycle.

`MediaRange` represents normalized displayed source duration and optional In/Out timestamps. Encoding resolves an applied range before planning: the UI Out timestamp is the last included decoded frame, so FFprobe supplies the following decoded presentation timestamp as the exclusive processing boundary. The resulting `ResolvedMediaRange` carries the source start timestamp, absolute filter boundaries, and authoritative effective duration. Job work estimates, per-file progress, overall weighted progress, ETA, logs, and results use that resolved duration.

#### Cancellation semantics

Cancellation has three guarantees:

1. Stop scheduling new items.
2. Signal active work cooperatively through `CancellationToken`.
3. Preserve completed, warned, skipped, and failed results while classifying unfinished items as cancelled.

The Encoding adapter also terminates an active FFmpeg process when the user requests immediate cancellation. Process termination is an adapter concern; the shared job model does not know FFmpeg or command-line syntax.

### Capability modules

Each capability owns typed options, planning rules, command requests, and typed result data. The shared framework does not use a generic property bag.

Encoding currently supplies:

- `EncodingJobOptions`
- `EncodingSource`
- `EncodingItemResult`
- `EncodingJobPlanner`

`EncodingJobPlanner` produces deterministic item ordering, output paths, collision errors, existing-output skip decisions, media-range validation, and work estimates before execution. The Encoding page consumes the plan while preserving LUT/No-LUT behavior, resolution and frame-rate filters, codec settings, salvage/video-only modes, logging, pause, close-after-current, and cancellation.

#### Encoding output lifecycle

The planner exposes only the intended final media path and remains side-effect free. Runtime execution creates an `EncodingOutputLifecycle` for each item. The lifecycle derives one exact, same-directory application-owned partial path by appending `.lightflow` to the complete final filename: for example, `clip.mp4.lightflow`, `clip.mov.lightflow`, or `clip.mkv.lightflow`.

Modern Export snapshots one typed `ExportDestination` in the immutable Encoding definition. `SpecificFolder` resolves every item directly against the selected directory; `SameFolderAsOriginal` resolves each item against its own source directory. An optional single-segment subfolder is appended to either base. Source-relative hierarchy and Collection membership never participate in modern Export destination resolution. The planner materializes each complete output path before queue admission, so Jobs, retries, and History retain the accepted paths; duplicate flattened names remain blocking preflight collisions. Older persisted definitions without this optional destination snapshot continue through the legacy Batch Encode path fields.

Immediately before an item starts, runtime hygiene removes only that exact sibling partial path. A locked or otherwise undeletable stale partial blocks the item instead of allowing FFmpeg to overwrite or mingle with it. Lightflow does not scan arbitrary folders or delete files based on a generic substring. Broader startup cleanup remains deferred; exact item-scoped ownership applies even when modern Jobs run concurrently.

FFmpeg writes directly to the sibling partial in the final destination directory. Because `.lightflow` is deliberately the terminal extension, `FfmpegCommandBuilder` explicitly selects the output muxer from the typed `OutputContainer` (`mp4`, `mov`, or `matroska`) instead of relying on filename inference. At this same typed encode/mux boundary, HEVC-in-MP4 selects the Apple-compatible `hvc1` sample entry and disables synthesis of an inherited `tmcd` track; H.264 and non-MP4 outputs retain their existing behavior. FFprobe validates the partial artifact. Only a successful encode and successful validation permit finalization:

```text
planned final path
    -> exact sibling .lightflow path
    -> stale-partial hygiene
    -> FFmpeg with explicit muxer
    -> FFprobe validation of partial
    -> same-directory move or atomic replacement
    -> output identity + successful job result/history
```

For a new output, finalization is a same-directory filesystem move. When overwrite is enabled and a final output already exists, `File.Replace` atomically replaces it on the supported Windows filesystem; the old valid file is never deleted before the replacement is completely encoded and validated. A finalization failure leaves the item failed and the prior final intact. Cancellation, FFmpeg failure, or validation failure never promotes the partial. Cleanup is best-effort so a locked artifact remains visibly incomplete under its `.lightflow` name and is reported in the activity log.

Resume and existing-output decisions inspect only the planned final path. Successful output identity is saved only after finalization. Failed attempts clear identity only when no pre-existing final remains; identity for an untouched prior valid output is preserved. Job history continues to describe the planned final path, while diagnostics may identify a retained partial when cleanup fails.

The Tools-tab Inspect, Verify, Rewrap, Proxy, and Contact Sheet commands intentionally remain on their legacy one-off process path. They can migrate later by adding typed capability options/results and using the same planning and execution contracts. Issue #34 does not force unrelated tools through a premature abstraction.

### Media adapters

FFmpeg and FFprobe remain external-engine adapters:

- `FfmpegCommandBuilder` creates command arguments from typed Encoding choices.
- `FfmpegProgressParser` translates FFmpeg progress records.
- `MainWindow` currently hosts process execution and detailed logging.
- `DependencyHealthCheck` independently probes installed/bundled executables and encoders.

The job model never contains FFmpeg arguments. This boundary permits future jobs such as bulk rename, copy verification, metadata operations, image processing, and workflow coordination.

### Interactive video playback

Interactive playback is a separate application service, not a shared batch Job. The subsystem consists of Lightflow-owned contracts in `MediaPlayback.cs`, lifecycle and latest-request coordination in `MediaPlaybackService`, global ownership in `MediaPlaybackCoordinator`, and an internal `FlyleafPlaybackBackend`. Flyleaf types do not appear in application-facing playback state, timestamps, frames, errors, stream information, browser/trim contracts, or the shared Job model.

Issue #135 evaluated stabilizing Flyleaf, replacing only its audio path, and replacing the complete backend. A full replacement was rejected because the current video side already proves VFR decoded timestamps, accurate forward inspection, bounded reverse reconstruction, hardware/software decode fallback, full-resolution capture, WPF presentation, and self-contained packaging. Flyleaf 3.11.3 changes only video draining relative to 3.11.2 and contains no audio-path fix. Direct source-level diagnostics also reproduced two independent Flyleaf audio failure modes: endpoint discovery can permanently disable its process-wide audio engine, and sources can decode to EOS without submitting an audio sample. Carrying a private Flyleaf fork for those internals would create more upgrade and maintenance risk than replacing only audio.

The selected partial replacement keeps Flyleaf as the video renderer, clock, and decoded-PTS authority. `FfmpegAudioPlayback` uses the already-bundled playback `ffmpeg.exe` to decode only the selected embedded audio stream and feeds bounded PCM to NAudio/WaveOut. This remains one shared backend below both Trim and Player; it is not a Browser-specific engine.

```text
Player or trim surface
        ↓
IMediaPlaybackService + MediaPlaybackView
        ↓
MediaPlaybackService (Lightflow state and cancellation)
        ↓
IMediaPlaybackBackend
        ↓
FlyleafPlaybackBackend
        ↓
Flyleaf 3.11.8-lightflow.1 + FFmpeg 9 shared libraries + Direct3D 11 + NAudio/WaveOut
```

#### Ownership and source lifecycle

`MediaPlaybackCoordinator` owns one playback service and transfers an explicit lease between consumers. A new owner closes the previous source before receiving the service, preventing independent audible preview engines. The service assigns a lifetime token to each loaded source and a monotonically increasing operation generation to every source-specific action. Replacement or close invalidates the old source token immediately, before waiting for the serialized backend gate. Seek, play, pause, stepping, and extraction all participate in that gate and generation model. Only the current generation may publish state or frame notifications. Frame extraction suppresses its internal seek/restore frames and never restores position or playback after its source token is invalidated. Source replacement disposes the prior Flyleaf player, decoder contexts, audio voices, renderer attachment, event subscriptions, and pending cancellation state before publishing the new paused source.

Sources open asynchronously and settle on the first decoded frame while paused. `MediaPlaybackOpenMetrics` records source/probe/decoder open, first-frame settle, and total backend time for diagnostics without prescribing a machine-specific latency threshold. Play, pause, seek, frame-step, close, failure recovery, and extraction remain off the WPF UI thread except for the small renderer/host operations that WPF requires on its dispatcher. Video queues remain Flyleaf-owned; the audio companion caps decoded PCM at one second and throttles production above 500 ms, so it cannot become an unbounded second queue.

#### Timestamp semantics

`MediaPresentationTimestamp.Position` is the decoded/displayed frame timestamp exposed by Flyleaf in .NET ticks after Flyleaf converts FFmpeg's `best_effort_timestamp`. It is not an estimated frame number. `MediaPlaybackSourceInfo.StartTimestamp` records the stream start offset exposed by the backend. Consumers use the displayed timestamp for frame selection and later translate it with source-start metadata when constructing source ranges.

For VFR input, forward stepping advances through decoded frames and publishes each frame's actual timestamp. Flyleaf's built-in backward-step fallback converts time through nominal frame duration and is therefore deliberately not used. Lightflow reconstructs a backward step by seeking to an earlier point, decoding forward through actual presentation timestamps, and settling on the immediate predecessor. `MediaPlaybackService` suppresses backend frame notifications for the whole step and publishes only that settled result, preventing the Player timeline from exposing the internal seek/forward walk. If an exact predecessor cannot be established, the operation fails rather than returning an estimated boundary. Integration tests generate genuine VFR media and compare forward, backward, seek, and extraction results with FFprobe frame timestamps.

Flyleaf accepts millisecond seek targets, so arbitrary seek requests are target approximations; the timestamp returned after seek is always the actual frame Flyleaf displayed, not the requested value. Trim and working-range consumers store the returned displayed timestamp. Sources with missing timestamps may cause FFmpeg/Flyleaf to synthesize timestamps; such values are reported as decoded presentation timing but should be diagnosed before they are used as edit boundaries.

#### Seeking and frame extraction

Interactive seeks use latest-request-wins cancellation. Flyleaf also coalesces its internal paused seek stack. Seeking preserves whether Lightflow was paused or playing, and only the settled decoded timestamp is published. Backward stepping uses a bounded expanding search window and a bounded forward decode count.

The #111 seek refinement opts into `SeekAccurateFromKeyframe` in the pinned package: seek backward at the target, decode to the existing accurate-frame tolerance, and retry the legacy three-second preroll if the frame is missing or overshoots. The same decoder and native seek lock own both attempts. The service publishes the settled decoded timestamp before awaiting audio restart, remaining in Seeking until resume completes. Slow stop/native-seek/audio-restart stages are recorded in the Activity Log for diagnosis; no frame-number approximation or extra playback engine is introduced.

`GetFrameAsync` returns `MediaDecodedFrame`, a Lightflow-owned BGRA pixel buffer with dimensions, stride, and actual displayed timestamp. It uses the same decoder and color-conversion path as playback. A small off-screen renderer is created only when extraction is requested without an attached preview surface; it is released with the backend. No thumbnail cache, filmstrip, or browser is implemented.

#### Video and audio behavior

Flyleaf owns the authoritative video clock, decoded timestamps, video queue, and Direct3D 11 presentation. Its audio decoder/output is disabled. On Play, the shared backend starts bundled FFmpeg at Flyleaf's settled position, maps the first embedded audio stream deterministically, decodes audio only to 48 kHz stereo PCM, primes a bounded buffer, starts NAudio/WaveOut, and then starts video. Pause, seek, step, source replacement, lease transfer, close, and disposal stop the audio process/output; a resumed seek restarts both from the settled decoded video timestamp. Volume and mute are applied at the managed output and persist across sources. Frame stepping never starts audio. If Windows output cannot initialize, the service records a nonfatal `AudioUnavailable` diagnostic and keeps video inspection usable.

Hardware video decoding is requested automatically. Flyleaf falls back to software decoding when the source or device cannot use hardware acceleration; the application contract reports which path actually opened. Playback correctness does not depend on a GPU vendor. The current Flyleaf renderer supports HDR-to-SDR processing, but Issue #53 does not add display calibration, HDR output signaling, or user controls. The audio companion intentionally normalizes supported layouts to stereo; advanced routing remains out of scope.

Issue #153 adds a narrow generic GPU post-process seam to the renderer. An optional runtime-only factory creates one synchronous processor per D3D11 device lifetime. When configured, both FlyleafVP and D3D11VP convert into a reusable BGRA render-target/shader-resource intermediate, then the processor writes the final live or snapshot target before Direct2D and subtitle overlays. Calls run under Flyleaf's render lock; borrowed context/views cannot be retained, and the processor cannot present, flush, dispose renderer-owned resources, or block. Exceptions fail open through an unprocessed GPU copy. Device reset disposes the processor and intermediate surfaces before the context/device and recreates them afterward. `Player.RequestRender()` invalidates the retained frame while paused. With no factory configured, the original direct-to-target path is preserved without an intermediate or extra pass. This seam contains no Lightflow Color, LUT, or assignment concepts; delivered #146 consumes it through the Lightflow playback adapter.

#### Packaging and licensing

Encoding continues to invoke the existing pinned LGPL FFmpeg and FFprobe command-line executables. Playback uses FlyleafLib 3.11.8-lightflow.1, Flyleaf.FFmpeg.Bindings 9.0.0, NAudio 2.3.0, and the pinned BtbN FFmpeg 9 `lgpl-shared` archive. The Flyleaf package is restored from the repository-local NuGet source, and `dependencies/flyleaf.json` pins its SHA-256, published fork commit, upstream v3.11.8 base commit, and LGPL license. `scripts/Build-FlyleafPackage.ps1` checks out that pinned commit and verifies a reproducible package build without packaging-time source mutation. The fork includes the accurate-keyframe seek fallback. HDR analysis restores the caller-selected render target and viewport; post-process cleanup restores the upstream ICC texture at t4. Conversion, source ICC and tone mapping precede the Lightflow LUT processor and overlays. The same playback `ffmpeg.exe` already staged beside the shared libraries supplies audio-only decode; no new native codec payload or system codec requirement is introduced. The archive SHA-256, exact source revision, build-project URL, variant, and versions are recorded in `dependencies/ffmpeg-playback.json` and copied into release artifacts. GPL and nonfree BtbN variants are rejected by the dependency-preparation script.

Installer and portable staging place playback DLLs and the audio-decoding executable under `playback/ffmpeg/bin`, with the package manifest, corresponding-source/build links, and upstream license files alongside them. NAudio is managed-only and is included by normal self-contained publish. Managed package versions and their transitive graph are locked by NuGet lock files. `THIRD-PARTY-NOTICES.md` documents Flyleaf, its bindings, FFmpeg, NAudio, Vortice, and SharpGen obligations.

The Inno Setup distribution is always a per-machine installation under `{autopf}\Lightflow Studio` and therefore requests standard UAC elevation. Its stable AppId preserves normal per-machine upgrade/reinstall behavior. Before installation, it detects the older same-AppId registration in the current user's uninstall registry and invokes that legacy per-user uninstaller; failure is explicit rather than leaving an ambiguous duplicate registration. Installer/uninstaller operations own only packaged application files and shortcuts. Lightflow's Catalog, Previews, settings, histories, caches, and logs continue to resolve through `LightflowStorageLocations` outside Program Files and are never installer uninstall targets. The portable ZIP uses the same validated staging tree without installer registration.

#### Future consumers

Issue #54 can consume playback, actual displayed timestamps, and the Lightflow view without learning Flyleaf types. Issue #55 remains responsible for translating selected timestamps into FFmpeg's inclusive/exclusive range semantics. Issue #110 is this section's "future media browser" made real: `PlayerViewerHost` repeatedly transfers the one global playback lease exactly as anticipated here, issuing A → B → C load requests as the user opens different Browser assets, with only the latest generation ever allowed to publish state, frames, or audio — see the Browser Player/Viewer paragraphs above for the consumer-side detail. Issue #199 adds transient review options through that existing backend boundary: Flyleaf `Player.Speed` owns elapsed-time rate, and the bounded FFmpeg audio companion follows with bundled `atempo` processing. Source opens reset speed to 1×. The existing decoder's deterministic every-Nth-frame selection remains in use for exact divisors. Other lower canonical rates use an optional decoded-PTS selector in the pinned Flyleaf fork, with exact rational target slots and unchanged source timestamps/clock. The shared canonical rate definitions preserve integer and 1000/1001 fractions; the menu filters them against detected source FPS. Paused frame inspection restores unthinned source frames. No Catalog or Export intent is changed. No playback-quality mode is exposed because a measured general-purpose cheaper backend contract has not been established. Evidence and limitations are in `docs/performance/player-199.md`.

`MediaPlaybackPresentation.InputSurface` lets Player claim its native Flyleaf Window input without exposing Flyleaf types to the host. Claiming disables that consumer's backend default bindings; the Player-owned `PlayerSurfaceInput` routes single click, double click, pan, Ctrl+wheel, and keyboard input to existing Player commands. Single clicks execute on release without a timer. The first click in a double-click performs its normal toggle; the second changes fullscreen without another playback toggle. Drag/capture cancellation prevents an unfinished gesture from clicking. WPF still/retained-frame surfaces use the same gesture owner. Chrome and the shared Right Panel remain outside media-surface semantics; #244 BrowserGridRows drag initiation is unchanged.

`PlayerFullscreenPresentation` temporarily presents the same Player control in a root-spanning overlay slot while retaining the same Window content, attached shell, original parent, and window state. Exit hides the Player and native child while restoring the original parent/window, restores header and transport in that normal host, arranges the layout, and then shows the Player. This avoids exposing an intermediate fullscreen native rectangle over normal chrome without reopening media or transferring the playback lease. Normal Player header/transport and shell chrome are removed from fullscreen layout. Transient centered Play/Pause feedback, a first-entry Esc hint, and a pointer-revealed exit button overlay the entire media viewport. Video uses Flyleaf's existing transparent overlay HWND with software rendering isolated to that WPF layer (the native video renderer remains unchanged); still/retained frames use the same WPF overlay inside their media grid. MainWindow exits fullscreen before saving closing geometry. Fit/percentage zoom and bounded pan are transient host display state: native video uses the existing renderer viewport, and WPF still/retained frames use equivalent transforms. Pixel inspection accounts for source dimensions and WPF DPI. Loop reads the existing PresentedRange (selected Subclip before working range), or full source duration, and uses the shared Pause/Seek/Play path; backend end notification handles full-source wrap. Source release cancels gestures and resets all review controls.

### Per-file trim editing

The Encoding input row owns zero or one applied `MediaRange` through `BatchFileOption.TrimRange`. `TrimSelection` is a dialog-local draft initialized from that applied range. Set In, Set Out, and Reset modify only the draft; Apply converts the draft into a timestamp-backed `MediaRange`, while Cancel returns without mutating the row. Applying the complete source produces `null`, the canonical untrimmed state.

`TrimEditorWindow` acquires the single interactive playback session through `TrimEditorPlayback` and `MediaPlaybackCoordinator`, embeds the Lightflow-owned `MediaPlaybackView`, and releases its lease before closing. It loads paused and exposes ordinary play/pause, responsive seeking, previous/next decoded-frame stepping, and Space-key play/pause. In and Out are copied only from the settled `MediaPresentationTimestamp.Position` reported by playback. They remain normalized display-timeline timestamps; the separately reported source start is not added here.

Dialog completion is sequenced after playback cleanup: Apply preserves its requested successful result while the presentation and coordinator lease are released, then assigns `DialogResult`. This prevents WPF's cancellable close cycle from discarding a successful Apply before `MainWindow` commits the draft. Cancel follows the same cleanup path without mutating applied state.

`MediaPlaybackView` owns a disposable Lightflow presentation lease. Closing an editor clears the view, closes the player lease, and explicitly disposes that view's Flyleaf host. A later editor receives a fresh WPF/Direct3D presentation host attached to the same reusable backend service and global coordinator. The player/session architecture remains singular, while HWND-bound renderer state is never reused after its window closes.

Applied trims are stored in the versioned local JSON file `trim-history.json`, beside Lightflow's other local application data. `TrimHistoryStore` identifies a source by normalized full path, byte length, and UTC last-write ticks. All three values must match before silent restoration. Missing or malformed storage and malformed individual records are ignored. Writes use a same-directory temporary file followed by replacement. Records expire after 90 days without use; restore and reapply refresh `lastUsedUtc`, and normal store access quietly removes expired entries. A source identity is checked both before and after editing so a file changed while the dialog is open cannot inherit the draft.

The input row renders a thin neutral duration line and, for an active trim, a proportional orange segment derived from normalized In, Out, and known duration. The row action reads Trim or Edit Trim; a silently restored trim is indistinguishable from a manually applied trim. When timing is unavailable, the row does not invent proportions and the editor remains unavailable until usable timing can be established.

`BatchFileOption.TrimRange` flows into `EncodingSource` only after the persisted file identity is revalidated. FFprobe reads video packet presentation timestamps in narrow windows around In and Out; those timestamps are matched to the authoritative displayed timestamps and the packet following Out supplies the exclusive endpoint without nominal-FPS arithmetic. Real CFR/VFR fixtures verify packet PTS against decoded presentation timestamps. Unusual media with missing or unusable packet PTS falls back to a bounded decoded-frame timestamp probe. `MediaMetadata.StartTimestamp` maps normalized display positions onto the container timeline. Trimmed FFmpeg commands use an input `-ss` expressed in the normalized media timeline to seek near In efficiently, preserve the original container timestamps with `-copyts`, then apply decoded-stream `trim`/`atrim` filters using the absolute boundaries and reset output timestamps with `setpts`/`asetpts`. The seek is only an optimization—the decoded timestamp filters remain authoritative for exact VFR boundaries and aligned audio. Existing LUT, scaling, deinterlace, frame-rate, salvage, and video-only behavior remains in the same filter path. Audio copy is intentionally promoted to AAC encoding for trimmed files because packet-copy boundaries cannot guarantee alignment.

Successful outputs are FFprobe-validated for readable video, expected audio, and effective duration before the job reports completion. A persistent central cache under the application's local-data directory records source path/size/write time, trim timestamps, and an encoding-options hash in an entry keyed by normalized output path. When **Overwrite existing files** is off, every non-empty existing output is preserved; an identity mismatch is reported as a warning rather than silently replacing the file. When overwrite is on, the selected trim is processed normally and replaces the planned output. Legacy `.lightflow.json` files beside outputs are migrated into the cache and removed when encountered. Failed, cancelled, or invalid output removes both its cache entry and any legacy sidecar. Untrimmed Encoding remains command-compatible, and Tools-tab rewrap, proxy, verify, and contact-sheet operations remain full-source.

### Infrastructure

- Settings and transient application-state persistence
- Rotating activity logs
- File-system and executable discovery
- Dependency health checks
- Release packaging and integrity verification

### Configurable Catalog and Preview storage

Startup first loads the existing local `settings.json` from the stable application-data root, then constructs one `LightflowStorageCoordinator`. The coordinator owns the effective `ILightflowStorageLocations` and the active `CatalogDatabaseSession`; WPF receives that instance rather than capturing default paths during static initialization. Persisted configuration contains only selected Catalog/Previews directories and the expected Catalog ID. Database filename and backup paths remain derived contracts.

Catalog relocation is a protected SQLite operation: validate an empty local non-overlapping destination, quiesce the session/pool, use SQLite online backup into a staged database, validate schema and Catalog identity through `CatalogDatabaseService`, atomically save configuration, activate the validated session, and retain the complete original Catalog directory. Copy, validation, configuration, cancellation, or post-switch activation failure restores the original configuration/session; an unlikely rollback-write failure keeps the already validated destination active so disk configuration and memory cannot diverge. Preview relocation is separate and rebuildable, supporting staged move or switch/rebuild. A failed staged Preview move removes only the destination data owned by that attempt before allowing a retry; switch/rebuild never deletes the old cache. A missing, unavailable, or identity-mismatched configured Catalog never triggers fallback or replacement creation; it returns a nonfatal unavailable coordinator so Catalog-independent features remain usable. Preview availability is reported independently.

### Catalog backup, integrity, and recovery

`ICatalogRecoveryService` remains the provider-neutral recovery boundary. #272 replaces routine automatic startup backups with optional explicit backup-on-close (enabled by default) and a profile-owned destination. `CatalogMutationLifecycle` closes admission and drains complete logical mutations, including multi-transaction commands and background reconciliation, before a SQLite-safe snapshot. Cancellation or continuing after failure reopens admission; successful backup-to-exit retains quiescence through shutdown. The staged user copy receives full recovery validation and identity/schema checks before atomic publication, without a redundant source full scan. User-requested copies have a distinct `LightflowCatalog-User-v{schema}-{timestamp}.db` convention and are never automatically deleted. Required migration and pre-restore safety copies keep their existing managed path and retention. The writer inventory, operation ownership, cancellation boundaries, preference migration, and acceptance paths are documented in [Catalog exit backup #272](catalog-backup-272.md).

The storage coordinator exclusively owns restore lifecycle and session quiescing. It validates the selected backup and Catalog identity before mutation, creates a validated recovery backup of an available current Catalog, disposes the session/clears SQLite pools, stages the selected database through SQLite online backup, and preserves the displaced live files. Filesystem installation is provisional: the replacement must pass the normal Lightflow open, migration, identity, and session-activation lifecycle before the restore transaction commits and removes displaced files. Post-install failure preserves the rejected replacement, rolls back the displaced Catalog, and reopens/reactivates it; rollback failure diagnostics identify every retained artifact rather than deleting evidence or creating an empty Catalog. A corrupt/unreadable startup remains nonfatal for Encoding and exposes existing backups in the minimal Settings recovery UI. Restore never reads, copies, deletes, or relocates Previews.

Recovery SQLite connections use normalized Windows extended paths so staging, journal, and final backup paths do not inherit the packaged host's legacy MAX_PATH restriction. The public paths, same-directory publication, and ordinary Catalog storage policy remain unchanged. Restore accepts cancellation before installation starts, then completes installed validation or rollback without cancellation. Packaged boundary checks run inside the application executable because VSTest's manifest can mask this native path restriction. See [#318 boundary evidence and safety contract](validation/ISSUE318_BACKUP_PATHS.md).

### Logical Media Roots and machine mappings

A Media Root is a durable Catalog identity (`RootId` plus a user-facing name), not a physical folder. `MediaRootMappings` connects that identity to one absolute path for the current Lightflow machine identity. The machine identity is a locally persisted random GUID; it contains no computer name, account name, hardware identifier, or network address. Only an absent identity file grants authority to atomically create one. An existing malformed or unreadable identity fails Media Root operations explicitly and is never replaced, preserving both its diagnostic evidence and Catalog mappings. Moving or reconnecting a root changes only that machine's mapping and never rewrites the root or its assets. Another computer opening the same Catalog sees the logical root as unmapped until it supplies its own path.

Asset identity is `(RootId, RelativePathKey)`. Display paths are normalized to forward-slash relative form while preserving user-visible casing. Keys use invariant uppercase comparison to model Windows case-insensitive identity. Rooted, drive-qualified, UNC-relative, empty, and parent-traversal values are rejected. Resolution combines the mapped root with the normalized relative path and verifies segment-aware containment before touching the filesystem.

Issue #212 establishes manual organization as precious Catalog data through three distinct schema entities. `CollectionSets` form an arbitrarily nested, cycle-checked hierarchy and never contain assets; `Collections` have optional Set placement and contain logical membership; `CollectionAssets` relates a Collection to stable `AssetId` without duplicating media. #213 supersedes #212's separate same-kind presentation order: migration 11 redefines each Set/Collection `Ordinal` as one dense zero-based mixed sibling sequence at its parent. Existing version-10 data migrates deterministically in its previously visible order (Sets by their old ordinal, then Collections by their old ordinal); cross-table insert/update triggers prevent either kind from claiming the same mixed position. Creation, deletion, reparenting, arbitrary drag reorder, and name sort update that complete mixed sequence in immediate transactions, with complete-list entity revision checks for reorder. Membership retains its independent dense order within its Collection. Every mutable row has optimistic revision and fixed UTC timestamps. Set reparenting checks ancestry inside the same transaction. Set deletion is leaf-only with restrictive hierarchy foreign keys; Collection deletion explicitly removes only membership plus the Collection and never source assets. Membership references assets with `ON DELETE RESTRICT`, preventing precious organization from disappearing as an incidental asset-cleanup cascade. Because no absolute path or Preview reference enters this model, Media Root remapping, source unavailability, Preview cleanup, Catalog relocation, and validated whole-Catalog backup/recovery preserve organization automatically.

Issue #213 projects that foundation into the Browser without adding a second media workspace. `BrowserCollectionTreeModel` is presentation-only hierarchy state; every create/rename/delete/reparent/reorder operation still goes through `ICollectionOrganizationService`. Locations/Folders and Collections are independently collapsible sections of one vertically scrolling scope selector; collapse state is workspace presentation state, while `BrowserScopeSelection` owns the single active folder-or-Collection presentation and clears both model and realized WPF container selection in the inactive tree. A folder pointer/keyboard intent is recorded before `SelectedItemChanged`, allowing a real Collection→folder transition to start normal navigation while a passive delayed reveal is rejected; the shared outer ScrollViewer handles preview wheel input before either child TreeView can consume it. Hierarchy drag/drop carries only `BrowserCollectionNode` identity: center drops onto empty or populated Sets call the optimistic reparent contracts; edge drops choose an exact before/after position among the mixed Set/Collection sibling list, including an exact top-level position when moving out of a Set, and persist the complete mixed order through `ReorderHierarchyAsync`. The Collections header remains a convenient append-to-top-level target rather than the only way out of a Set; Browser asset drag/drop remains absent until #214. A TreeView-level `CollectionDropAdorner` draws a four-pixel accent insertion rule across the available row width or a restrained two-pixel whole-row outline for move-into-Set, keeping the target icon and text readable and independent of WPF's focus rectangle. Sort-by-name commands reorder the complete mixed sibling list durably rather than establishing a hidden display sort mode. Both Collection and Set creation share an explicit top-level-or-Set placement model. `BrowserCollectionScopeService` joins ordered membership to Catalog assets and Media Root availability without enumerating filesystem trees, then emits the same `MediaFolderEntry`/stable-asset identity vocabulary consumed by `BrowserGridModel`. The existing `BrowserQuery`, virtualized rows, selection, Preview/metadata hydration, Catalog asset-state projection, capability actions, and `PlayerViewerHost` therefore operate unchanged after membership establishes the candidate set. Missing or offline sources remain visible with retained Preview data and an explicit unavailable state; they are submitted to the existing derived-work scheduler as unavailable so no source probe is invented. Collection Sets remain non-selectable organizational nodes and never aggregate descendant Collection membership. Context-menu command targets remain separate from active-scope visual selection so a previously selected Set cannot receive a Collection command; genuine optimistic conflicts refresh the hierarchy and surface through Lightflow-styled, user-facing recovery UI.

Issue #214 adds membership gestures without changing either scope pipeline. Browser tile drags carry a dedicated `BrowserAssetDragPayload` containing stable `AssetId`s, never the `BrowserCollectionNode` hierarchy payload; starting a drag from any selected tile preserves and carries the full multi-selection, while a completed plain click still collapses it normally. Collection rows accept that payload as a copy-like logical membership operation while Collection Sets reject it. Context-menu and drag additions use the transactional `AddMembershipsAsync` batch per destination Collection and report success or an idempotent no-op through the nonblocking Browser status. Removal is an explicitly confirmed membership-only action, uses revision-checked `RemoveMembershipsAsync`, reloads only the active Catalog-backed Collection scope, and never performs source or Preview operations. Collection activation records discrete pointer or keyboard navigation intent; lingering tree focus is not treated as intent, so a hierarchy refresh cannot recursively reopen the selected Collection and strand its loading overlay. Collection scopes introduce `Manual` as a real `BrowserSortMode` and select it by default; explicit Name/date/type/size/duration choices continue through the shared query engine and disable manual tile reorder. Manual reorder is enabled only while search and filters are neutral, then persists the complete membership order through `ReorderMembershipsAsync`. Folder scopes do not expose Manual because it has no durable meaning there.

The Lightflow-owned `IMediaRootService` isolates UI and future discovery code from SQLite. Root creation and remapping probe the selected folder off the UI thread before a short transaction. Equivalent, ancestor, and descendant mappings on the same machine are rejected using normalized segment-aware Windows path comparisons; similarly named sibling folders remain valid. Catalog schema v1 already contains the required root/mapping split, so Issue #81 adds no migration.

Availability is an observation, not destructive Catalog state. A missing mapping is **Unmapped**; a mapped folder that cannot currently be reached is **Unavailable**; an accessible mapping is **Online**. A missing child beneath an online root remains distinct from an offline root. Failed probes do not delete mappings, assets, metadata, or prior Catalog state. Media Root mappings may point to removable, mapped-drive, or UNC storage, with normal network latency and availability caveats; this does not relax the separate rule that the live SQLite Catalog itself is local-only in v1.

Settings provides only root listing, naming, add, and reconnect operations. Asset discovery/import, metadata probing, browser presentation, duplicate handling, and preview generation remain deferred to later Catalog work.

### Stable Catalog assets and source fingerprints

`AssetId` is a random, durable Lightflow identity and the target for future user-authored Catalog relationships. `(RootId, RelativePathKey)` is the asset's unique current logical location, not immutable byte identity. Asset creation normalizes the relative path through the #81 path contract, resolves it through the current machine's root mapping, observes an existing source, and transactionally inserts the new identity. Reopening the Catalog, updating observed facts, or remapping the root never regenerates `AssetId`.

The Lightflow-owned `IMediaAssetService` and `IMediaAssetRepository` keep SQLite out of feature callers. The service supports create, ID lookup, logical-location lookup, current resolution, and explicit observation. Observation updates file size, UTC last-write ticks, fingerprint, last-seen time, and source status while retaining identity. A missing child under an online root is persisted as **Missing**. An unavailable or unmapped root is returned as a separate runtime condition and does not mass-change asset state.

Source fingerprint version 1 is SHA-256 over a domain/version marker, file length, and bounded 64 KiB head/tail samples. Small files may be read completely; large media is never full-file hashed. This cheaply detects many common mutations and supplies layered evidence for future relocation/reconciliation, but it is not proof of byte-for-byte equality and changes confined to an unsampled middle region can retain the same fingerprint. Size and last-write time remain independent evidence. Observations compare filesystem facts before and after sampling and retry once rather than persisting a mixed state from a concurrently changing source.

Issue #82 does not add discovery scanning, derived media metadata, thumbnails, browser UI, or relocation/reconciliation. Those remain later Catalog capabilities.

### Creator-authored descriptions (#216)

Catalog migration 13 adds `MediaAssetDescriptions`, an optional one-to-one row keyed by stable `AssetId` with
nullable `Title`, `Description`, `Notes`, `CreatorOverride`, and `CreditOverride`, plus `Revision`, `CreatedUtc`,
and `UpdatedUtc`. These are precious authored values, never copied from normalized/raw source metadata in
Previews. Null means no authored value (or no override); the store rejects empty strings, and the direct editor
maps an intentionally emptied dirty field to null.
Whitespace and Unicode are preserved. Description and Notes accept multiline text; the other fields are
single-line. Clearing an override never deletes source-recorded information. The current normalized source
contract does not supply creator/credit fields; Inspector does not fabricate them or add a probe.

`IAssetDescriptionStore` owns bounded AssetId reads and field patches. Reads use a coherent SQLite snapshot;
patches omit unchanged fields and represent explicit Clear as null. Apply captures targets and expected
revisions, checks each asset under one write transaction, and acknowledges only after commit. Missing assets,
revision conflicts, cancellation before commit, or write failures roll back the entire selection. Cleared rows
retain their revision to detect stale editors. Existing SQLite runtime, pre-migration backup, and whole-Catalog
backup/restore protect this table without special recovery logic. Relocation/root remapping retain AssetId;
the existing copy-intent transaction clones descriptions to a new independently mutable asset.

The delivered `MediaInspectorView` consumes this service through `InspectorDescriptionEditor`, which owns only
transient drafts over the existing Browser/Player context. Fields are directly editable with common/unset/mixed
presentation and no intent dropdowns. Only actual text changes enter the patch; reverting a common value is a
no-op. A mixed field remains untouched on rendering/focus; typing replaces it, and typing then deleting explicitly
clears it. Current/common values and empty editors have no redundant provenance helper labels.
Multiline line-ending differences alone do not mark an untouched value dirty. Single-asset Apply saves directly;
multi-asset Apply confirms a valid nonempty patch, naming the asset count and dirty fields; cancel/no-op does not write. Reload confirms only
when dirty edits would be discarded, and cancellation retains the draft. Both confirmation paths guard against
reentrancy/context changes while the modal is open. Same-selection Preview refresh, sorting, and panel/tab
visibility changes retain drafts. Selection and Browser/Player context owners guard transitions before mutating
state. One warning offers Cancel, Apply changes, or Discard changes / Continue. Apply keeps the modal open
while awaiting the existing transaction, then resumes the original action only on success, without a second
bulk confirmation. Failure returns to the original context with the draft and error preserved. Pending
transitions suspend editing; in-flight saves block context replacement. Context continues to track while the
panel is closed. In-flight Apply cannot retarget new selection, and late reads cannot replace
newer editor state. Conflicts retain the draft and disable retry until explicit Reload values discards it.
No focus-loss writes, independent selection model, Browser editor, or additional Right Panel surface is added.

Query compatibility uses named typed fields and batched reads indexed by the existing AssetId primary-key
pattern. Future description predicates should extend the existing resident Catalog projection and
`BrowserQuery` engine. This issue adds no FTS index, duplicate search architecture, or Browser text-query
behavior; source metadata and authored overrides remain separate query facts.

### Media classification and folder enumeration

`IMediaTypeRegistry` is the centralized Lightflow-owned classification boundary for discovery. The default registry is an ordered classifier chain whose initial provider recognizes ordinary still images, camera RAW images, video, audio, and unknown/unsupported files by case-insensitive extension. Callers receive Lightflow-owned categories and format keys rather than extension lists. The classification context also carries optional declared-content-type and header evidence, and additional classifiers can precede the extension provider, allowing future decisions to use stronger evidence without changing discovery/browser contracts.

`IMediaFolderEnumerator` provides reusable non-recursive, asynchronous folder listing independent of WPF, Catalog mutation, and Preview work. A request uses a logical `RootId` and optional normalized relative folder. The service resolves the current machine mapping through `IMediaRootService`, applies #81's traversal and segment-aware containment rules, and returns directories plus files with logical relative paths, lookup keys, inexpensive filesystem size/write-time facts, and centralized media classification. Enumeration performs one bounded background filesystem operation—never one task per file—and checks cancellation while materializing and normalizing entries. Results are deterministic: directories first, then case-insensitive name and ordinal relative-path tie-breaking.

The provider-neutral result distinguishes a missing root, unavailable/unmapped root, missing child folder, access denial, invalid logical path, transient I/O failure, rejected filesystem-link path, and invalid out-of-root provider output. Unavailable roots are rejected before filesystem enumeration and are never interpreted as deleted assets. For the initial discovery contract, the filesystem provider checks every requested folder component beneath the mapped root before and after listing; a reparse point, junction, or symbolic link rejects that request. Reparse-point child files and directories are conservatively skipped with a diagnostic rather than followed or exposed as ordinary media. Explicit link traversal remains deferred. Enumeration performs no fingerprinting, metadata probing, thumbnail generation, Catalog reconciliation, or monitoring; Issues #99–#101 own those later stages.

### Explicit Catalog reconciliation

`ICatalogReconciliationService` is the authoritative explicit Refresh boundary between #98 folder enumeration and durable Catalog assets. Its provider-neutral result reports new, unchanged, changed, and missing assets with stable `AssetId` values, unsupported-file counts, and actionable root/folder/failure/cancellation status. The initial operation is deliberately non-recursive and reconciles only direct media-file children of the requested logical folder. Directories and unknown/unsupported files remain visible to enumeration but do not become Catalog assets.

Reconciliation must receive a complete successful enumeration before it infers absence. New supported files are created through `IMediaAssetService`; existing files are re-observed using the versioned bounded fingerprint path from #82. An available source whose size, write time, fingerprint version, and fingerprint value still match is unchanged; any changed evidence or recovery from Missing is changed. Changes at an existing `(RootId, RelativePathKey)` retain the original `AssetId`. Missing candidates are scoped to that exact folder and committed through one repository transaction only after every enumerated supported source has reconciled successfully. Cancellation rolls that missing transaction back. Earlier successful new/change observations may remain after a later failure, but an unavailable or unmapped root, enumeration error, operation failure, or cancellation can never turn unseen assets into missing assets.

Reconciliation itself performs no move/rename candidate matching, metadata or thumbnail generation, filesystem watching, recursive indexing, or Browser presentation. The discovery composition below owns asynchronous scheduling; Issues #76, #101, and later Browser work retain the other capabilities.

### Asynchronous derived work from discovery

`IMediaDiscoveryRefreshService` composes the authoritative reconciliation boundary with rebuildable Preview work without delaying Catalog visibility. `RefreshAsync` awaits and returns the #99 reconciliation result, then submits its successful new/changed/unchanged asset set to `IDerivedWorkScheduler`; the returned derived-work batch continues independently under its own cancellation token. Failed, canceled, unavailable, or invalid reconciliation never schedules derived work, and a missing/unavailable Preview store leaves the completed Catalog result usable with a provider-neutral diagnostic.

Scheduler acceptance is explicit and disposal-tolerant. Queue acceptance and the disposed-state check share the scheduler lock; if Catalog/Preview relocation, restore, or shutdown disposes the selected scheduler between reconciliation and submission, Refresh still returns the successful Catalog result with no derived batch and a lifecycle diagnostic. It does not retry against a replacement scheduler automatically; a later explicit Refresh re-evaluates still-needed rebuildable work.

The scheduler is deliberately specific to discovery rather than a general job framework. A fixed worker pool drains three priority queues (**Visible**, **Normal**, **Background**) and invokes the existing #91 metadata and #92 thumbnail services. Repeated refreshes share one queued/in-flight work item per `AssetId`; a higher-priority duplicate promotes queued work, while each submitting batch receives its own progress/completion view. Progress reports pending, running, generated, current/reused, failed, skipped-unavailable, and canceled counts without depending on WPF.

Workers compare the current Catalog source identity with the Preview record and generator versions/states. Current matching components are reused; missing, stale, failed, version-mismatched, or source-mismatched components are regenerated. Thumbnail scheduling is limited to the ordinary image/video types supported by #92, while metadata retains #91's broader media handling. Missing or offline sources are skipped without clearing cached Preview data. Metadata and thumbnail outcomes are isolated per component and asset: one failure cannot fail reconciliation, suppress the other component, or block unrelated assets, and a later refresh can retry failed rebuildable work.

The storage coordinator owns the active scheduler and its generator instances. Preview operations reuse #93's coordination boundary. Catalog restore/relocation and Preview relocation first cancel and drain the old scheduler before replacing a database/session/store, then bind a new scheduler to the active storage. No derived work mutates Catalog identity or user-authored Catalog data. Browser presentation and new probing/rendering engines remain out of scope.

### Filesystem change monitoring

`IMediaRootMonitoringService` is a responsiveness layer over the authoritative discovery pipeline, never a Catalog source of truth. The storage coordinator starts one monitor for mapped, online Media Roots. Its provider wraps `FileSystemWatcher` behind Lightflow-owned contracts; root remapping, temporary unavailability/reconnection, and shutdown dispose and recreate watcher registrations without exposing provider types to discovery or UI code. Explicit calls to `IMediaDiscoveryRefreshService` remain fully functional when monitoring is stopped or degraded.

Create, change, and delete notifications are normalized to their containing logical folder; rename notifications refresh both old and new containing folders. A bounded pending-key set debounces and coalesces repeated hints before calling the existing #99/#100 refresh composition at Background priority. Watcher errors, buffer overflow, ambiguous/out-of-root paths, and rejected reparse-point paths request a conservative root-level authoritative refresh rather than inferring identity or directly changing Catalog rows. A fixed single refresh worker prevents notification storms from creating unbounded concurrent reconciliation or duplicate derived work; #100 provides downstream per-asset deduplication.

Monitoring periodically resynchronizes its registrations with current Media Root mappings. A known root returning online or changing its physical mapping receives a root fallback refresh, while an initially configured root does not trigger an unsolicited startup scan. Unavailable/unmapped roots are not watched and never cause missing inference. The #98 enumerator revalidates containment and rejects filesystem links again during every authoritative refresh, so watcher paths cannot weaken the Media Root boundary. Move/rename identity matching remains deferred to #76.

### Rebuildable Preview persistence and cache

The configured `PreviewsDirectory` owns a completely rebuildable store: `previews.db`, a partitioned `thumbnails` tree, and a partitioned `previews` tree for future larger representations. `LightflowStorageLocations` derives these paths independently from the Catalog. The Catalog never contains Preview tables or generated-image BLOBs, and Preview storage contains no user-authored knowledge. Deleting the entire Preview directory therefore loses only derivable data and cannot mutate Catalog identity, assets, roots, or organization.

`IPreviewStoreService` is the Lightflow-owned provider boundary. Its SQLite implementation uses a separate application ID and schema version, per-operation non-pooled connections, local WAL (DELETE journaling for explicit UNC locations), `synchronous=NORMAL`, and a bounded busy timeout. This throughput-oriented policy is deliberately separate from the precious Catalog's `synchronous=FULL` durability. Existing databases are validated read-only before any schema or identity mutation; a foreign or unsupported database is rejected with rebuild guidance rather than adopted. Preview relocation quiesces and checkpoints the service before #79 copies or switches the store, then binds a new service to the selected location.

Schema version 1 keys one `PreviewRecords` row to the stable Catalog `AssetId` without a cross-database foreign key. It records the observed source size, UTC write ticks, fingerprint and fingerprint version; source availability; independent metadata-probe, thumbnail-generator, and standard-preview-generator versions and states; optional normalized/raw metadata JSON; generated relative paths; and UTC creation/update timestamps. Re-observing changed source identity marks derived components stale without changing or deleting the record. Marking a source missing or unavailable changes only its availability observation, so an offline Media Root never destroys retained Preview state.

Generated artifact paths are deterministic from `AssetId`, representation class, generator version, and a hashed versioned source identity. They use two directory partitions from the first four normalized AssetId characters, for example `thumbnails/00/11/...`, avoiding millions of siblings in one directory. Paths remain under the Preview root and stored artifact references must be normalized relative paths. Issue #90 establishes identities and persistence; #91 owns probing/normalization; #92 owns thumbnail generation; and #93 owns quota, pruning, clear/rebuild, usage reporting, and maintenance UX.

### Derived media metadata

`IDerivedMediaMetadataService` is the reusable, UI-independent entry point for technical metadata. It accepts a stable Catalog `AssetId`, resolves and observes the source through the existing Media Asset and Media Root services, converts that observation into the #90 Preview source identity, and writes only to the rebuildable Preview store. Catalog rows retain logical identity and inexpensive source observations; normalized technical metadata and raw provider snapshots never enter the precious Catalog.

Video and audio use the already distributed FFprobe command-line dependency behind `IMediaMetadataProbe` and `IProbeProcessRunner`. FFprobe JSON is normalized into Lightflow-owned container, primary video, and primary audio models while the complete JSON remains available as a reconstructable raw snapshot. Ordinary JPEG, PNG, TIFF, BMP, GIF, WDP, and JXR images use Windows Imaging Component behind `IImageMetadataReader`; normalized fields include dimensions, pixel depth, orientation, camera make/model, lens model, and capture-time text when present. RAW-specific libraries and decode support remain deferred.

Probe version 1 is stored in `PreviewRecords.MetadataProbeVersion`. A current matching source identity and probe version is reused without invoking a provider. A source-identity change is marked stale by the Preview store and a generator-version mismatch triggers reprobe. Work is asynchronous, cancellable, off the UI thread, and bounded by a service semaphore (two concurrent probes by default). Process cancellation terminates the FFprobe process tree so obsolete work does not continue consuming resources.

Missing sources and unavailable Media Roots update only Preview source availability and retain prior normalized/raw metadata. Unsupported, malformed, and temporary provider failures produce provider-neutral status and diagnostics; an attempted refresh marks the metadata component failed without erasing a previously successful payload. There is no scanning or automatic scheduling in #91—future discovery/browser work chooses which stable assets to probe. Thumbnail generation (#92), cache maintenance (#93), discovery scanning (#71), and Inspector presentation (#73) remain separate concerns.

### Persistent thumbnail generation

`IThumbnailGenerationService` is the reusable, UI-independent thumbnail entry point. Requests use stable Catalog `AssetId` values and resolve sources through the existing Media Asset/Media Root boundary. The service reuses a valid Current thumbnail when its source identity and generator version match, and otherwise publishes generator-version-1 JPEGs into #90's deterministic partitioned cache. Catalog records and files are never modified by thumbnail generation.

Ordinary Windows-supported images are decoded off the UI thread with Windows Imaging Component. EXIF orientation is applied before proportional downscaling. Video frames are decoded by the already packaged FFmpeg command-line dependency at a representative timestamp derived from #91 duration metadata (ten percent of duration, bounded to 1–30 seconds, with short/unknown-duration fallbacks). This intentionally does not acquire #53's globally owned interactive playback session: background thumbnail work therefore cannot replace a user's active preview source or audio session, while both paths continue using Lightflow-owned contracts and self-contained media dependencies.

Generation is cancellable and bounded to two concurrent operations by default. A priority-aware queue admits visible-item requests ahead of queued normal/background work without coupling generation to a Browser UI. Output is written to a unique `.lightflow` file beside its intended cache path, decoded once to validate it, and moved over the deterministic final path only after success. Cancellation, renderer failure, or invalid output removes the operation-owned temporary file and never publishes it as Current.

Immediately before publication the service re-observes size, last-write time, fingerprint version, and fingerprint value using #82. A changed source marks existing Preview state stale and discards the obsolete generated result; missing or offline sources retain any prior cached thumbnail and availability state. Preview maintenance is defined below; discovery and Browser presentation remain #71 and later UI work; RAW-specific decoding remains deferred.

### Preview maintenance and retention

`IPreviewMaintenanceService` owns usage reporting, cleanup, Clear, and Rebuild behavior for the independently configured Preview location. Usage includes the Preview database/WAL files, generated thumbnail and standard-preview trees, operation-owned temporary files, record/file counts, and unreferenced files. None of these operations write to the Catalog or source media.

The default cache quota is 20 GiB and is configurable from Settings (1–1024 GiB). Automatic cleanup removes unreferenced generated files only after a 24-hour safety window, then removes stale/failed artifacts older than 30 days when their source is available. If the cache still exceeds quota, the oldest available-source current artifacts are removed until the target is met. Missing and unavailable sources are excluded from automatic stale/quota pruning, so temporary root outages retain useful cached data; cleanup reports when protected offline data keeps usage above quota.

`PreviewOperationCoordinator` provides shared leases for metadata/thumbnail work and an exclusive lease for destructive maintenance. Writer admission closes a turnstile before waiting for active generation, preventing cleanup starvation and ensuring cleanup cannot classify a just-published file as orphaned. Preview relocation and application shutdown also enter this exclusive lifecycle. Generated artifacts are removed only from the Lightflow-owned `thumbnails` and `previews` trees.

Clear is explicit and confirmed in Settings. It atomically moves the two cache trees into an operation-owned staging directory, transactionally clears rebuildable Preview records, restores the moved trees if the database reset fails, and deletes committed staging data best-effort. Rebuild performs Clear, enumerates stable Catalog assets through the provider-neutral Media Asset service, then invokes the existing #91 metadata and #92 thumbnail services with progress and cancellation. Cancellation leaves completed regenerated entries valid and the store retryable. Browser/discovery scheduling remains outside #93.

## Name Parts and output-name materialization

Name Parts is a capability-neutral durable naming contract; Export is its first consumer. A definition is an ordered
list of typed parts plus one explicit global separator (`_`, `-`, space, or none), not a template string, FFmpeg
syntax, or WPF state. The initial parts are Original name, Custom text, Date, Time, five Sequence widths, and Index
Number. Output extensions are not Name Parts: Export appends the extension from each item's already-materialized
container, so heterogeneous Same-as-Source batches retain their independent MP4/MOV/MKV results.

The durable boundary is:

**Name Parts definition → per-input naming context/materialization → complete-batch collision-safe output plan → immutable Job execution**

Export snapshots the definition and final deterministic input order in `EncodingJobPlanner.Define`. Sequence is
1-based in that immutable order; its width variants only change presentation. Index Number is distinct from Sequence:
it is the trailing contiguous decimal run from the original filename stem and preserves leading zeroes. A missing run
is an input-specific preflight error and never falls back to Sequence.

Date and Time require an explicit timestamp in the capability-neutral naming input. Current authoritative media state
does not expose an unambiguous capture timestamp, so Export leaves these parts unresolved when no value is supplied;
it never substitutes filesystem creation/write time, export time, or the current clock. Date renders `yyyy-MM-dd` and
Time renders `HH-mm-ss` using invariant formatting when a future consumer supplies an explicit value.

Each job item stores its rendered stem, sequence, resolved index/timestamp context, and any resolution problem. The
job definition also retains the configured Name Parts definition for History and Review & Rerun. Queued, running,
recovered, and historical jobs consume the stored materialization and planned output path; they do not reevaluate
mutable configuration, batch order, metadata, filesystem enumeration, or UI state. Naming participates in resume/output
identity. Optional fields keep legacy job/History JSON readable, while the dedicated Encoding workspace continues to
use its isolated `FilenameSuffix` path only when no modern Name Parts definition/materialization exists.

Durable Name Parts rendering is platform-neutral. Export's planning boundary separately applies Windows filename and
path safety, source/output checks, case-insensitive normalized collision comparison, and the existing explicit
overwrite/preserve policy across the whole batch before workers start. Workers receive one immutable planned path and
never invent suffixes or reserve destinations concurrently.

## Shared batch planning

Before execution, a mature capability should produce a plan containing:

- included inputs in deterministic order
- source metadata and optional media range
- proposed output paths
- collisions and validation errors
- skipped items
- warnings
- effective work estimates

The plan is side-effect free with respect to outputs: it does not create directories, write output files, or start an engine. It can later power richer preflight UI and persistent history.

## Output safety

Default rules:

- Never overwrite source media.
- Detect identical source and output paths.
- Require explicit overwrite choice.
- Detect output collisions before execution.
- Prefer deterministic suffixing.
- Use temporary outputs and atomic moves where a capability supports them.
- Remove incomplete temporary output after failure unless diagnostics require retention.

## Delivered boundaries and remaining future work

### Persistent history — Issue #35

Delivered History serializes durable, capability-specific job definitions/plans/results. It does not serialize `JobExecution`, `JobCancellation`, delegates, controls, or process objects.

### Frame-accurate trimming — Issues #52–#55

Playback and trim UI retain separate ownership. Delivered timestamp-backed `MediaRange`, resolved exclusive processing boundaries and effective-duration weighting feed the Encoding adapter and result metadata; see [progress semantics](#progress-semantics) and [per-file trim editing](#per-file-trim-editing).

### Workflow pipelines — Issue #47

A pipeline step can produce an ordinary typed Lightflow job and consume its result. The current model is not a workflow graph, plugin framework, or pipeline engine, and does not claim step serialization/versioning yet.

## Testing strategy

### Unit tests

- Job and item construction
- Planning without execution
- Validation and collision handling
- State transitions and retry
- Weighted and indeterminate progress
- Cancellation and mixed terminal outcomes
- Result summaries
- Encoding path and command construction
- No-LUT regression behavior

### Integration tests

- FFmpeg/FFprobe invocation
- Representative media fixtures
- Cancellation and incomplete-output cleanup
- Corrupt media behavior
- Release packaging

### UI tests

Focus on high-value flows such as selecting inputs, reviewing a plan, starting/cancelling work, resolving validation errors, and keyboard navigation.

## Decisions still requiring ADRs

- MVVM framework or continued in-house patterns
- Dependency injection container
- Further capability-specific History schema decisions (the delivered Encoding JSON format/versioning is documented under [persistent job history](#persistent-job-history))
- RAW conversion engine
- Image processing library
- ExifTool packaging approach
- Plugin boundary and third-party extensibility
- Pipeline graph format and versioning

## Focused Export action and background ownership

Issue #169 establishes the application flow as:

`Browser/Player Export invocation → focused configuration modal → immutable materialization/preflight → ExportJobCoordinator → shared ApplicationJobsRuntime → EncodingJobExecutor → History`

Subclip Export is a typed prospective-item mode of this same path. Browser intent expands each selected Catalog video
in Browser order to all current durable Subclips in durable order, or to one explicit full-source fallback only when
the source has zero Subclips and the fallback option is enabled. Player intent expands only the explicitly selected
Subclip IDs, sorted by current durable presentation order. Both retain stable per-item identity even when many rows
share one `AssetId`, source path, and source filename. A Subclip item's saved range is fixed submission intent; a
fallback is always full source, so neither participates in ordinary Export's optional working-range controls.
The shared Subclip Export entry supplies an `OriginalName`-only Name Parts default; ordinary Export keeps
`OriginalName + Sequence001`. An explicitly restored `NamePartsDefinition` overrides either workflow default.

`ExportItemProvenance` snapshots the source `AssetId` plus Subclip identity, semantic name, revision, and fixed range
where applicable on the immutable planned item. Name Parts receives the Subclip semantic name as `OriginalName` while
Index Number extraction continues to use the physical source stem. Final acceptance re-resolves source/Color state
and revalidates the exact ordered Subclip/fallback set before the existing complete-submission collision plan and
atomic global reservation/admission. Accepted Jobs and History therefore never live-link to later Catalog changes.

New Subclip names are generated once inside the Catalog creation transaction from the authoritative Media Asset
relative-path filename stem plus exact In/Out timestamps rendered at deterministic millisecond precision as
`HH-MM-SS.fff` with unbounded hours. The exact range ticks remain unchanged. Existing names and later user renames are
durable snapshots; Player reopen, working-range edits, root remapping, and Export never regenerate them.
At Catalog creation, a partial working range is materialized once to exact durable bounds using source start for a
missing In or authoritative source duration for a missing Out. A completely unset or invalid-duration range is rejected.
The same typed eligibility result supplies Player `+ Subclip` enablement and the `S` command's materialized input, so
presentation cannot advertise a creation state that the Catalog command would immediately reject.

While Player presentation is active, the shell delegates Player shortcuts to the reusable Player command owner before
other shell handling, independent of whether focus is in Player chrome or a sibling drawer. The command owner yields
only when the routed input owner is a genuine text-entry control; drawer focus alone never disables Player shortcuts.

The owned `ExportDialog` is configuration and preflight only. It reads current LUT cache snapshots without starting discovery, edits a typed `NamePartsDefinition` and `ExportMaterializationPolicy`, evaluates the complete batch with `EncodingJobPlanner`, and submits one final immutable valid plan. Queue acceptance is synchronous; the modal closes immediately and never awaits progress or completion. Browser folder, recursive scope, query/filter state, selection, scroll position, and the reusable Player remain in memory because this path never leaves Home or rebuilds either presentation.

`ExportJobCoordinator` is an application-lifetime execution boundary. It retains one transient executor lease per accepted plan, queues every plan through the single shared `ApplicationJobsRuntime`, observes terminal completion independently of WPF, records one durable History record, and releases only transient executor ownership. Multiple modal jobs may run concurrently, and #170 can consume the existing runtime collection without another execution refactor. Shutdown terminates every retained FFmpeg executor and disposes the shared runtime safely.

Name Parts, per-input Camera/Creative Color policy, source traits, saved ranges, source identities, and container-derived output extensions become immutable during final queue materialization. Explicit LUT overrides are copied through the content-addressed Encoding LUT resource store; queued work never retains a live configured LUT-folder path or links back to mutable Browser/Player/Catalog state.

The preceding application-lifetime plan executor describes the earlier #165 batch implementation; modern per-file submission/execution is owned by the independent global Export scheduler below. The dedicated Encoding destination is retired. Its proven controls remain loaded only as the smallest hidden compatibility review surface for legacy Review & Rerun records whose recovery, output, and LUT semantics are not representable by the modern focused modal. `EncodingHistoryRerun.Prepare` and `Materialize` still revalidate sources/resources/output identity before that review surface opens, and execution still requires an explicit user action. No Browser/Player or modern Export path can navigate there.
## Independent global Export scheduler

Modern Export execution follows this boundary:

`Export setup/preflight → N immutable Export Jobs → atomic global reservation → durable ordered scheduler → single-Job executor → terminal/historical Job`

The global compact Jobs surface is a presentation/control projection directly over `GlobalExportScheduler.Jobs`. One scheduler
snapshot produces one file row; submission provenance never creates a runtime container. The shell coalesces
high-frequency `Changed` notifications onto the WPF background dispatcher and reconciles existing observable cards
in place by stable `JobId`, so a progress refresh cannot replace a pressed disclosure button between pointer-down and
pointer-up. Expansion state remains keyed by `JobId` and is applied directly to that stable card. Drawer commands call
the scheduler's validated concurrency, waiting reorder, Pause/Resume, retry, and
Cancel boundaries; the drawer owns no execution or queue order. `SubmissionAccepted` is the sole auto-reveal seam, so
ordinary progress and terminal notifications cannot reopen a manually closed panel.

Stable card properties intentionally expose private setters and notify WPF in place. Every Jobs target whose metadata
binds two-way by default is therefore explicit `OneWay`: the custom radial control, the inline `Run.Text` status, and
the expanded `ProgressBar.Value`. Relying on target defaults caused WPF to attempt a source write while realizing or
recycling an admitted row, raising a `XamlParseException` or direct read-only-property `InvalidOperationException`.
Unexpected dispatcher failures are still logged individually, but a narrow reentrancy gate permits only one active
fatal interface dialog while that modal dispatcher frame is running; the existing deterministic shutdown policy is
unchanged.

`CompactJobsView` rehosts the existing virtualized cards and forwards actions to the existing shell handlers.
`JobsPresentation`, keyed expansion/dismissal, scheduler subscriptions, concurrency, lifecycle, waiting reorder,
and capability-specific details are reused. Jobs has application-global ownership and a Browser-only Right Panel
surface. Inspector remains available in both contexts; Player exposes Subclips and Visual Index.
The shared 280–600 DIP width, open state, preferred surface, and accessible resize boundary are the only panel state.
Old Jobs pull/body chrome, reserved gutter, splitter/column, width persistence, and toggle coordination are removed.
Old workspace JSON fields are safely ignored; scheduler checkpoints and durable History are unchanged.
Queue controls use two compact rows at narrow widths. Clearing still dismisses eligible terminal JobIds only,
never recovery, reservations, or History. Actionable NeedsAttention Jobs remain visible; cancellation uses the
existing dark-shell confirmation and scheduler boundary.

The Browser does not declare a center `MinWidth`: when the drawer consumes shell width, the remaining Browser column
is authoritative. Navigation/address/scope remains the permanent first toolbar row. Below it, refinement/sort and
Color/Export are whole logical groups: they share one lower row when `BrowserCenter` is at least 1120 device-independent
pixels wide and the complete Color/Export group moves beneath refinement below that breakpoint. Refinement controls may
wrap within their own group under extreme pressure; navigation placement never changes, although its chrome compacts
and the Subfolders text label yields to its still-accessible icon at the narrowest supported center. Locations keeps its persisted preferred width, but may use a smaller temporary effective width when
the current window/drawer combination needs room for a usable media center; closing or narrowing the drawer restores
the preference without rewriting it. Grid and Player share that same constrained center cell, so neither can arrange
under the drawer and Player identity/playback context is never reconstructed during resize.

The bottom status-bar Jobs action and compact Show all Jobs button route to the full Jobs destination.
The single Home right-panel toggle controls Inspector, Subclips, and Jobs. New accepted submissions select Jobs
and open the panel without navigating or rebuilding Home; ordinary progress/terminal updates cannot reopen it.
Returning from full Jobs restores the live Home and its panel preference. Global Jobs continues updating while
other surfaces are active or the panel is closed.

The modal remains a complete-submission setup surface because deterministic input order, Name Parts sequence,
Same-as-Source, Color/range snapshots, final paths, and within-submission collision checks require simultaneous
knowledge. Acceptance then promotes every planned item into an independent `ExportJobDefinition`. `SubmissionId`
is provenance only; it has no lifecycle, ordering, concurrency, reservation, or executor authority.

Export retains its durable queue and reservation authority and shares the application-wide `JobsAdmission`
Active jobs policy (1–8, default 2) described under #297 above. Increasing it claims additional eligible Waiting Jobs
immediately. Decreasing it never stops active work; it claims no new work until active count falls below the ceiling. Only Waiting Jobs are eligible and reorderable. Paused
and NeedsAttention Jobs retain reservations but are skipped, preventing starvation of healthy work behind them.

Queue admission holds one synchronization boundary while it rechecks filesystem state, normalizes complete
Windows paths case-insensitively, validates all proposed final and `.lightflow` partial paths against current
reservations, assigns stable queue order, reserves every path, and appends every Job. Any conflict rejects the
whole submission. Overwrite policy can replace an existing disk output but can never steal a non-terminal Job's
reservation. A preflight Skip is also revalidated at this boundary: if the output selected for preservation has
disappeared, the whole proposal is rejected instead of silently recording a stale Skip. Reservations release on
Completed, CompletedWithWarnings, Skipped, Failed, or Cancelled; Waiting, Running, Paused, and NeedsAttention retain them.

Each claimed Job receives one `EncodingJobExecutor` lease keyed by its independent JobId. FFmpeg building,
validation, partial cleanup, Color lookup, and output identity remain unchanged. Scheduler concurrency/order are
execution policy and are excluded from output identity. The modern modal therefore no longer presents Parallel
exports; the legacy option remains serialized solely for Encoding workspace, old runtime, and History compatibility.

Modern recovery uses version-2 per-file checkpoints in `export-jobs.v2.json`. Waiting/Paused state and queue order
are restored with reservations; work that was Running at shutdown becomes NeedsAttention and never blindly
restarts. Existing batch-shaped runtime checkpoints remain untouched and are still surfaced by the legacy
recovery reader. New completions are recorded immediately as one-item `EncodingJobHistoryRecord`s, while the
existing batch History schema and Review & Rerun reader remain compatible.

Progress remains a high-frequency runtime notification, but durable checkpoints are coalesced into five-percent
buckets. Admission, scheduling, state transitions, completion, and shutdown still force persistence. Application
shutdown is an interruption rather than the user's Cancel command: active Jobs remain durably Running, emit no
terminal completion/History entry, and recover as NeedsAttention with their reservations intact. Explicit Cancel
remains terminal, releases the reservation, and records Cancelled normally.

Pause is truthful per file: a Waiting Job may be paused by making it ineligible. Running-job Pause is unavailable
because current FFmpeg process management safely cancels process trees but does not safely suspend/resume them;
the old drain-and-pause batch meaning would merely mean completion for a one-file Job. Cancel affects only the
selected Waiting or Running Job and preserves existing partial-output cleanup.

## Browser Grid and Details (#227)

`BrowserLayoutMode` chooses Grid or Details inside the existing Browser presentation. It is distinct from the retained Grid tile composition preference (`BrowserViewMode`: Preview/Info/Hybrid) and the Browser/Player presentation boundary. Details uses the same `BrowserGridModel`, ordered tiles, selection model, folder/Collection scope, Include Subfolders, typed query, filters, Catalog state, and Preview projection. Switching layout only changes the row template and grouping (one original tile per Details row); it does not navigate, enumerate, query a store, or request derived work.

`GridViewRowPresenter` and `GridViewHeaderRowPresenter` share one column collection. The existing recycling `VirtualizingStackPanel` owns vertical realization, and horizontal offsets synchronize headers with rows. Fixed-width rows are left-aligned so resizing does not center them away from their headers. Only realized rows instantiate cells, and only visible columns participate. Grouping still does linear work over the result set when switching layout; virtualization bounds visual/cell realization, not the in-memory result projection. No per-row Catalog reads, optional-column hydration, alternate thumbnail cache, or new metadata pipeline exists.

`BrowserThumbnailSizing` in Lightflow.Application owns the six shared semantic
levels and Details geometry. One workspace preference applies across Grid and
Details, with Medium as the default. Details boxes progress from 72 × 40 to
192 × 110, with 10 additional logical units for the row. Automatic Preview
width is box width plus 14, giving seven units of inset on each side. A manual
width persists by column identity, caps the centered image box and preserves
uniform fitting and nominal row height. Windows saves explicit Preview width
mode so a manual 112 remains distinguishable from the automatic Medium width.
Windows Details paging uses the current row height. Sizing acts on the existing
projection, preserving Catalog identity, Preview cache and decoding policy.
See the [full geometry and acceptance record](qualification/browser-thumbnail-sizing-489-mac-acceptance.md).

The ten default columns are Preview, Name, Rating, Flag, Capture Date, Media Type, Dimensions, Duration, Frame Rate, and File Size. Modified Date, Color Label, Camera, Lens, Color/LUT, Saved Range, Subclips, and Keywords are optional. Codec is not part of the existing Browser technical projection and is omitted. Markers (#226), raw/provider metadata columns, and arbitrary metadata editing are absent. Inspector retains deep inspection ownership.

Sortable headers call `ApplyBrowserQuery` through `BrowserDetails.Sort`; there are no WPF collection-view sort descriptions or table-local comparers. Name, Capture Date, Modified Date, Media Type, File Size, Duration, Rating, Flag, Dimensions, and Frame Rate share the typed `BrowserSortMode` vocabulary with Grid's Sort control. Missing values in the nullable sort modes stay last in both directions; existing Name/Key tie-breaking remains deterministic. Dimensions compare pixel area then width/height; frame rate uses the existing Browser canonicalization. Classification hydration includes Rating/Flag reordering, while technical metadata updates retain the existing coalesced resort timer.

Both templates use the same click, Ctrl-click, Shift-click, context selection, drag, and Open handlers. Shared keyboard navigation records a current AssetId. Layout switches preserve selection and Shift anchor; explicit query changes retain the established anchor-reset behavior, while live re-sorts remap an existing anchor by stable key. Double-click, Enter, and context Open enter the existing Player path. #111 captures the exact ordered shared projection for single-result-set or selected-subset review and retains its accepted return-selection behavior.

`WorkspaceLayoutState` adds layout mode and ordered stable column IDs with visibility and widths. WPF header resizing/reordering and the checked column menu update that same workspace service and its existing debounce/shutdown lifecycle. Unknown/duplicate IDs are ignored, widths are bounded, missing columns receive defaults, and at least one column remains visible. #247's existing `WorkspaceGridState` retains the one shared selection/anchor and top-asset/within-row scroll anchor, adding current AssetId and horizontal offset. Startup restores the chosen template before scope hydration; queued layout scroll restoration is rejected after newer input, layout intent, or Browser generation.

`BrowserGridTile.DetailsRevision` publishes completed metadata/classification/asset-state updates to realized text bindings. Preview cells bind the same notifying `ThumbnailPath` as Grid and the Player filmstrip. Text conversion reads resident normalized values only, with empty text for missing/not-applicable technical metadata. Column configuration does not cause discovery or metadata probing. See `docs/performance/browser-227.md` for final validation coverage and performance limits.

## Visual Index (#293)

The current Catalog-backed video exposes Visual Index through the retained shared Right Panel. PlayerViewerHost
owns context and exact source-relative seeking through its existing playback service/coordinator. No extra
playback lease, Catalog image payload, source mutation, export workflow or annotation authority is introduced.
The shell only registers the surface and persists its density in WorkspaceLayoutState with the preferred tab.

VisualIndexSampling plans 12, 24 (default), or 48 uniform temporal samples. It uses integral ticks on nominal
frame-cadence slots, includes zero, and reserves a complete interval before EOF; very short sources reduce the
count to unique slots. Unknown duration remains empty until playback or current cached Preview metadata supplies
it. A missing/invalid cadence uses a conservative 25 fps planning interval. These positions are exact seek
requests, not claims of decoded presentation timestamps for variable-frame-rate media. No scene intelligence is
implemented. Future strategies can replace planning without changing the card/generation/seek boundary.

VisualIndexModel probes every requested position for a current cache hit before submitting missing frames.
Cards remain stable while frames arrive; the panel shows `Generating x of y…` only while work is pending,
and ends with a sanitized unavailable state on failure. Asset, density, visibility and Color revision changes
cancel obsolete demand and reject stale completions. Nearest-position indication never changes the scroll offset.
The responsive grid contains portraits, exact-position tooltips and keyboard-activatable timestamped buttons.

PositionFrameService supplies both Player and Browser preparation through one application-owned instance.
DerivedFrameDemands bounds decoding to two operations, coalesces identical keys, and selects visible demand before
queued background demand. A new foreground subscriber promotes shared queued work; cancelling one subscriber
leaves other subscribers intact. Abandoned work cancels and releases its Preview maintenance lease.

DerivedFrameColor is shared with Browser thumbnails and resolves assigned Camera then Creative LUTs through
IAssetColorStore and ILutLibraryCache. The existing IThumbnailRenderer performs rendering. Pixel identity includes
observed source facts/fingerprint, exact position and applicable Color identity. Newly rendered files are checked
against current source and Color before publication. Original frames preserve the marker cache namespace; colored
frames use distinct identities. Density does not form part of pixel identity, so common samples are reused.
The cache remains rebuildable under Previews/previews/markers, supports retained offline hits, and follows normal
Preview cleanup. Preferred Browser poster intent, marker annotations and source media remain unchanged.

Browser Create Visual Index uses the established context selection and a typed video.visual-index invocation.
VisualIndexJobs is a capability adapter over ApplicationJobsRuntime, not another lifecycle/runtime. Each video
gets one independent Job, preparing the distinct union of 12/24/48 positions with the same frame service.
Progress counts completed unique positions; source/Color changes and unavailable frames produce retryable failures.
Retry creates a fresh Job against current source/Color and reuses valid cached work. Session Job cards and results
are projected into compact and full Jobs; cancel/clear/retry remain per Job. No generation occurs just from
Catalog discovery, Browser selection, startup or an inactive Visual Index tab.

The Right Panel exposes Inspector + Jobs in Browser, and Inspector + Subclips + Visual Index for Player video.
Jobs remain application-global and continue across presentation changes. State notifications never navigate home
or select a hidden Jobs tab. The existing global Jobs status count also includes Visual Index preparation.

Visual Index consumes merged #287 through OrientedPreviewImage with the card's AssetId and the inherited Catalog
rotation store. Color-rendered cached pixels retain source orientation; the shared control applies authored rotation
exactly once, swaps 90/270-degree display dimensions, and reacts immediately to committed rotation changes. Rotation
does not enter the pixel cache identity or cause another extraction. Visual Index owns no rotation math or store.


## Settings authority (#291)

Settings owns capture-folder, stage-specific LUT-folder/recursion, FFmpeg override, and Preview quota
preferences plus application administration. General, Color, Storage, and Advanced reuse the shell styles
and a responsive peer-card panel. Save applies only these preferences to the latest storage settings;
Restore Defaults stages only these preferences. Storage identity, Jobs policy and Premiere pairing are
preserved. Dependency checks use the saved override, never an unsaved text-field value.

Legacy Batch defaults and global encoder controls are removed. Old JSON fields remain safely ignorable;
new saves omit them. Before Settings can be saved, an existing Encoding payload is atomically migrated to
profile-local `export-defaults.json` if that file does not exist. Failure blocks startup rather than losing
the existing settings. Export reads that typed recipe; its existing Source resolution/container/codec,
copy-audio and frame-rate initialization remain unchanged. Settings cannot change this recipe. Fresh
profiles use EncodingPresetCatalog.Recommended. Existing History/AppState schemas remain intact, and
legacy Review & Rerun uses its own in-memory recipe instead of mutating future Export defaults.

The legacy Show export details checkbox stays contextual to compatibility review and its typed History
recipe. It no longer writes a misleading global DetailedActivityLogging preference; activity-file logging
already occurs independently of that checkbox.

Browser Locations exposes Add Location, Rename Location and Reconnect Location through the existing
IMediaRootService. RootId, relative-path identity and machine mappings are unchanged. Opening Settings
or changing categories does not enumerate or mutate Media Roots. Storage relocation/Preview maintenance
and manual backup/restore retain existing services. #272 backup-on-exit is delivered; #271 remains open for the fuller explicit storage-location product model.

See [the source authority audit](validation/settings-291-authority.md) for the complete control inventory.

### Smart Collections (#217)

Smart Collections persist required logical Source plus versioned Browser-compatible defining query, and share the existing Collections hierarchy. Candidate discovery, defining membership, and transient view filtering remain separate stages of the existing Browser pipeline. See [Smart Collection architecture](SMART_COLLECTIONS.md) for persistence, concurrency, discovery, editor, and query-extension contracts.


### Preview work bounds (#321)

Issue #321 bounds automatic Preview work at both discovery scheduling and generator execution.
Preview schema 4 adds independent metadata/thumbnail retry deadlines; an unchanged failed source/work
identity has a 30-minute automatic cooldown. The source identity remains size, write time and sampled
fingerprint/version; metadata probe version and thumbnail generator plus Color/preferred-frame identity
remain independent. No timer enqueues retries. Later demand after expiry may attempt once again, so
transient failures are recoverable. Browser revisit, watcher hints and process restart retain deadlines;
reads, source observations and unrelated component writes do not extend them. Explicit force regeneration
bypasses the thumbnail deadline. Changed source/work identity is immediately eligible. Failed outcomes
remain failed (never projected as Current). Per-store, per-asset component gates coalesce overlapping
service instances before freshness checks. Source verification and conditional publication prevent an old
failure from suppressing a newer source. A newly available LUT may recover immediately from the persisted
DependencyUnavailable classification, preserving the existing startup LUT-readiness refresh.

The configured application-data, Catalog, Previews and Temporary subtrees are excluded from source
enumeration before reconciliation and from filesystem notifications before pending-folder queue admission.
Both sides of rename hints are considered independently; external sides still refresh. Location predicates
read current configuration, including after relocation. Scheduler admission also rejects retained Catalog
assets resolving into owned storage. No user files or historical Catalog rows are deleted. Folder names
alone are not exclusions; an unrelated sibling named candidate-cache remains ordinary source content.

The opt-in `--verify-preview-quiescence` packaged diagnostic requires `--data-root`, uses a fresh isolated
profile and a sibling `<data-root>-sources` fixture directory, and writes `preview-quiescence.json` inside
that profile. It exercises the real Browser navigation, scheduler, FFmpeg, filesystem watcher and SQLite
stores; `--preview-validation-seconds` controls observation (default 1020), and
`--preview-validation-restart` reuses that isolated fixture in a new process. Scheduler diagnostics expose
submission, processing, component-attempt and outstanding counts solely for verification.

### Explicit Preview regeneration (#329)

Browser Grid, Details, and the Player filmstrip decode cached Preview path bindings through
`CachedPreviewImageConverter`: load the complete JPEG, copy detached immutable pixels, and close
its stream. WPF's default path-to-image conversion retains a decoder/file handle, which prevented
`File.Move` from promoting a regenerated image over a displayed artifact. Explicit regeneration
already used ForceRefresh/Visible and bypassed #321's automatic cooldown; rendering, frame selection,
source identity, generator versions, and the deterministic artifact path are unchanged.

Successful explicit completion reloads the bound image even when its deterministic path is unchanged.
The existing pipeline keeps the old artifact during staging/render validation and only promotes a
successful replacement. Failed rendering or promotion retains its reference and pixels, while the
component remains Failed with its truthful warning and persisted cooldown. Browser hydration may
re-present that retained artifact alongside the warning when its filename still matches the stored
source/work/visual identity; it must not revive an old source, version, Color, or preferred-frame image.
This is scoped preservation using the existing persistence model, not a new cross-filesystem/database
transaction. Promotion exceptions identify their stage in Activity Log; normal tooltips remain sanitized.

`--verify-preview-regeneration --data-root <isolated-profile>` is an opt-in bounded packaged check
using task-owned synthetic H.264, HEVC, MPEG-4 and JPEG sources, real Browser discovery/scheduling,
real renderers, WPF path bindings, repeated explicit retries, automatic cooldown, a controlled external
artifact lock, database integrity, and fixed cache counts. A separate invocation with
`--preview-regeneration-restart` checks persistence and recovers the retained failed replacement.
The verifier refuses normal user storage. Existing #321 bounded watcher/source/version regressions
remain authoritative; no repeated endurance observation is required by this presentation fix.

### Semantic Player action boundary (#345 / #349)

`Lightflow.Actions` is a small platform-neutral net8.0 assembly containing discoverable action contracts,
validation, eligibility, repeat/execution policy and momentary gesture ownership. The first vertical slice exposes
Player play/pause, bounded frame stepping and transient Color bypass. #350 adds working-range boundaries,
captured review traversal, working-range Subclip creation and point-marker add/navigation through the same port. Windows keyboard ownership is resolved
before semantic admission; transport, keyboard and direct controller fixtures share the current authoritative
Player lease, range-aware playback, queue and Color presentation through an explicit WPF application port.
No keyboard/OS/device identifiers enter shared contracts. Current playback presentation remains WPF-bearing;
macOS must replace that adapter, not redefine semantic IDs or durable intent. See [Player action policy and
acceptance evidence](PLAYER_ACTIONS.md). Browser actions (#351), review/presentation/Export actions (#352) and Settings bindings (#353) are delivered through the focused contracts indexed above. #354 Console acceptance remains hardware-gated; independent #346 still gates deep integration selection.

### Configurable keyboard shortcuts (#353)

`Lightflow.Actions` now contains a neutral logical gesture/curated binding-variant catalog,
versioned profile overrides, context conflicts and a resolver over the accepted 23 semantic
actions. Windows input ownership precedes neutral lookup; local editing/Delete/navigation
remain local. Settings stages capture/unassignment/reset and applies them through Save Settings.
Profile-local `keyboard-shortcuts.json` stores no WPF keys or Catalog/workspace state.
See [binding contracts, defaults, lifecycle, persistence and macOS/#354 boundaries](KEYBOARD_SHORTCUTS.md).
