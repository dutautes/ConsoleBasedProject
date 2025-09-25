using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBasedProject
{
    internal class LoopingDoWhile
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== BILANGAN GANJIL 1 - 50 ===\n");
            int i = 1; // mulai dari bil ganjil 1
            do
            {
                Console.Write($"{i} ");
                i += 2; // tambah 2 biar ttp ganjil
            } while (i <= 50);
            Console.WriteLine("\n\nProgram selesai. Tekan ENTER untuk keluar...");
            Console.ReadLine();
        }
    }
}
