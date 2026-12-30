# Project progress: SAM_UI (2027-Q1)

Last updated: 2026-12-30. Active quarter: `sow/2027-Q1`. Frozen quarter: `sow/2026-Q4`.

This file starts the 2027-Q1 record. It does not repeat Q4 history: read the frozen Q4 record with `git show 7607e8e71e01c1449d82d02245da9d1a2ab4e771:PROJECT_PROGRESS.md`.

## Closeout: SAM_UI#252 (Mollier latent load and point dew point display) - 2026-12-30

- **PR/status:** [SAM_UI#252](https://github.com/SAM-BIM/SAM_UI/pull/252) merged into `sow/2027-Q1` as `7eeca9818627a8ed2fdf7c05d7445242585809f5` on 2026-12-30, on the owner's instruction. Base `fe77565e69ba02f9d97923251418a9d05c0c873c`; validated content SHA `dfa6a2d3ceffbd5ca6c0ec7de4b9167705fbfab3`; final PR head `8a2e7784d2d7e6eb1364a8445dce7a4743f6937c`.
- **Work:** fixed BUG-12 (Mollier latent load showed about 0 because `LatentLoad` used moisture flow in kg/s then divided by 1000; now computes mass flow from `End.Density()` and uses `LatentLoad_ByMassFlow`, returning kW) and BUG-13 (point branch of `DisplayUIMollierObject.DewPointTemperature` returned `WetBulbTemperature()`; now calls `DewPointTemperature()`; defect pre-existed in `sow/2027-Q1`). `SAM_Mollier` functions unchanged.
- **Files changed:** `WPF/SAM.Core.Mollier.UI.WPF/Classes/DisplayAnalyticalObject.cs`; `WPF/SAM.Analytical.UI.WPF.Tests/DisplayUIMollierObjectLoadTests.cs`; `WPF/SAM.Analytical.UI.WPF.Tests/SAM.Analytical.UI.WPF.Tests.csproj`; PR record `documentation/MollierLatentLoad-PR.md`.
- **Decisions/assumptions:** kept existing `SAM_Mollier` query functions unchanged; both display fixes share the PR/class; no running-app UI check was performed.
- **Validation:** local with temporary `APPDATA` (installed `%APPDATA%\SAM` untouched): BUG-12 pre-fix test failed (0.0 instead of kW); BUG-13 pre-fix test failed at `9ed0ca55` content with expected 14.08 vs actual 19.52 (wet bulb); post-fix targeted tests 2/2 passed; whole `SAM.Analytical.UI.WPF.Tests` project 2894 passed / 34 failed / 0 skipped (total 2928), with the same 34 unrelated PartO tests failing at base `9ed0ca55` (34 failed, 106 passed filtered). Hosted PR checks at head `8a2e7784`: `build` pass (10m23s), `spdx` pass (7s); SAM_UI hosted CI has no test step, so SAM_UI tests ran locally only. Post-merge `sow/2027-Q1` build run [52752418524](https://github.com/SAM-BIM/SAM_UI/actions/runs/52752418524) passed at `7eeca981`. This closeout is docs-only `[skip ci]`; no post-closeout build is triggered.
- **Remaining gaps/risks:** #252 grid not checked in the running app; 34 pre-existing unrelated local test failures reproducible at `9ed0ca55`.
- **Exact next step:** none open for #252; continue from `sow/2027-Q1`. Owner decisions in the workspace ledger (cooling efficiency, wet-bulb method difference, Grasshopper `epsilon_cw0` rounding) remain open.

## Closeout: SAM_UI#250 (2027-Q1 bootstrap) - 2026-12-29

- **PR/status:** [SAM_UI#250](https://github.com/SAM-BIM/SAM_UI/pull/250) merged into `sow/2027-Q1` at `9e99494294c3a0abcb9605fe5485c8d5c4b93ed2` on 2026-12-29, on the owner's instruction.
- **Work:** agent files restored from Q4 with 2027-Q1 references (stale Q4 wording corrected before merge), progress record started, 24 deferred internal files removed (lists in the PR).
- **Validation:** PR checks passed; post-merge runs: [Build (Windows) success](https://github.com/SAM-BIM/SAM_UI/actions/runs/52580700843).
- **Remaining gaps:** no review was posted. Removed files remain on `sow/2026-Q4`.
- **Follow-up:** keep `sow/2027-Q1` open until the end of March 2027, then release to `master` through `release/2027-Q1` without the internal agent files.

## Frozen Q4 reference

- Frozen branch: `sow/2026-Q4` at `7607e8e71e01c1449d82d02245da9d1a2ab4e771`. Do not commit to it, except a post-merge docs-only closeout the owner has approved.
- Q4 release: `master` at `3653cdb178d35abf775d5f202785172daa24056e` after [SAM-BIM/SAM_UI#249](https://github.com/SAM-BIM/SAM_UI/pull/249) (release PR, merged by the owner).

## Unfinished work carried into 2027-Q1

- Roboto Light font: owner decides whether to bundle it with a NOTICE entry or switch dialogs to a system font (own PR).
- S05 formal licensed acceptance on a fresh build, recorded in `documentation/S05-LicensedAcceptance.md` (own PR).
- S06 (SAM_Deploy candidate packaging and installed smoke run) is the next roadmap item: owner-started.

## Log

- 2026-12-29: `sow/2027-Q1` created from `master`. `AGENTS.md` and `CLAUDE.md` restored from the frozen Q4 commit; quarter references updated. Deferred internal documents removed in the bootstrap PR (lists in its description).
