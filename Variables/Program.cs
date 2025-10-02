// See https://aka.ms/new-console-template for more information


namespace Variables
{
    class Program
    {
        static void Main(string[] args)
        {
            string hija1 = "Pia";
            string hija2 = "Marya";
            string hija3 = "Alba";
            string hija4 = "Lupe";


            Console.WriteLine("Mi Hijas: " + " " + hija1 + " " + hija2 + " " + hija3 + " " + hija4);
            Show();
            Cuarto("Pia", "Marya");
            bool m = AsignacionCuarto("Pia", "Marya");
            Console.WriteLine("Asignacion de Cuarto" + " " + m);
        }
        static void VistaCuarto(string name, string hija)
        {
            Console.WriteLine();
        }
        static void Cuarto(string hija1, string hija2)
        {
            if (hija1 == "Pia" &&  hija2 == "Marya")
            {
                Console.WriteLine("Le corresponde cuarto 1");
            }
            else
            {
                if(hija1 == "Alba" && hija2 == "Lupe")
                {
                    Console.WriteLine("Le corresponde cuarto 2");
                }
                else
                {
                    Console.WriteLine("No les corresponde cuarto juntas");
                }
            }
        }
        static void Show()
        {
            Console.WriteLine("hola");
        }

        static bool AsignacionCuarto(string hija1, string hija2)
        {
            if ( hija1 == "Pia" && hija2 == "Marya")
            {
                return true;
            }
            else
            {
                if (hija1 == "Alba" && hija2 == "Lupe")
                {
                    return true;
                }
                else { 
                    return false;
                }
            }
        }

    }
}
