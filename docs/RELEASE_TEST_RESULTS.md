# Release Core regression verification  Issue #4

- Tester: Member B
- Run: 24 December 2026, 16:22 HKT
- Tested Git revision: Not recorded at the time of the run.
- Configuration: Release, targeting `net10.0`
- Runtime: .NET 10.0.16 (64-bit)
- Result: 35 executed, 35 passed, 0 failed, 0 not executed
- Evidence: `release-core.trx` (retained separately)

## Member B verification

All 5 ejection cases and all 9 game-session cases passed. These cases
covered ejecta creation and direction, recoil, mass and momentum
conservation, input guards, win/loss transitions, pause behaviour,
and seeded stage generation.

Coverage gap: The direct ejection tests use 2.5% mass and 220 units/s.
They do not directly verify the final 1% / 550 units/s preset.

Follow-up: Add a regression test that uses the production preset
and verifies the ejected mass and launch speed.

WPF manual acceptance and ERB1004 deployment were not part of this run.
