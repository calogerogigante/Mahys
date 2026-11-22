using System;
using System.Collections.Generic;

namespace Mahys.Core
{
    /// <summary>
    /// Une plage d'adresses Modbus à scanner, bornes incluses (0 à 65535).
    /// </summary>
    public sealed class ScanRange
    {
        public ushort Start { get; }
        public ushort End { get; }

        public ScanRange(ushort a, ushort b)
        {
            // Si l'utilisateur a inversé les bornes, on les remet dans l'ordre.
            Start = (ushort)Math.Min(a, b);
            End = (ushort)Math.Max(a, b);
        }

        /// <summary>Nombre d'adresses dans la plage (au moins 1).</summary>
        public int Count
        {
            get { return End - Start + 1; }
        }

        /// <summary>Toutes les adresses de la plage, dans l'ordre croissant.</summary>
        public IEnumerable<ushort> Addresses()
        {
            // On boucle avec un int : avec un ushort, une fin à 65535
            // ne s'arrêterait jamais (65535 + 1 revient à 0).
            for (int address = Start; address <= End; address++)
            {
                yield return (ushort)address;
            }
        }
    }
}
