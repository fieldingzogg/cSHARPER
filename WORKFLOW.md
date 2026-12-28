# Workflow: AI writes, Fielding decides

Every program in this repo is built the same way. Claude writes the code.
Fielding owns every decision and is the only one who merges into `main`.

## The loop

| # | Step | Who | Where it lives |
|---|------|-----|----------------|
| 1 | **Spec**: what the program or feature should do | Fielding | GitHub issue (Spec template) |
| 2 | **Change set**: numbered changes with IDs | Claude | Chat, and later the PR description |
| 3 | **Decisions**: pick an option for each 🔀 item | Fielding | `DECISIONS.md` |
| 4 | **Code**: one commit per change ID | Claude | Branch `cs-NNN-short-name` |
| 5 | **Review**: read the diff, comment on lines, request changes | Fielding | Pull request |
| 6 | **Test**: run the test steps in Visual Studio | Fielding | PR checklist |
| 7 | **Merge** | Fielding only | `main` |

## Change IDs

Each change set gets a number (`CS-001`, `CS-002`, ...), and each change in it gets an ID (`C1`, `C2`, ...).

- 🐛 **Fix**: a bug or tidy-up with one right answer. It needs Fielding's *approval*.
- 🔀 **Decision**: there's more than one reasonable choice. Claude lists the options and a
  recommendation, and Fielding *chooses*. The choice is recorded in `DECISIONS.md`.
- ✨ **Feature**: new behavior that came from the spec. It needs approval.

## Commit messages

```
CS-001 C4: divide-by-zero guard

Decision C4 (a), "message, then end", decided by Fielding.
```

One change ID per commit means each commit can be reviewed, or reverted, on its own.

## Rules

- Claude never merges into `main`. Only Fielding does.
- Nothing 🔀 gets coded until Fielding has chosen.
- If a review comment changes a decision, update `DECISIONS.md` in the same PR.
- Keep each program in its own numbered folder with its own `.csproj`.
