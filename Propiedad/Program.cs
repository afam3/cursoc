// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
namespace Propiedad
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("hola Aldo");

            Sale mySale = new Sale(100, DateTime.Now);
            mySale.Total = 10;
            Console.WriteLine(mySale.Total);
        }
        class Sale
        {
            private int total;
            DateTime date;

            public Sale(int total, DateTime date)
            {
                this.total = total;
                this.date = date;
            }

            public int Total
            {
                get
                {
                    return total;
                }
                set
                {
                    if (value < 0) value = 0;
                    total = value;
                }
            }
        }
    }
}
