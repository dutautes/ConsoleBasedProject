using System;

namespace ConsoleBasedProject
{
    internal class Nilai
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Masukan nilai siswa:");
            int nilai = Convert.ToInt32(Console.ReadLine());
            string predikat;

            if (nilai > 85)
                predikat = "A";
            else if (nilai > 75)
                predikat = "B";
            else if (nilai > 50)
                predikat = "C";
            else
                predikat = "Semangat belajarnya";

            Console.WriteLine("Predikat: " + predikat);
            Console.ReadKey();
        }
    }
}
