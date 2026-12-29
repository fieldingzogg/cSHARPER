
using OhmsLaw.Core;

namespace OhmsLaw.ConsoleApp
{

    class Program
    {

        // constants 
        const string uniprompt = ("Enter Variable to solve for (V/I/R): ");
        const string vprompt = ("Enter Voltage in Volts: ");
        const string iprompt = ("Enter Current in Amperes: ");
        const string rprompt = ("Enter Resistance in Ohms: ");
        const string moreprompt = ("More data to process? (y/n): ");


        // Unit, Calculation, OhmsLawSolver and CalculationSheet live in the OhmsLaw.Core engine library


        // Reads one line of input. If the input has ended (ReadLine returns null:
        // Ctrl+Z, or a test that runs out of answers), throws EndOfStreamException,
        // which Main catches to end the session cleanly.
        public static string ReadLineOrStop()
        {
            string? line = Console.ReadLine();

            if (line == null)
            {
                throw new EndOfStreamException();
            }

            return line;
        }


        //should store a double recieved from user. use smart chekcing 
        public static bool ReadDouble(string prompt, out double value)
        {
            Console.Write(prompt);

            string textdouble = ReadLineOrStop();

            // IsFinite rejects "NaN", "Infinity" and "-Infinity", which TryParse accepts
            return double.TryParse(textdouble, out value) && double.IsFinite(value);
        }


        public static bool ReadUnit(string prompt, out Unit selected)
        {
            Console.Write(prompt);

            string unit = ReadLineOrStop().Trim().ToUpper();

            // only the letters themselves: Enum.TryParse would also accept "1" or "V,I"
            switch (unit)
            {
                case "V": selected = Unit.V; return true;
                case "I": selected = Unit.I; return true;
                case "R": selected = Unit.R; return true;
                default:  selected = default; return false;
            }
        }


        // y/yes -> yes = true, n/no -> yes = false; returns false for anything else
        public static bool ReadYesNo(string prompt, out bool yes)
        {
            Console.Write(prompt);

            string answer = ReadLineOrStop().Trim().ToLower();

            yes = answer == "y" || answer == "yes";

            return yes || answer == "n" || answer == "no";
        }


        // the message to show when TrySolve fails
        public static string SolveErrorMessage(SolveError error, Unit solvedFor)
        {
            switch (error)
            {
                case SolveError.DivideByZero:
                    return solvedFor == Unit.I
                        ? "Resistance can't be 0 when solving for current. Skipping this calculation."
                        : "Current can't be 0 when solving for resistance. Skipping this calculation.";
                case SolveError.NegativeResistance:
                    return "Resistance came out negative (V and I have opposite signs). Skipping this calculation.";
                default:
                    return "Result is too large to calculate. Skipping this calculation.";
            }
        }


        public static void PrintSheet(CalculationSheet sheet)
        {
            Console.WriteLine();
            Console.WriteLine("=== Calculation sheet ===");

            foreach (Calculation calc in sheet.Calculations)
            {
                Console.WriteLine($"Calc {calc.Number}: {calc.Operation}");
                Console.WriteLine($"    V = {calc.V} V");
                Console.WriteLine($"    I = {calc.I} A");
                Console.WriteLine($"    R = {calc.R} ohms");
            }
        }




        public static void Main(string[] args)
        {
            double V;
            double I;
            double R;

            Unit selection;
            bool more;
            CalculationSheet sheet = new CalculationSheet();


            try
            {
                do
                {
                    while (!ReadUnit(uniprompt, out selection))
                    {
                        Console.WriteLine("Invalid choice, try again.");
                    }

                    switch (selection)
                    {
                        case Unit.V:
                        {
                            while (!ReadDouble(iprompt, out I))
                            {
                                Console.WriteLine("Not a number, try again.");
                            }
                            while (!ReadDouble(rprompt, out R) || R < 0)
                            {
                                Console.WriteLine(R < 0 ? "Resistance can't be negative, try again." : "Not a number, try again.");
                            }

                            if (!OhmsLawSolver.TrySolve(Unit.V, 0, I, R, out Calculation calc, out SolveError error))
                            {
                                Console.WriteLine(SolveErrorMessage(error, Unit.V));
                                break;
                            }

                            Console.WriteLine($"Your result in Volts is {calc.V} V");
                            sheet.Add(calc);

                            break;
                        }

                        case Unit.I:
                        {
                            while (!ReadDouble(vprompt, out V))
                            {
                                Console.WriteLine("Not a number, try again.");
                            }
                            while (!ReadDouble(rprompt, out R) || R < 0)
                            {
                                Console.WriteLine(R < 0 ? "Resistance can't be negative, try again." : "Not a number, try again.");
                            }

                            if (!OhmsLawSolver.TrySolve(Unit.I, V, 0, R, out Calculation calc, out SolveError error))
                            {
                                Console.WriteLine(SolveErrorMessage(error, Unit.I));
                                break;
                            }

                            Console.WriteLine($" your result in ampers is :{calc.I} A");
                            sheet.Add(calc);

                            break;
                        }

                        case Unit.R:
                        {
                            while (!ReadDouble(vprompt, out V))
                            {
                                Console.WriteLine("Not a number, try again.");
                            }
                            while (!ReadDouble(iprompt, out I))
                            {
                                Console.WriteLine("Not a number, try again.");
                            }

                            if (!OhmsLawSolver.TrySolve(Unit.R, V, I, 0, out Calculation calc, out SolveError error))
                            {
                                Console.WriteLine(SolveErrorMessage(error, Unit.R));
                                break;
                            }

                            Console.WriteLine($"Your result in Ohms is: {calc.R}");
                            sheet.Add(calc);

                            break;
                        }
                    }

                    while (!ReadYesNo(moreprompt, out more))
                    {
                        Console.WriteLine("Please answer y or n.");
                    }
                } while (more);
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine();
                Console.WriteLine("Input ended.");
            }

            if (sheet.Count >= 2)
            {
                PrintSheet(sheet);
            }

        }
    }
}
