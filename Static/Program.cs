using System.Reflection.Metadata.Ecma335;

namespace Sobreescritura
{
    class Program
    {

        static void Main(string[] args)
        {
            People Aldo = new People()
            {
                Name = "Aldo",
                Age = 41
            };
            People Frank = new People()
            {
                Name = "Frank",
                Age = 41
            };
            Console.WriteLine(People.Count);
            Console.WriteLine(People.GetCount());
        }
    }
    
    public class People
    {
        public static int Count = 0;

        public string Name { get; set; }
        public int Age { get; set; }
        public People()
        {
            Count++;
        }

        public static string GetCount() 
        {
            return $"Esta clase es utilizado {Count} veces"; 
        }
    }
}
