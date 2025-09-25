using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBasedProject
{
    internal class LoopingFor
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== TABEL PERKALIAN 1 - 10 ===\n");

            for (int i = 1; i <= 10; i++) // baris
            {
                for (int j = 1; j <= 10; j++) // kolom
                {
                    Console.Write($"{i * j,4}"); // ,4 = lebar 4 spasi biar rata
                }
                Console.WriteLine(); // ganti baris setelah 1 baris selesai
            }

            Console.WriteLine("\nTekan ENTER untuk keluar...");
            Console.ReadLine();
        }
    }
}
