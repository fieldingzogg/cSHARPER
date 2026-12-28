
namespace exc1
{

    class Program
    {

        // constants 
        const string uniprompt = ("Enter Variable to solve for:   (V/I/R)");
        const string vprompt = ("Enter Voltage in Volts");
        const string iprompt = ("Enter Current in Amperes");
        const string rprompt = ("Enter Resistance in Ohms");


        //enum-switch
        public enum Unit { V, I, R };


        //should store a double recieved from user. use smart chekcing 
        public static bool ReadDouble(string prompt, out double value)
        {
            value = 0;
            bool ok = false;

            Console.WriteLine(prompt);

            string? textdouble = Console.ReadLine();

            ok = double.TryParse(textdouble, out value);

            if (ok) { return true; }
            else { return false; }
        }


        public static bool ReadUnit(string prompt, out Unit selected)
        {
            bool ok = false;
            selected = 0;

            Console.WriteLine(prompt);

            string? unit = Console.ReadLine();

            ok = Enum.TryParse(unit, out selected);

            if (ok) { return true; }
            else return false;
        }




        //should return a Unit V, I or R, of int. feeds into switch


        public static void Main(string[] args)
        {
            double V;
            double I;
            double R;

            Unit selection;


            while (!ReadUnit(uniprompt, out selection))
            {
                ReadUnit(uniprompt, out selection);
            }

            switch (selection)
            {
                case Unit.V:
                {
                        while (!ReadDouble(iprompt, out I))
                        {
                            ReadDouble(iprompt, out I);
                        }
                      
                        while (!ReadDouble(rprompt, out R))
                        {
                            ReadDouble(rprompt, out R);
                        }
                        
                        double answer = I * R; 
                        
                        Console.WriteLine($"Your result in Volts is {answer} V");
                        
                        return;
                }
                
                case Unit.I:
                {
                       while(! ReadDouble(vprompt, out V))
                        {
                            ReadDouble(vprompt, out V);
                        }
                        while (!ReadDouble(rprompt, out R))
                        {
                            ReadDouble(rprompt, out R);
                        }

                        double answer = V / R;

                        Console.WriteLine($" your result in ampers is :{answer} A");
                        
                        return; 

                }
                
                case Unit.R:
                    {
                        while(!ReadDouble(vprompt, out V))
                        {
                            ReadDouble(vprompt, out V);
                        }
                        while (!ReadDouble(iprompt, out I))
                        {
                            ReadDouble(iprompt, out I);
                        }

                        double answer = V / I;
                        
                        Console.WriteLine($"Your result in Ohms is: {answer}");
                        
                        return; 
                    }
            }

        }
    }
}
    
