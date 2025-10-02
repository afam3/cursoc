// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using System.Reflection.Metadata.Ecma335;

namespace Sobreescritura
{
    class Program
    {

        static void Main(string[] args)
        {
            B b = new B();
            Console.WriteLine(b.Hola());
            Venta venta = new Venta(10);
            venta.Add(2);
            venta.Add(3);
            Console.WriteLine(venta.GetTotal());

            VentaConImpuesto ventaConImpuesto = new VentaConImpuesto(10, 1.18m);
            ventaConImpuesto.Add(2);
            ventaConImpuesto.Add(3);
            Console.WriteLine(ventaConImpuesto.GetTotal());
        }
    }

    public class Venta
    {
        private decimal[] _monto;
        private int _n;
        private int _end;
        
        public Venta(int n)
        {
            _monto = new decimal[n];
            _n = n;
            _end = 0;
        }

        public void Add(decimal monto)
        {
            if (_end < _n)
            {
                //_monto[_end++] = monto;
                _monto[_end] = monto;
                _end++;
            }
        }
        public virtual decimal GetTotal()
        {
            decimal resul = 0;
            int i = 0;

            while (i < _monto.Length)
            {
                resul += _monto[i];
                i++;
            }
            return resul;
        }


    }

    public class VentaConImpuesto : Venta
    {
        private decimal _imp;
        public VentaConImpuesto(int n, decimal imp) : base(n) 
        {
            _imp = imp;
        }

        public override decimal GetTotal()
        {
            return base.GetTotal() * _imp;
        }
    }
    public class A
    {
        public virtual string Hola()
        {
            return "Hola soy A";
        }
    }
    public class B : A 
    {
        public override string Hola()
        {
            return base.Hola() + "Hola soy B";
        }
    }
}