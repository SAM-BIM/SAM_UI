# Project progress: SAM_UI (2027-Q1)

Last updated: 2026-12-29. Active quarter: `sow/2027-Q1`. Frozen quarter: `sow/2026-Q4`.

This file starts the 2027-Q1 record. It does not repeat Q4 history: read the frozen Q4 record with `git show 7607e8e71e01c1449d82d02245da9d1a2ab4e771:PROJECT_PROGRESS.md`.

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
