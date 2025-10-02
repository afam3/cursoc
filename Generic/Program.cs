using System;

namespace Generic
{
    class Program
    {
        static void Main(string[] args)
        {
            MiLista<int> numeros = new MiLista<int>(10);
            numeros.Agregar(10);
            numeros.Agregar(6);
            MiLista<string> persona = new MiLista<string>(10);
            persona.Agregar("Aldo");

            MiLista<People> people = new MiLista<People>(5);
            people.Agregar(new People() { Name = "Juan", Country = "Peru" });
            people.Agregar(new People() { Name = "Pedro", Country = "Chile" });

            Console.WriteLine(numeros.GetString());
            Console.WriteLine(persona.GetString());

            Console.WriteLine(numeros.ObtenerElemento(11));
            Console.WriteLine(persona.ObtenerElemento(0));

            Console.WriteLine(people.GetString());
        }
    }

    public class People
    {
        public string Name { get; set; }
        public string Country { get; set; }

        public override string ToString()
        {
            return $"Nombre: {Name}, Pais: {Country}";
        }
    }

    public class MiLista <T>
    {
        private T[] _elementos;
        private int _index = 0;

        public MiLista(int n)
        {
            _elementos = new T[n];
        }

        public void Agregar(T e)
        {
            if (_index < _elementos.Length)
            {
                _elementos[_index] = e;
                _index++;
            }
        }
        public T ObtenerElemento(int i)
        {
            if (i <= _index && i >= 0)
            {
                return _elementos[i];
            }
            return default(T);
        }
        public string GetString()
        {
            int i = 0;
            string result = "";
            while (i < _index)
            {
                result += _elementos[i].ToString() + "|";
                i++;
            }
            return result;

        }

    }
}