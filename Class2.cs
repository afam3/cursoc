using System;

namespace Generic
{
    class Program
    {
        static void Main(string[] args)
        {
            MiLista numeros = new MiLista();
            numeros.Agregar(10);
            numeros.Agregar(6);
            console.WriteLine(numeros.ObtenerElemento(11);
        }
    }

    public class MiLista
    {
        private int[] _elementos;
        private int[] _index = 0;

        public MiLista(int n)
        {
            _elementos = new int[n];
        }

        public void Agregar(int e)
        {
            if (_index < _elementos.length)
            {
                _elementos[_index] = e;
                _index++;
            }
        }
        public int ObtenerElemento(int i)
        {
            if (i <= _index && i >= 0)
            {
                return _elementos[i];
            }
            return null;
        }

    }
}