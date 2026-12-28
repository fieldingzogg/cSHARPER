using System.Windows;
using SharpDicer.Core;

namespace SharpDicer.Wpf
{
    // The window reads the boxes and shows the report. The bit work is in SharpDicer.Core.
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }


        private void Dice_Click(object sender, RoutedEventArgs e)
        {
            // Unlike the Ohm's law window, "NaN" and "Infinity" are allowed:
            // they are real doubles and worth inspecting. So is dividing by 0.
            if (!double.TryParse(NumeratorInput.Text, out double numerator))
            {
                ShowError("NUMERATOR IS NOT A NUMBER");
                return;
            }
            if (!double.TryParse(DenominatorInput.Text, out double denominator))
            {
                ShowError("DENOMINATOR IS NOT A NUMBER");
                return;
            }

            DicedDouble diced = DoubleDicer.Dice(numerator / denominator);

            string report = Report(SheetList.Items.Count + 1, numerator, denominator, diced);
            SheetList.Items.Add(report);
            SheetList.ScrollIntoView(report);

            ResultText.Text = $"> RESULT: {diced.Value} ({TypeName(diced)})";
            StatusText.Text = "OK";
        }


        // shows the error and removes the old result, so it can't be mistaken for a new answer
        private void ShowError(string message)
        {
            ResultText.Text = "";
            StatusText.Text = $"ERR: {message}";
        }


        private static string TypeName(DicedDouble d) => d.Type.ToString().ToUpperInvariant();


        // one entry on the sheet, laid out like the console app's report
        private static string Report(int number, double numerator, double denominator, DicedDouble d)
        {
            string b = d.Bits.ToString("B64");

            return $"DICE {number}: {numerator} / {denominator}\n" +
                   $"    VALUE    : {d.Value}\n" +
                   $"    TYPE     : {TypeName(d)}\n" +
                   $"    HEX      : 0x{d.Bits:X16}\n" +
                   // 1 sign bit, 11 exponent bits, 52 mantissa bits
                   $"    BITS     : {b[..1]} {b[1..12]} {b[12..]}\n" +
                   $"               S {"E",-11} M\n" +
                   $"    SIGN     : {d.Sign}\n" +
                   $"    EXPONENT : {d.Exponent}\n" +
                   $"    MANTISSA : {d.Mantissa}";
        }
    }
}
