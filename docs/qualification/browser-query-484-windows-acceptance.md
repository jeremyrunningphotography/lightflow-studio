# #484 Windows owner acceptance and engineering qualification

LF-WIN-TST-059 independently qualified the accepted Mac I06 production source on DARKMATTER.
The owner formally accepted both platforms and reviewed the Windows evidence. Windows
responsiveness was satisfactory in owner use. The accepted production commit is
`1b3533b9decf736af1a6b4b7e56bb71883adba7d` and its tree is
`54e3c9bc02b22a52b0bc6427543980768aa69350`. Final integration adds a test-only
assertion correction and delivery documentation. [Mac I06 acceptance](browser-query-484-mac-acceptance.md)

## Qualification and disposition

- The dependency-complete original Windows Release run passed 2,885 tests, failed
  four and skipped two. Catalog move completion, Jobs extended selection and
  Browser Player multi-selection passed focused retries on baseline and candidate.
  Expanded Windows Browser/Preview focus passed 351 tests. Continuation, Grid/actions
  and Catalog admission focus passed 267 with one capability skip. Application
  passed 143 and Catalog passed 68.
- The deterministic filter-chip failure expected the previous WPF-local XAML
  type. The correction verifies the shared Application type and assembly namespace.
  Label binding, keyboard-accessible Button, removal handler and accessible name remain
  asserted. Packaged chip removal had already worked.
- The exact accepted-source package passed dependency, SQLite, Catalog backup and
  restore, startup and graceful-exit checks from a shorter task-owned workspace.
  The longer clone exposed a synthetic path-padding failure in the package verifier.
- The packaged app exercised contextual facets, chip removal, hidden selection,
  Details sorting, Grid modes, previews and workspace restart. A pre-#484 Smart
  Collection and workspace document restored in an isolated copy and the collection
  re-saved with the same structured query and Catalog ID. Closed Catalog and Preview
  integrity checks passed.
- The Smart Collection address-field crash reproduced on the packaged baseline
  and candidate and is tracked separately in [#518](https://github.com/jeremyrunningphotography/lightflow-studio/issues/518).
- At 10,000 resident Windows model rows, ordered results matched baseline. Search
  allocated 3.81–4.77 MB per action versus 0.165 MB on baseline. Search p95 was
  18.17–19.59 ms versus 0.45–0.48 ms, outside WPF publication and search debounce.
  Sort allocated 7.76 MB versus 4.04 MB. The owner accepted these limits.
- Native IME composition, clipboard round-trip, all Details column gestures,
  full UI publication and cancellation stress, NAS performance and full matched
  cross-platform corpus were outside the coverage achieved. The qualification archive
  records the exercised scenarios, original failures, scoped retries and raw timings.

The requested Windows default dimensions remain separate in [#517](https://github.com/jeremyrunningphotography/lightflow-studio/issues/517).
Mac metadata and status bar work remain open under #485 and #516.

The first corrected full run passed 2,888 tests, skipped two and failed a native
Flyleaf playback cadence check. The baseline and corrected candidate each passed
one isolated rerun and failed one. Both failures produced the same 117 ms sample
against the 32–101 ms assertion. The cadence test and playback source match
baseline. The affected test and all original failure logs stay in the evidence.
