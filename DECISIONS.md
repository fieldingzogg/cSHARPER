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

## Approved fixes (🐛)

| Date | Change set | ID | Program | Fix | Approved by |
|------|-----------|----|---------|-----|-------------|
| 2026-12-28 | CS-001 | C1 | 01-ohms-law | Input loops asked twice per pass; the body call is now an error message | Fielding |
| 2026-12-28 | CS-001 | C2 | 01-ohms-law | `ReadUnit` ignores case and rejects numbers (`Enum.IsDefined`) | Fielding |
| 2026-12-28 | CS-001 | C3 | 01-ohms-law | Return `TryParse` directly, and remove unused lines | Fielding |

## Approved features (✨)

| Date | Change set | ID | Program | Feature | Spec | Approved by |
|------|-----------|----|---------|---------|------|-------------|
| 2026-12-28 | CS-002 | C1 | 01-ohms-law | Keep calculating until the user says no | #2 | Fielding |
| 2026-12-28 | CS-002 | C2 | 01-ohms-law | Record each calculation (`Calculation` record struct in a `List`) | #2 | Fielding |
| 2026-12-28 | CS-002 | C3 | 01-ohms-law | Calculation sheet with operation and V, I, R per calc | #2 | Fielding |
