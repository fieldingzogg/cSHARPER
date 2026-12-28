namespace OhmsLaw.Core
{
    // which value to solve for
    public enum Unit { V, I, R }

    // why TrySolve failed (None when it succeeded)
    public enum SolveError { None, DivideByZero, ResultTooLarge, NegativeResistance }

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
        // Returns false (with a default result) and says why in `error`:
        //   DivideByZero   - R is 0 when solving for I, or I is 0 when solving for R
        //   ResultTooLarge - the answer is too big for a double (it would be infinity)
        //   NegativeResistance - R is negative (given, or V and I had opposite signs)
        // Number is left at 0; CalculationSheet assigns it.
        public static bool TrySolve(Unit solveFor, double v, double i, double r,
                                    out Calculation result, out SolveError error)
        {
            switch (solveFor)
            {
                case Unit.V:
                    result = new Calculation(0, Unit.V, i * r, i, r);
                    break;

                case Unit.I:
                    if (r == 0)
                    {
                        return Fail(SolveError.DivideByZero, out result, out error);
                    }
                    result = new Calculation(0, Unit.I, v, v / r, r);
                    break;

                case Unit.R:
                    if (i == 0)
                    {
                        return Fail(SolveError.DivideByZero, out result, out error);
                    }
                    result = new Calculation(0, Unit.R, v, i, v / i);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(solveFor));
            }

            if (!double.IsFinite(result.V) || !double.IsFinite(result.I) || !double.IsFinite(result.R))
            {
                return Fail(SolveError.ResultTooLarge, out result, out error);
            }

            // negative V and I are fine (polarity/direction); negative R isn't physical
            if (result.R < 0)
            {
                return Fail(SolveError.NegativeResistance, out result, out error);
            }

            error = SolveError.None;
            return true;
        }

        // sets the "failed" outputs in one place
        private static bool Fail(SolveError reason, out Calculation result, out SolveError error)
        {
            result = default;
            error = reason;
            return false;
        }
    }
}
