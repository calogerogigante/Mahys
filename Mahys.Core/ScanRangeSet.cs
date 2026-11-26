using System;
using System.Collections.Generic;
using System.Linq;

namespace Mahys.Core
{
    /// <summary>
    /// Une ou plusieurs plages d'adresses à scanner. Les plages sont triées, et celles qui
    /// se chevauchent ou se touchent sont fusionnées : chaque adresse n'est sondée qu'une fois.
    /// </summary>
    public sealed class ScanRangeSet
    {
        /// <summary>Les plages, triées, sans chevauchement ni contact.</summary>
        public IReadOnlyList<ScanRange> Ranges { get; private set; }

        public ScanRangeSet(IEnumerable<ScanRange> ranges)
        {
            if (ranges == null)
            {
                throw new ArgumentNullException("ranges");
            }

            List<ScanRange> sorted = ranges.OrderBy(r => r.Start).ToList();
            if (sorted.Count == 0)
            {
                throw new ArgumentException("Il faut au moins une plage.", "ranges");
            }

            List<ScanRange> merged = new List<ScanRange>();
            int start = sorted[0].Start;
            int end = sorted[0].End;

            for (int i = 1; i < sorted.Count; i++)
            {
                ScanRange next = sorted[i];

                if (next.Start <= end + 1)
                {
                    // Elle chevauche la plage en cours, ou la touche : on l'avale.
                    end = Math.Max(end, next.End);
                }
                else
                {
                    merged.Add(new ScanRange((ushort)start, (ushort)end));
                    start = next.Start;
                    end = next.End;
                }
            }
            merged.Add(new ScanRange((ushort)start, (ushort)end));

            Ranges = merged.AsReadOnly();
        }

        /// <summary>Nombre total d'adresses, toutes plages confondues.</summary>
        public int Count
        {
            get { return Ranges.Sum(r => r.Count); }
        }

        public override string ToString()
        {
            return string.Join(", ", Ranges.Select(r => r.Start + ".." + r.End));
        }
    }
}
