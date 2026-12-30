# Workflow: Fielding writes, Claude guides

Fielding writes every program and every test in this repo. Claude answers questions,
gives hints, reviews, and handles git and file work. Fielding is the only one who
merges into `main`.

## Who does what

| Work | Who writes it | Claude's part |
|------|---------------|---------------|
| Console app code | Fielding | Answers questions and explains errors. No code generation. |
| WPF app code | Fielding | Same as console |
| FlaUI tests | Fielding | Hints, review, and checking red before green |
| Git, branches, PRs, renames, file moves | Claude | Does the work |
| Merging into `main` | Fielding only | Never merges |

**Exception:** Claude wrote the first few Ohm's law UI tests as examples. Everything after
those is Fielding's.

## Starting a new program

A new program starts with a spec issue (Spec template), written by Fielding. Small
features don't need one; the PR description is enough.

## Each session

1. **Quiz first.** Claude asks questions on the last session's concepts before new build work.
2. **Pick one small slice**, such as one test or one behavior.
3. **Red first.** Write the test and run it. Confirm it fails for the right reason.
4. **Green next.** Make it pass, then run the program's other tests.
5. **Commit** with a short message that says what changed.

## Branches and PRs

- One branch per program or feature, named after it (for example `dicer-startup-tests`),
  created from `main`.
- Open a PR with the template. Fielding reviews, runs the tests in Visual Studio, and merges.
- Claude sets up branches and PRs when asked.

## Test habits

- **Read the Actual value**, not just pass or fail. `Is.Empty` on a ListBox passed for any
  row count, because the ListBox text always reads back as empty.
- **Prove it can fail.** Break the app's behavior on purpose, such as commenting out one
  branch of the code. Predict what it will fall through to, see the test go red with that
  Actual value, then put the code back. Don't change the test's inputs or expected value to
  make it fail; that tests nothing about the app.
- **No `Thread.Sleep`.** Wait for the window or control to be ready.
- **Name tests for what they check**, such as `Startup_ResultText_IsEmpty`.
- **Dicer progress** lives in `TEST-MAP.md`. Tick a row when its test passes.

## Commit messages

Short and in the imperative, for example `Add startup test for empty sheet`. Add a
`Co-authored-by: Copilot <223556219+Copilot@users.noreply.github.com>` trailer when Claude
wrote the content in that commit (code, docs, or text). Don't add it to a commit that holds
only Fielding's code.

## Rules

- Claude never merges into `main`. Only Fielding does.
- Claude doesn't write app or test code unless Fielding asks for an example. If it does, say so
  and add the `Co-authored-by` trailer.
- Keep each program in its own numbered folder with its own `.csproj`.
- UI tests live beside the app they test (see CS-009 in `DECISIONS.md`).
- `DECISIONS.md` is kept as history. New work doesn't use change IDs or new decision rows.
