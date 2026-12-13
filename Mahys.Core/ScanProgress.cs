using System.Collections.Generic;

namespace Mahys.Core
{
    /// <summary>
    /// Un instantané de l'avancement d'un scan, destiné à l'affichage
    /// (barre de progression, compteurs).
    /// </summary>
    public sealed class ScanProgress
    {
        /// <summary>La forme de lecture en cours de scan (fonction + nombre de points).</summary>
        public ReadForm Form { get; }

        /// <summary>La fonction Modbus en cours de scan.</summary>
        public ModbusFunction Function
        {
            get { return Form.Function; }
        }

        /// <summary>La dernière adresse de départ sondée.</summary>
        public int Address { get; }

        /// <summary>Combien d'adresses de départ ont déjà été sondées.</summary>
        public int Done { get; }

        /// <summary>Combien d'adresses de départ il y a au total pour cette forme.</summary>
        public int Total { get; }

        /// <summary>Combien de lectures ont répondu avec des valeurs jusqu'ici.</summary>
        public int Found { get; }

        /// <summary>Les lectures valides trouvées depuis la dernière annonce (pour un affichage en direct).</summary>
        public IReadOnlyList<ProbeResult> NewResults { get; }

        public ScanProgress(ReadForm form, int address, int done, int total, int found,
                            IReadOnlyList<ProbeResult> newResults = null)
        {
            Form = form;
            Address = address;
            Done = done;
            Total = total;
            Found = found;
            NewResults = newResults ?? new ProbeResult[0];
        }

        /// <summary>Avancement de 0 à 100.</summary>
        public int Percent
        {
            get { return Total == 0 ? 100 : (int)((long)Done * 100 / Total); }
        }
    }
}
