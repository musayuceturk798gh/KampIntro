// See https://aka.ms/new-console-template for more information
using System;

namespace Donguler
{
    class Program
    {
        static void Main(string[] args)
        {
            //array - dizi
            string[] kurslar = new string[] {"Yazılımcı Yetiştirme Kampı","Programlamaya başlangıç için temel kurs","Java" };


            for (int i = 0; i<kurslar.Length; i++)  //i += 2 de yazılabilir
            {
                Console.WriteLine(kurslar[i]);
            }
            Console.WriteLine("For bitti");
            foreach (string kurs in kurslar)
            {
                Console.WriteLine(kurs);
            }
            Console.WriteLine("Sayfa sonu - fooster");
        }
    }
}
