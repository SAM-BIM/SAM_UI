# Mollier display fixes — SAM_UI PR record

PR: [SAM-BIM/SAM_UI#252](https://github.com/SAM-BIM/SAM_UI/pull/252). Branch `fix/mollier-latent-load`; base `sow/2027-Q1` @ `fe77565e` (bootstrap closeout).
Validated content SHA: `dfa6a2d3ceffbd5ca6c0ec7de4b9167705fbfab3` (both display fixes). This record is a subsequent docs-only commit; the PR description identifies the final head and hosted checks.

## Current status

Open for owner review. Implementation complete and locally validated; not merged.

## Work completed

- **BUG-12 — latent load:** confirmed the window header states `Latent Load Qlat [kW]`. `DisplayUIMollierObject.LatentLoad` previously used `Mollier.Query.LatentLoad(point, dx, airFlow)` (returns moisture flow in kg/s), then divided by 1000 and rounded to 0.01, showing about 0. Now computes mass flow from airflow and `End.Density()` and calls `LatentLoad_ByMassFlow(dx, massFlow)`, which returns kW. `SAM_Mollier` functions unchanged. Added a cooling-case test verifying kW output and that sensible + latent is close to total.
- **BUG-13 — dew point for points:** `DisplayUIMollierObject.DewPointTemperature` returned `WetBulbTemperature()` for `UIMollierPoint` (pre-existing defect in `sow/2027-Q1`; the process branch already called `DewPointTemperature()`). Changed that one call to `DewPointTemperature()`. Added test using an unsaturated point (30 °C, 0.010 kg/kg, `Standard.Pressure`) asserting the displayed dew point equals `DewPointTemperature()` rounded to 0.01 and is lower than the displayed wet bulb.

## Files changed

- `WPF/SAM.Core.Mollier.UI.WPF/Classes/DisplayAnalyticalObject.cs`
- `WPF/SAM.Analytical.UI.WPF.Tests/DisplayUIMollierObjectLoadTests.cs`
- `WPF/SAM.Analytical.UI.WPF.Tests/SAM.Analytical.UI.WPF.Tests.csproj` (direct `SAM.Core.Mollier` / `SAM.Geometry.Mollier` references for the test)
- `documentation/MollierLatentLoad-PR.md` (this record)

## Validation (local, at content SHA `dfa6a2d3`)

- Temporary `APPDATA` used for builds/tests; installed `%APPDATA%\SAM` untouched.
- **BUG-12 pre-fix:** targeted latent-load test failed (`LatentLoad` was 0.0 instead of kW).
- **BUG-13 pre-fix:** new dew-point test failed at `9ed0ca55` content with test added: expected 14.08, actual 19.52 (the wet-bulb value).
- **Post-fix targeted class:** `dotnet test WPF\SAM.Analytical.UI.WPF.Tests\SAM.Analytical.UI.WPF.Tests.csproj -c Release --nologo --filter "FullyQualifiedName~DisplayUIMollierObjectLoadTests"` — **2 passed, 0 failed, 0 skipped**.
- **Post-fix whole test project:** `dotnet test WPF\SAM.Analytical.UI.WPF.Tests\SAM.Analytical.UI.WPF.Tests.csproj -c Release --no-build --nologo` — **2894 passed, 34 failed, 0 skipped (total 2928)**. All 34 failures are pre-existing: the same 34 test methods fail at base `9ed0ca55` when the affected classes are run filtered (34 failed, 106 passed). They are unrelated PartO/PartOIteration3 tests.
- Both affected UI projects compiled as part of the test build.
- **Hosted CI:** SAM_UI's `build` workflow has no test step, so SAM_UI tests ran locally only. Hosted `build` and `spdx` checks at the final PR head are recorded in the PR description.

## Unresolved issues, risks, blockers

- Hosted checks at the final PR head after this record commit.
- No running-app UI verification was performed; tests exercise the display model directly.
- 34 pre-existing unrelated local test failures, also reproducible at `9ed0ca55`.

## Recommended next step

Owner review and merge SAM_UI#252 into `sow/2027-Q1` after hosted checks pass. After merge, add the `PROJECT_PROGRESS.md` closeout on `sow/2027-Q1`.
