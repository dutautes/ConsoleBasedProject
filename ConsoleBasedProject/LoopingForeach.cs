using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBasedProject
{
    internal class LoopingForeach
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== DAFTAR NAMA SISWA ===\n");
            // membuat array nama siswa
            string[] siswa = { "Asep", "Budi", "Citra", "Dedi", "Eka" };
            // menggunakan foreach untuk menampilkan semua nama
            foreach (string nama in siswa)
            {
                Console.WriteLine($"- {nama}");
            }
            Console.WriteLine("\nProgram selesai. Tekan ENTER untuk keluar...");
            Console.ReadLine();
        }
    }
}
