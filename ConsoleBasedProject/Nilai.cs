using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBasedProject
{
    internal class Nilai
    {
        public Nilai()
        {
            Console.WriteLine("masukan nilai siswa");
            int nilai = Convert.ToInt32(Console.ReadLine());
            string predikat;

            if (nilai > 85)
                predikat = "A";
            else if (nilai > 75)
                predikat = "B";
            else if (nilai > 50)
                predikat = "C";
            else
                predikat = "semangat belajarnya";

            Console.WriteLine(predikat);
        }
    }
}
