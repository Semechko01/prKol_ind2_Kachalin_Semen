using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace prKol_ind2_Kachalin_Semen
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите название файла: ");
            string name = Console.ReadLine();
            if (File.Exists(name))
            {
                string[] file = File.ReadAllLines(name);
                var gg = file.Where(t => Char.IsUpper(t[0]) && Char.IsLetter(t[0]));
                var gg2 = file.Where(t => Char.IsLetter(t[0])&& !Char.IsUpper(t[0]));
                var all = gg.Concat(gg2);
                foreach (var g in all) Console.WriteLine(g);
            }
            else
            {
                Console.WriteLine("Такого файла нету");
            }
        }
    }
}
