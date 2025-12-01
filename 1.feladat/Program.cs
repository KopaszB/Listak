using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> szamok = new List<int>(); //lista definiálása
            
            //lista feltöltése konzlról
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"{i+1}. elem = ");
                int szam = int.Parse(Console.ReadLine());
                szamok.Add(szam);
            }

            //lista elemeinek a kiíratása egy sorban
            Console.WriteLine("\nA lista elemei:");
            foreach (var elem in szamok)
            {
                Console.Write($"{elem}, ");
            }

            //legnagyobb elem kiíratása
            int maximum = szamok[0];
            for (int i = 0; i < szamok.Count; i++)
            {
                if (szamok[i] > maximum)
                {
                    maximum = szamok[i];
                }
            }
            Console.WriteLine($"A legnagyobb elem: {maximum}");
            


            Console.ReadKey();  
        }
    }
}
