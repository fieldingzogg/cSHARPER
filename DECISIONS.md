# Decision log

Every 🔀 decision, who made it and what was chosen. Newest at the bottom.

| Date | Change set | ID | Program | Question | Options | Chosen | Decided by |
|------|-----------|----|---------|----------|---------|--------|------------|
| 2026-12-28 | CS-001 | C4 | 01-ohms-law | Divide by zero (R = 0 for I, I = 0 for R)? | (a) message, then end · (b) re-ask until non-zero · (c) leave as ∞ | **(a) message, then end** | Fielding |
| 2026-12-28 | CS-001 | C5 | 01-ohms-law | Where does the user type after a prompt? | (a) same line (`Console.Write` + `": "`) · (b) next line (keep `WriteLine`) | **(a) same line** | Fielding |

## Approved fixes (🐛)

| Date | Change set | ID | Program | Fix | Approved by |
|------|-----------|----|---------|-----|-------------|
| 2026-12-28 | CS-001 | C1 | 01-ohms-law | Input loops asked twice per pass; the body call is now an error message | Fielding |
| 2026-12-28 | CS-001 | C2 | 01-ohms-law | `ReadUnit` ignores case and rejects numbers (`Enum.IsDefined`) | Fielding |
| 2026-12-28 | CS-001 | C3 | 01-ohms-law | Return `TryParse` directly, and remove unused lines | Fielding |
