// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using System;

namespace Herencia
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("hola afame");
            Doctor doctor1 = new Doctor("Juan", 40, "cardiologo");
            Programador programador1 = new Programador("Aldo",41,"C#");
            Console.WriteLine(doctor1.GetInfo());
            Console.WriteLine(doctor1.GetData());
            Console.WriteLine(programador1.GetData());
        }

        class People
        {
            private string _name;
            private int _age;

            public People(string name, int age)
            {
                _name = name;
                _age = age; 
            }

            public string GetInfo()
            {
                return _name + " " + _age;
            }
        }

        class Doctor : People
        {
            private string _speciality;
            public Doctor(string name, int age, string speciality) : base(name, age)
            {
                _speciality = speciality;
            }

            public string GetData() 
            {
                return GetInfo() + " " + _speciality;
            }
        }

        class Programador : People
        {
            private string _lenguaje;

            public Programador(string name, int age, string lenguaje) : base(name, age)
            {
                _lenguaje = lenguaje;
            }
            
            public string GetData() 
            {
                return GetInfo() + " " + _lenguaje;
            }
        }
     }
}

