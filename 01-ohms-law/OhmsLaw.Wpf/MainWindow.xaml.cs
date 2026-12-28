using System.Windows;
using OhmsLaw.Core;

namespace OhmsLaw.Wpf
{
    // The window reads the boxes and shows the answer. The math is in OhmsLaw.Core.
    public partial class MainWindow : Window
    {
        private readonly CalculationSheet sheet = new CalculationSheet();

        private Unit solveFor;

        // the two known values, in the order their boxes appear
        private Unit firstUnit;
        private Unit secondUnit;


        public MainWindow()
        {
            InitializeComponent();

            // Set here, not in the XAML: this fires Unit_Checked, which needs
            // the labels and boxes to exist already.
            VoltageRadio.IsChecked = true;
        }


        // runs when any of the three radio buttons gets selected
        private void Unit_Checked(object sender, RoutedEventArgs e)
        {
            if (sender == VoltageRadio)
            {
                solveFor = Unit.V;
                firstUnit = Unit.I;
                secondUnit = Unit.R;
            }
            else if (sender == CurrentRadio)
            {
                solveFor = Unit.I;
                firstUnit = Unit.V;
                secondUnit = Unit.R;
            }
            else
            {
                solveFor = Unit.R;
                firstUnit = Unit.V;
                secondUnit = Unit.I;
            }

            FirstLabel.Text = InputLabel(firstUnit);
            SecondLabel.Text = InputLabel(secondUnit);

            // the old numbers belong to the old labels, so start fresh; the sheet stays
            FirstInput.Clear();
            SecondInput.Clear();
            ResultText.Text = "";
            StatusText.Text = "READY";
        }


        private void Solve_Click(object sender, RoutedEventArgs e)
        {
            if (!ReadDouble(FirstInput.Text, out double first))
            {
                ShowError($"{firstUnit} IS NOT A NUMBER");
                return;
            }
            if (!ReadDouble(SecondInput.Text, out double second))
            {
                ShowError($"{secondUnit} IS NOT A NUMBER");
                return;
            }

            // Put each number in its place. The one being solved for stays 0; TrySolve ignores it.
            double v = 0;
            double i = 0;
            double r = 0;

            switch (solveFor)
            {
                case Unit.V: i = first; r = second; break;
                case Unit.I: v = first; r = second; break;
                case Unit.R: v = first; i = second; break;
            }

            if (!OhmsLawSolver.TrySolve(solveFor, v, i, r, out Calculation calc, out SolveError error))
            {
                ShowError(SolveErrorMessage(error, solveFor));
                return;
            }

            calc = sheet.Add(calc);

            string line = SheetLine(calc);
            SheetList.Items.Add(line);
            SheetList.ScrollIntoView(line);

            ResultText.Text = ResultLine(calc);
            StatusText.Text = "OK";
        }


        // shows the error and removes the old result, so it can't be mistaken for a new answer
        private void ShowError(string message)
        {
            ResultText.Text = "";
            StatusText.Text = $"ERR: {message}";
        }


        // the message to show when TrySolve fails
        private static string SolveErrorMessage(SolveError error, Unit solvedFor)
        {
            switch (error)
            {
                case SolveError.DivideByZero:
                    return solvedFor == Unit.I
                        ? "R CANNOT BE 0 WHEN SOLVING FOR I"
                        : "I CANNOT BE 0 WHEN SOLVING FOR R";
                case SolveError.NegativeResistance:
                    return solvedFor == Unit.R
                        ? "R CAME OUT NEGATIVE (V AND I HAVE OPPOSITE SIGNS)"
                        : "R CANNOT BE NEGATIVE";
                default:
                    return "RESULT IS TOO LARGE";
            }
        }


        // same rule as the console app: IsFinite rejects "NaN" and "Infinity", which TryParse accepts
        private static bool ReadDouble(string text, out double value)
        {
            return double.TryParse(text, out value) && double.IsFinite(value);
        }


        private static string InputLabel(Unit unit) => unit switch
        {
            Unit.V => "> VOLTAGE V (VOLTS):",
            Unit.I => "> CURRENT I (AMPERES):",
            _      => "> RESISTANCE R (OHMS):"
        };


        private static string ResultLine(Calculation calc) => calc.SolvedFor switch
        {
            Unit.V => $"> RESULT: V = {calc.V} V",
            Unit.I => $"> RESULT: I = {calc.I} A",
            _      => $"> RESULT: R = {calc.R} OHMS"
        };


        // one entry on the sheet, laid out like the console app's sheet
        private static string SheetLine(Calculation calc)
        {
            return $"CALC {calc.Number}: {calc.Operation}\n" +
                   $"    V = {calc.V} V\n" +
                   $"    I = {calc.I} A\n" +
                   $"    R = {calc.R} OHMS";
        }
    }
}
