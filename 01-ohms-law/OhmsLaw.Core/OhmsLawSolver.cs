namespace OhmsLaw.Core
{
    // which value to solve for
    public enum Unit { V, I, R }

    // one finished calculation
    public record struct Calculation(int Number, Unit SolvedFor, double V, double I, double R)
    {
        // which formula was used, e.g. "V = I * R"
        public string Operation => SolvedFor switch
        {
            Unit.V => "V = I * R",
            Unit.I => "I = V / R",
            _      => "R = V / I"
        };
    }

    // The Ohm's law engine: pure math, no Console.
    // The console app uses it today; a WPF window will use the same code later.
    public static class OhmsLawSolver
    {
        // Solves for `solveFor` using the other two values. The value being solved for is ignored.
        // Returns false (and a default result) when the divisor is 0:
        // R when solving for I, or I when solving for R.
        // Number is left at 0; CalculationSheet assigns it.
        public static bool TrySolve(Unit solveFor, double v, double i, double r, out Calculation result)
        {
            switch (solveFor)
            {
                case Unit.V:
                    result = new Calculation(0, Unit.V, i * r, i, r);
                    return true;

                case Unit.I:
                    if (r == 0)
                    {
                        result = default;
                        return false;
                    }
                    result = new Calculation(0, Unit.I, v, v / r, r);
                    return true;

                case Unit.R:
                    if (i == 0)
                    {
                        result = default;
                        return false;
                    }
                    result = new Calculation(0, Unit.R, v, i, v / i);
                    return true;

                default:
                    result = default;
                    return false;
            }
        }
    }
}
