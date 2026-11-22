using System;
using System.Linq;
using Mahys.Core;

namespace Mahys.Cli
{
    internal static class Program
    {
        private static int _ko = 0;

        private static void Verifier(string description, bool condition)
        {
            Console.WriteLine((condition ? "[OK] " : "[KO] ") + description);
            if (!condition)
            {
                _ko++;
            }
        }

        private static void Main()
        {
            Console.WriteLine("=== Mahys.Cli : vérifications de ScanRange ===");

            var normale = new ScanRange(10, 14);
            Verifier("10..14 contient 5 adresses", normale.Count == 5);
            Verifier("10..14 donne 10,11,12,13,14",
                     string.Join(",", normale.Addresses()) == "10,11,12,13,14");

            var inversee = new ScanRange(14, 10);
            Verifier("bornes inversées (14,10) -> Start=10 et End=14",
                     inversee.Start == 10 && inversee.End == 14);

            var unique = new ScanRange(100, 100);
            Verifier("une seule adresse (100..100) : Count = 1", unique.Count == 1);
            Verifier("... et elle donne bien 100",
                     string.Join(",", unique.Addresses()) == "100");

            var fin = new ScanRange(65534, 65535);
            Verifier("fin à 65535 : la boucle s'arrête après 2 adresses",
                     fin.Addresses().Count() == 2);

            var complete = new ScanRange(0, 65535);
            Verifier("0..65535 : Count = 65536", complete.Count == 65536);

            Console.WriteLine();
            Console.WriteLine(_ko == 0 ? "Tout est OK." : _ko + " vérification(s) en échec !");
            Console.WriteLine("Appuie sur une touche pour quitter...");
            Console.ReadKey();
        }
    }
}
