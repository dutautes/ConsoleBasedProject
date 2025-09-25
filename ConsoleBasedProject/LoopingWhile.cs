using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBasedProject
{
    internal class LoopingWhile
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== BILANGAN GENAP 1 - 50 ===\n");

            int i = 2; // pake 2 karena awalan genap 2
            while (i <= 50)
            {
                Console.Write($"{i} ");
                i += 2; // tambahkan 2 agar tetep genap 
            }
            Console.WriteLine("\n\nProgram selesai. Tekan ENTER untuk keluar...");
            Console.ReadLine();
        }
    }
}
