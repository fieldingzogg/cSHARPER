# cSHARPER

Small C# console programs, built to learn C# and later to practice FlaUI UI-automation testing.

Every program follows the [workflow](WORKFLOW.md): **Claude writes the code, and Fielding
writes the specs, makes every design decision, reviews every change and merges.** Decisions
are logged in [DECISIONS.md](DECISIONS.md).

## Programs

| # | Folder | What it does | Concepts |
|---|--------|--------------|----------|
| 01 | [`01-ohms-law`](01-ohms-law/) | Solves V = I × R for whichever value you pick, then prints a sheet of every calculation. Logic lives in the `OhmsLaw.Core` library, so a WPF front end can reuse it | enum + switch, `bool`/`out` Try-pattern input methods, do-while loop, `List` of `record struct`s, class library + project reference, a class that holds state |

## Running

Open `cSHARPER.slnx` in Visual Studio. Right-click a project → **Set as Startup Project**, then press Run.

Each program's folder holds its projects side by side. Libraries like `OhmsLaw.Core` can't run on their own: set the console app (for example `exc1`) as the startup project.

```
01-ohms-law/
├── exc1/             console front end: input and output only
├── OhmsLaw.Core/     engine library: Unit, Calculation, OhmsLawSolver, CalculationSheet
└── tests/stress.ps1  pipes typed answers into the built exe and checks the output
```

## Testing

After building, from the cSHARPER folder:

```powershell
powershell -ExecutionPolicy Bypass -File .\01-ohms-law\tests\stress.ps1
```

All cases should be green. The script's exit code is the number of failures.
