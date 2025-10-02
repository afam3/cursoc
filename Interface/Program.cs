using System;

namespace Interface
{
    class Program
    {

        static void Main(string[] args)
        {
            //Console.WriteLine("hi hi ");
            Tiburon[] tiburon = new Tiburon[]
            {
                new Tiburon("Tiburpmsin", 56),
                new Tiburon("Jaws", 65)
            };

            IPez[] pez = new IPez[]
            {
                new Sirena(100),
                new Tiburon("Tiburoncin",56)
            };

            ShowPez(tiburon);
            ShowAnimal(tiburon);
            ShowPez(pez);

        }

        public class Sirena : IPez
        {
            public int Velocidad { get; set; }

            public string Nadar()
            {
                return $"La sirena nada a {Velocidad} Km/h";
            }
            public  Sirena(int Velocidad)
            {
                this.Velocidad = Velocidad;
            }
        }
        public static void ShowAnimal(IAnimal[] animal)
        {
            Console.WriteLine(" - Mostramos los animales --");
            int i = 0;
            while (i < animal.Length)
            {
                Console.WriteLine(animal[i++].Nombre);
                //i++;
            }
        }
        public static void ShowPez(IPez[] pez)
        {
            Console.WriteLine(" - Mostramos los peces --");
            int i = 0;
            while (i < pez.Length)
            {
                Console.WriteLine(pez[i++].Nadar());
                //i++;
            }
        }

        public class Tiburon : IAnimal, IPez
        {
            public string Nombre { get; set; }

            public int Velocidad { get; set; }

            public Tiburon(string Nombre, int Velocidad)
            {
                this.Nombre = Nombre;
                this.Velocidad = Velocidad;
            }

            public string Nadar()
            {
                return $"{Nombre} Nada {Velocidad} Km/h";
            }
        }

        public interface IAnimal
        {
            public string Nombre { get; set; }
        }

        public interface IPez
        {
            public int Velocidad { get; set; }

            public string Nadar();

        }
        
    }
}