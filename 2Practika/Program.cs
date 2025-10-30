using System;
using MyLibrary;  // подключаем нашу DLL

namespace MyApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();
            int result = calc.Add(5, 7);

            Console.WriteLine($"5 + 7 = {result}");
            Console.ReadLine();
        }
    }
}

