# Mollier latent load in kW — SAM_UI PR record

PR: [SAM-BIM/SAM_UI#252](https://github.com/SAM-BIM/SAM_UI/pull/252). Branch `fix/mollier-latent-load`; base `sow/2027-Q1` @ `fe77565e` (bootstrap closeout).
Validated content SHA: `7ad76b34ec26ccaae2a46427f960c2ab6000e088`. This record is a subsequent docs-only commit; the PR description identifies the final head and hosted checks.

## Current status

Open for owner review. Implementation complete and locally validated; not merged.

## Work completed

- Confirmed the window header states `Latent Load Qlat [kW]`.
- `DisplayUIMollierObject.LatentLoad` previously used `Mollier.Query.LatentLoad(point, dx, airFlow)` (returns moisture flow in kg/s), then divided by 1000 and rounded to 0.01, showing about 0.
- Now computes mass flow from airflow and `End.Density()` and calls `LatentLoad_ByMassFlow(dx, massFlow)`, which returns kW. `SAM_Mollier` functions unchanged.
- Added a cooling-case test verifying kW output and that sensible + latent is close to total.

## Files changed

- `WPF/SAM.Core.Mollier.UI.WPF/Classes/DisplayAnalyticalObject.cs`
- `WPF/SAM.Analytical.UI.WPF.Tests/DisplayUIMollierObjectLoadTests.cs` (new)
- `WPF/SAM.Analytical.UI.WPF.Tests/SAM.Analytical.UI.WPF.Tests.csproj` (direct `SAM.Core.Mollier` / `SAM.Geometry.Mollier` references for the test)
- `documentation/MollierLatentLoad-PR.md` (this record)

## Validation (local, at content SHA `7ad76b3`)

- Pre-fix targeted test failed (`LatentLoad` showed 0 instead of kW).
- Post-fix: `dotnet test WPF\SAM.Analytical.UI.WPF.Tests\SAM.Analytical.UI.WPF.Tests.csproj -c Release --nologo --filter "FullyQualifiedName~DisplayUIMollierObjectLoadTests"` — **1 passed, 0 failed**.
- Both affected UI projects compiled as part of the test build.

## Unresolved issues, risks, blockers

- Hosted checks at the final PR head after this record commit.
- No running-app UI verification was performed; test exercises the display model directly.

## Recommended next step

Owner review and merge SAM_UI#252 into `sow/2027-Q1` after hosted checks pass. After merge, add the `PROJECT_PROGRESS.md` closeout on `sow/2027-Q1`.
