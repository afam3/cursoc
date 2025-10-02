
namespace Arreglos
{
    class Program
    {
        private static void Main(String[] args)
        {

            string[] amigos = new string[7];
            amigos[0] = "Aldo";

            string[] NameCompleto = new string[6] {
                "aldo",
                "Frank",
                "Armando",
                "Manosalva",
                "Escobar",
                null
            };

            Console.WriteLine(amigos[0]);

            int index = 0;
            while (index < NameCompleto.Length) 
            {
                Console.WriteLine(NameCompleto[index]);
                index++;
            }
        }
    }
}