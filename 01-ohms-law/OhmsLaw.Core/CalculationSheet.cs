namespace OhmsLaw.Core
{
    // The list of finished calculations for one session.
    // It keeps data (the list) between calls, so it's a normal class you create
    // with `new CalculationSheet()`, not a static class.
    public class CalculationSheet
    {
        private readonly List<Calculation> calculations = new List<Calculation>();

        // how many calculations are on the sheet
        public int Count => calculations.Count;

        // read-only view of the calculations, in order
        public IReadOnlyList<Calculation> Calculations => calculations;

        // Numbers the calculation (1, 2, 3, ...), stores it, and returns the numbered copy.
        public Calculation Add(Calculation calc)
        {
            Calculation numbered = calc with { Number = calculations.Count + 1 };
            calculations.Add(numbered);
            return numbered;
        }
    }
}
