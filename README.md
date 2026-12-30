# cSHARPER

Small C# programs (console, and now WPF), built to learn C# and later to practice FlaUI UI-automation testing.

Every program follows the [workflow](WORKFLOW.md): **Fielding writes the code and the tests,
with Claude guiding and handling git. Fielding makes every decision and merges.** Earlier
decisions are logged in [DECISIONS.md](DECISIONS.md).

## Programs

| # | Folder | What it does | Concepts |
|---|--------|--------------|----------|
| 01 | [`01-ohms-law`](01-ohms-law/) | Solves V = I × R for whichever value you pick, then prints a sheet of every calculation. Logic lives in the `OhmsLaw.Core` library, so the console and WPF front ends share it | enum + switch, `bool`/`out` Try-pattern input methods, do-while loop, `List` of `record struct`s, class library + project reference, a class that holds state |
| 01 | [`01-ohms-law/OhmsLaw.Wpf`](01-ohms-law/OhmsLaw.Wpf/) | The same solver in a window with an old green-terminal theme | WPF and XAML layout, styles and control templates in `App.xaml`, event handlers in code-behind, AutomationIds |
| 02 | [`02-double-dicer`](02-double-dicer/) | Double Dicer: shows the sign, exponent and mantissa bits of a double (IEEE 754), entered as numerator / denominator. Console and WPF front ends share the `SharpDicer.Core` library. Copied from the [doubledicer](https://github.com/fieldingzogg/doubledicer) repo | bit shifts and masks, tuple pattern matching, string ranges, `record struct`, WPF code-behind |

## Running

Open `cSHARPER.slnx` in Visual Studio. Right-click a project → **Set as Startup Project**, then press Run.

Each program's folder holds its projects side by side. Libraries like `OhmsLaw.Core` can't run on their own: set a front end as the startup project: `OhmsLaw.ConsoleApp` or `SharpDicer.ConsoleApp` (console), `OhmsLaw.Wpf` or `SharpDicer.Wpf` (window).

To run a window from the cSHARPER folder instead:

```powershell
dotnet run --project .\01-ohms-law\OhmsLaw.Wpf
```

```powershell
dotnet run --project .\02-double-dicer\SharpDicer.Wpf
```

Fill in the two boxes, then press the button (SOLVE or DICE) or Enter. In Ohm's law, pick what to solve for first. Errors show on the status line under the result. WPF only runs on Windows.

```
01-ohms-law/
├── OhmsLaw.ConsoleApp/  console front end: input and output only
├── OhmsLaw.Core/        engine library: Unit, Calculation, OhmsLawSolver, CalculationSheet
├── OhmsLaw.Wpf/         WPF front end: the window and its terminal theme
├── OhmsLaw.UiTests/     FlaUI + NUnit tests that drive the real window
└── tests/stress.ps1     pipes typed answers into the built exe and checks the output

02-double-dicer/
├── SharpDicer.ConsoleApp/  console front end
├── SharpDicer.Core/        engine library: DoubleDicer, DicedDouble, DoubleType
├── SharpDicer.UiTests/     FlaUI + NUnit tests that drive the real window; behaviors listed in TEST-MAP.md
└── SharpDicer.Wpf/         WPF front end, same terminal theme
```

## Testing

After building, from the cSHARPER folder:

```powershell
powershell -ExecutionPolicy Bypass -File .\01-ohms-law\tests\stress.ps1
```

All cases should be green. The script's exit code is the number of failures. It tests `OhmsLaw.ConsoleApp` only.

The Ohm's law window has FlaUI tests. Run them from **Test → Test Explorer** in Visual Studio, or:

```powershell
dotnet test .\01-ohms-law\OhmsLaw.UiTests
```

They open and close real windows, so they need a signed-in, unlocked desktop.

The double dicer has FlaUI tests in `02-double-dicer\SharpDicer.UiTests`. Run them from Test Explorer, or with:

```powershell
dotnet test .\02-double-dicer\SharpDicer.UiTests
```

Each behavior has a row in [TEST-MAP.md](02-double-dicer/SharpDicer.UiTests/TEST-MAP.md). A row is ticked once its test has passed and been seen failing when its behavior was broken. Rows still unticked are not yet covered.
