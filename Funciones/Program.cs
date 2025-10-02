// See https://aka.ms/new-console-template for more information
namespace Funciones
{
    class Program
    {
        static void Main(string[] args)
        {
            Venta venta1 = new Venta(100, DateTime.Now);
            Venta venta2 = new Venta(200, DateTime.Now);
            Console.WriteLine(venta1.GetInfo());
            Console.WriteLine(venta2.GetInfo());
            venta1.Show();
        }
    }
    class Venta
    {
        int total;
        DateTime date;

        public Venta(int total, DateTime date)
        {
            this.total = total;
            this.date = date;
        }
        public string GetInfo() 
        {
            return total +" "+ date.ToLongDateString();
        }
        public void Show() 
        {
            Console.WriteLine("Se realizó una venta");

        }
    }
}