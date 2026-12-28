
namespace exc1
{

    class Program
    {

        // constants 
        const string uniprompt = ("Enter Variable to solve for (V/I/R): ");
        const string vprompt = ("Enter Voltage in Volts: ");
        const string iprompt = ("Enter Current in Amperes: ");
        const string rprompt = ("Enter Resistance in Ohms: ");
        const string moreprompt = ("More data to process? (y/n): ");


        //enum-switch
        public enum Unit { V, I, R };

        // one finished calculation, kept for the summary sheet
        public record struct Calculation(int Number, Unit SolvedFor, double V, double I, double R);


        //should store a double recieved from user. use smart chekcing 
        public static bool ReadDouble(string prompt, out double value)
        {
            Console.Write(prompt);

            string? textdouble = Console.ReadLine();

            return double.TryParse(textdouble, out value);
        }


        public static bool ReadUnit(string prompt, out Unit selected)
        {
            Console.Write(prompt);

            string? unit = Console.ReadLine();

            return Enum.TryParse(unit, true, out selected)
                   && Enum.IsDefined(selected);
        }


        // y/yes -> yes = true, n/no -> yes = false; returns false for anything else
        public static bool ReadYesNo(string prompt, out bool yes)
        {
            Console.Write(prompt);

            string? answer = Console.ReadLine()?.Trim().ToLower();

            yes = answer == "y" || answer == "yes";

            return yes || answer == "n" || answer == "no";
        }


        public static void PrintSheet(List<Calculation> sheet)
        {
            Console.WriteLine();
            Console.WriteLine("=== Calculation sheet ===");

            foreach (Calculation calc in sheet)
            {
                string operation = calc.SolvedFor switch
                {
                    Unit.V => "V = I * R",
                    Unit.I => "I = V / R",
                    _      => "R = V / I"
                };

                Console.WriteLine($"Calc {calc.Number}: {operation}");
                Console.WriteLine($"    V = {calc.V} V");
                Console.WriteLine($"    I = {calc.I} A");
                Console.WriteLine($"    R = {calc.R} ohms");
            }
        }




        //should return a Unit V, I or R, of int. feeds into switch


        public static void Main(string[] args)
        {
            double V;
            double I;
            double R;

            Unit selection;
            bool more;
            List<Calculation> sheet = new List<Calculation>();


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
                      
                            while (!ReadDouble(rprompt, out R))
                            {
                                Console.WriteLine("Not a number, try again.");
                            }
                        
                            double answer = I * R; 
                        
                            Console.WriteLine($"Your result in Volts is {answer} V");
                            sheet.Add(new Calculation(sheet.Count + 1, Unit.V, answer, I, R));
                        
                            break;
                    }
                
                    case Unit.I:
                    {
                           while(! ReadDouble(vprompt, out V))
                            {
                                Console.WriteLine("Not a number, try again.");
                            }
                            while (!ReadDouble(rprompt, out R))
                            {
                                Console.WriteLine("Not a number, try again.");
                            }

                            if (R == 0)
                            {
                                Console.WriteLine("Resistance can't be 0 when solving for current. Skipping this calculation.");
                                break;
                            }

                            double answer = V / R;

                            Console.WriteLine($" your result in ampers is :{answer} A");
                            sheet.Add(new Calculation(sheet.Count + 1, Unit.I, V, answer, R));
                        
                            break; 

                    }
                
                    case Unit.R:
                        {
                            while(!ReadDouble(vprompt, out V))
                            {
                                Console.WriteLine("Not a number, try again.");
                            }
                            while (!ReadDouble(iprompt, out I))
                            {
                                Console.WriteLine("Not a number, try again.");
                            }

                            if (I == 0)
                            {
                                Console.WriteLine("Current can't be 0 when solving for resistance. Skipping this calculation.");
                                break;
                            }

                            double answer = V / I;
                        
                            Console.WriteLine($"Your result in Ohms is: {answer}");
                            sheet.Add(new Calculation(sheet.Count + 1, Unit.R, V, I, answer));
                        
                            break; 
                        }
                }

                while (!ReadYesNo(moreprompt, out more))
                {
                    Console.WriteLine("Please answer y or n.");
                }
            } while (more);

            if (sheet.Count >= 2)
            {
                PrintSheet(sheet);
            }

        }
    }
}
    
