namespace Mahys.Core
{
    /// <summary>
    /// Un instantané de l'avancement d'un scan, destiné à l'affichage
    /// (barre de progression, compteurs).
    /// </summary>
    public sealed class ScanProgress
    {
        /// <summary>La fonction Modbus en cours de scan.</summary>
        public ModbusFunction Function { get; }

        /// <summary>La dernière adresse sondée.</summary>
        public int Address { get; }

        /// <summary>Combien d'adresses ont déjà été sondées.</summary>
        public int Done { get; }

        /// <summary>Combien d'adresses il y a au total dans la plage.</summary>
        public int Total { get; }

        /// <summary>Combien d'adresses ont répondu avec une valeur jusqu'ici.</summary>
        public int Found { get; }

        public ScanProgress(ModbusFunction function, int address, int done, int total, int found)
        {
            Function = function;
            Address = address;
            Done = done;
            Total = total;
            Found = found;
        }

        /// <summary>Avancement de 0 à 100.</summary>
        public int Percent
        {
            get { return Total == 0 ? 100 : (int)((long)Done * 100 / Total); }
        }
    }
}
