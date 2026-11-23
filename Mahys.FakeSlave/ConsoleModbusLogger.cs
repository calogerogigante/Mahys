using System;
using NModbus;

namespace Mahys.FakeSlave
{
    /// <summary>
    /// Affiche dans la console ce que NModbus journalise en interne.
    /// Les messages identiques qui se répètent sont regroupés : on affiche
    /// le premier, puis un compteur toutes les secondes.
    /// </summary>
    internal sealed class ConsoleModbusLogger : IModbusLogger
    {
        private readonly object _verrou = new object();
        private string _dernierMessage = null;
        private int _repetitions = 0;
        private DateTime _dernierAffichage = DateTime.Now;

        public bool ShouldLog(LoggingLevel level)
        {
            return true;
        }

        public void Log(LoggingLevel level, string message)
        {
            string texte = "NModbus [" + level + "] " + message;

            lock (_verrou)
            {
                if (texte == _dernierMessage)
                {
                    // Même message que le précédent : on le compte sans l'afficher.
                    _repetitions++;

                    if ((DateTime.Now - _dernierAffichage).TotalSeconds >= 1)
                    {
                        Console.WriteLine(Heure() + "      ... répété " + _repetitions + " fois");
                        _repetitions = 0;
                        _dernierAffichage = DateTime.Now;
                    }
                    return;
                }

                if (_repetitions > 0)
                {
                    Console.WriteLine(Heure() + "      ... répété " + _repetitions + " fois");
                    _repetitions = 0;
                }

                _dernierMessage = texte;
                _dernierAffichage = DateTime.Now;
                Console.WriteLine(Heure() + "  " + texte);
            }
        }

        private static string Heure()
        {
            return DateTime.Now.ToString("HH:mm:ss.fff");
        }
    }
}
