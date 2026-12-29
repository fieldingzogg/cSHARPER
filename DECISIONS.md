# Decision log

Every 🔀 decision, who made it and what was chosen. Newest at the bottom.

| Date | Change set | ID | Program | Question | Options | Chosen | Decided by |
|------|-----------|----|---------|----------|---------|--------|------------|
| 2026-12-28 | CS-001 | C4 | 01-ohms-law | Divide by zero (R = 0 for I, I = 0 for R)? | (a) message, then end · (b) re-ask until non-zero · (c) leave as ∞ | **(a) message, then end** | Fielding |
| 2026-12-28 | CS-001 | C5 | 01-ohms-law | Where does the user type after a prompt? | (a) same line (`Console.Write` + `": "`) · (b) next line (keep `WriteLine`) | **(a) same line** | Fielding |
| 2026-12-28 | CS-002 | C4 | 01-ohms-law | How strict is the "More data? (y/n)" check? | (a) re-ask until y/yes/n/no · (b) only y continues | **(a) re-ask until y or n** | Fielding |
| 2026-12-28 | CS-002 | C5 | 01-ohms-law | When is the calculation sheet printed? | (a) only with 2+ calcs · (b) always | **(a) only with 2+ calcs** | Fielding |
| 2026-12-28 | CS-002 | C6 | 01-ohms-law | Divide by zero inside the loop (**overrides CS-001 C4**) | (a) message, skip that calc · (b) re-ask the value · (c) keep ending the program | **(a) message, skip that calc** | Fielding |
| 2026-12-28 | CS-002 | C7 | 01-ohms-law | Number format on the sheet | (a) up to 4 decimals · (b) full precision · (c) always 2 decimals | **(b) full precision** | Fielding |
| 2026-12-28 | CS-003 | C1 | 01-ohms-law | Where does the engine live? | (a) separate library project · (b) separate file, same project | **(a) separate library project** (`OhmsLaw.Core`) | Fielding |
| 2026-12-28 | CS-003 | C2 | 01-ohms-law | Engine API | (a) one `TrySolve(Unit, v, i, r, out Calculation)` · (b) three Calc methods | **(a) one TrySolve method** | Fielding |
| 2026-12-28 | CS-003 | C3 | 01-ohms-law | Who holds the sheet? | (a) engine `CalculationSheet` class · (b) each front end | **(a) engine CalculationSheet class** | Fielding |
| 2026-12-28 | CS-003 | C4 | 01-ohms-law | When to start CS-003 | (a) now, stacked on CS-002 · (b) after PR #3 is merged | **(b) after PR #3 is merged** | Fielding |
| 2026-12-28 | CS-004 | C2 | 01-ohms-law | What happens when input ends mid-session? | (a) stop, then print the sheet · (b) stop immediately | **(a) stop, then print the sheet** | Fielding |
| 2026-12-28 | CS-004 | C4 | 01-ohms-law | How does TrySolve report *why* it failed? | (a) add `out SolveError` · (b) console checks the result itself | **(a) add out SolveError** | Fielding |
| 2026-12-28 | CS-004 | C5 | 01-ohms-law | Which negative values are allowed? | (a) reject negative R only · (b) allow everything · (c) reject all negatives | **(a) reject negative R only** | Fielding |
| 2026-12-28 | CS-004 | C6 | 01-ohms-law | Add stress.ps1 to the repo? | (a) yes, in 01-ohms-law/tests/ · (b) no | **(a) yes** | Fielding |
| 2026-12-28 | CS-005 | C1 | 01-ohms-law | What does the WPF app do? | (a) a windowed Ohm's law front end using `OhmsLaw.Core` · other options were in chat | **(a) windowed Ohm's law front end** | Fielding |
| 2026-12-28 | CS-005 | C3 | 01-ohms-law | Window layout | (a) normal form: radio buttons, two input boxes, SOLVE, result line, sheet below · other options were in chat | **(a) normal form** | Fielding |
| 2026-12-28 | CS-005 | C4 | 01-ohms-law | Where does the window's logic go? | (a) code-behind · other options were in chat | **(a) code-behind** (MVVM later) | Fielding |
| 2026-12-28 | CS-005 | C6 | 01-ohms-law | How far to take the terminal look? | (a) flat: bright green on near-black, Consolas, no glow · other options were in chat | **(a) flat** (standard Windows title bar kept) | Fielding |
| 2026-12-28 | CS-005 | C7 | 01-ohms-law | How are errors shown? | (a) status line, skip that calc · other options were in chat | **(a) status line, skip that calc** | Fielding |
| 2026-12-28 | CS-005 | C8 | 01-ohms-law | Add AutomationIds now? | (a) yes, on every control · other options were in chat | **(a) yes, on every control** | Fielding |
| 2026-12-28 | CS-005 | C10 | 01-ohms-law | When does the window's sheet show calculations? (the console keeps CS-002 C5) | (a) from the first calc · (b) only with 2+ calcs | **(a) from the first calc** | Fielding |
| 2026-12-28 | CS-005 | C11 | 01-ohms-law | When do the input boxes clear? | (a) keep after SOLVE, clear when V/I/R is switched · (b) clear after every SOLVE · (c) never | **(a) keep after SOLVE, clear on V/I/R switch** | Fielding |
| 2026-12-28 | CS-006 | D1 | 02-double-dicer | Look and behavior of the dicer window | "Same exact style" as CS-005 | **Same as CS-005** (C3, C4, C6, C7, C8, C10, and boxes kept after the button) | Fielding |
| 2026-12-28 | CS-006 | D2 | 02-double-dicer | Where does it live? | (a) in cSHARPER, so both windows are in one solution · (b) in the doubledicer repo | **(a) in cSHARPER** | Claude (Fielding said to only ask if needed) |
| 2026-12-28 | CS-006 | D3 | 02-double-dicer | Allow NaN, Infinity and dividing by 0? | (a) yes, like the console · (b) reject, like Ohm's law | **(a) yes, like the console** | Claude (Fielding said to only ask if needed) |
| 2026-12-28 | CS-007 | D1 | 01-ohms-law | Which test framework for the FlaUI tests? | NUnit | **NUnit** | Fielding |
| 2026-12-29 | CS-009 | C3 | both (repo layout) | Where do the UI tests live? | (a) beside each app, in `<App>\<App>.UiTests` Â· (b) one top-level `tests` folder | **(a) beside each app** (no folders moved) | Fielding |
| 2026-12-29 | CS-010 | C1 | both (repo names) | Rename the inconsistent names to match the rest? | (a) rename: `OhmsLaw.ConsoleApp`, `SharpDicer.ConsoleApp`, `DoubleDicer.cs` Â· (b) leave as is | **(a) rename** | Fielding |

## Approved fixes (🐛)

| Date | Change set | ID | Program | Fix | Approved by |
|------|-----------|----|---------|-----|-------------|
| 2026-12-28 | CS-001 | C1 | 01-ohms-law | Input loops asked twice per pass; the body call is now an error message | Fielding |
| 2026-12-28 | CS-001 | C2 | 01-ohms-law | `ReadUnit` ignores case and rejects numbers (`Enum.IsDefined`) | Fielding |
| 2026-12-28 | CS-001 | C3 | 01-ohms-law | Return `TryParse` directly, and remove unused lines | Fielding |
| 2026-12-28 | CS-004 | C1 | 01-ohms-law | Unit input accepts only the letters V/I/R, not `1` or `V,I` (issue #6) | Fielding |
| 2026-12-28 | CS-004 | C3 | 01-ohms-law | `ReadDouble` rejects `NaN` / `Infinity` (issue #6) | Fielding |
| 2026-12-28 | CS-006 | C7 | 02-double-dicer | End the session cleanly when input ends, then print the reports so far (same as CS-004 C2) | Fielding |

## Approved features (✨)

| Date | Change set | ID | Program | Feature | Spec | Approved by |
|------|-----------|----|---------|---------|------|-------------|
| 2026-12-28 | CS-002 | C1 | 01-ohms-law | Keep calculating until the user says no | #2 | Fielding |
| 2026-12-28 | CS-002 | C2 | 01-ohms-law | Record each calculation (`Calculation` record struct in a `List`) | #2 | Fielding |
| 2026-12-28 | CS-002 | C3 | 01-ohms-law | Calculation sheet with operation and V, I, R per calc | #2 | Fielding |
| 2026-12-28 | CS-005 | C2 | 01-ohms-law | New `OhmsLaw.Wpf` project using `OhmsLaw.Core` | #8 | Fielding |
| 2026-12-28 | CS-005 | C5 | 01-ohms-law | Terminal theme: one set of styles in `App.xaml` | #8 | Fielding |
| 2026-12-28 | CS-005 | C9 | 01-ohms-law | README row and how to run the WPF app | #8 | Fielding |
| 2026-12-28 | CS-006 | C1-C6 | 02-double-dicer | Double dicer console, `SharpDicer.Core` and a terminal-style WPF window | chat | Fielding |
| 2026-12-28 | CS-006 | C8 | 02-double-dicer | Hint line under the boxes showing that e-notation works | chat | Fielding |
| 2026-12-28 | CS-007 | C1 | 01-ohms-law | `OhmsLaw.UiTests`: FlaUI project with three starter tests | chat | Fielding |
