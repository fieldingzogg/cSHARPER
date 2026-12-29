using SharpDicer.Core;

namespace SharpDicer.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Double Dicer - IEEE 754 Inspector");

            List<double> inputs = new List<double>();
            string runitback;

            try
            {
                do
                {
                    double numerator = ReadDouble("Enter numerator: ");
                    double denominator = ReadDouble("Enter denominator: ");
                    inputs.Add(numerator / denominator);

                    Console.Write(" More? (y/n): ");
                    runitback = ReadLineOrStop();
                } while (runitback.Trim().ToLower() == "y");
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine();
                Console.WriteLine("Input ended.");
            }

            Console.WriteLine();
            foreach (double value in inputs)
            { 
                PrintReport(DoubleDicer.Dice(value));
                Console.WriteLine();

            }
        }

        // Reads one line of input. If the input has ended (ReadLine returns null:
        // Ctrl+Z, or a test that runs out of answers), throws EndOfStreamException,
        // which Main catches to stop asking and print the reports so far.
        static string ReadLineOrStop()
        {
            string? line = Console.ReadLine();

            if (line == null)
            {
                throw new EndOfStreamException();
            }

            return line;
        }

        static double ReadDouble(string prompt)
        {
            double value;
            Console.Write(prompt);

            while (!double.TryParse(ReadLineOrStop(), out value))
            {
                Console.Write("Not a number, try again: ");
            }

            return value;
        }
        static void PrintReport(DicedDouble d)
        {
            string b = d.Bits.ToString("B64");

            Console.WriteLine(new string('-', 80));
            Console.WriteLine($" Value    : {d.Value}");
            Console.WriteLine($" Type     : {d.Type}");
            Console.WriteLine($" Hex      : 0x{d.Bits:X16}");
            Console.WriteLine($" Bits     : {b[..1]} {b[1..12]} {b[12..]}");
            Console.WriteLine($"            S {"E",-11} M");
            Console.WriteLine($" Sign     : {d.Sign}");
            Console.WriteLine($" Exponent : {d.Exponent}");
            Console.WriteLine($" Mantissa : {d.Mantissa}");
           
        }
    }
}