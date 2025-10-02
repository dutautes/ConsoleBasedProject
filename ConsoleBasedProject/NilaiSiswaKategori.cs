using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBasedProject
{
    internal class NilaiSiswaKategori
    {
        public static void Main(string[] args)
        {
            Console.Write("Masukan jumlah siswa: ");
            int jumlah = int.Parse(Console.ReadLine());

            int[] nilai = new int[jumlah];

            for (int i = 0; i < jumlah; i++)
            {
                Console.Write($"Masukan nilai siswa ke-{i + 1}: ");
                nilai[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine($"\n=== Daftar Nilai Siswa ===");
            foreach (int n in nilai)
            {
                Console.WriteLine(n);
            }

            Console.WriteLine($"\nRata-Rata: {nilai.Average():F2}");
            Console.WriteLine($"Nilai tertinggi: {nilai.Max()}");
            Console.WriteLine($"Nilai terendah : {nilai.Min()}");

            Console.WriteLine($"\n=== Hasil Kategori Siswa ===");
            foreach (int n in nilai)
            {
                string kategori = "";
                if (n >= 85) kategori = "A";
                else if (n >= 70) kategori = "B";
                else if (n >= 55) kategori = "C";
                else kategori = "D";

                Console.WriteLine($"Nilai {n} -> Kategori {kategori}");
            }

            Console.ReadLine();
        }
        
    }
}
