using System.Collections.Generic;
using System.Linq;

namespace Mahys.Core
{
    /// <summary>
    /// Rassemble les résultats d'un scan, fonction par fonction.
    /// C'est la matière première de l'onglet REPORT et du futur profil XML.
    /// </summary>
    public sealed class ScanReport
    {
        private readonly Dictionary<ModbusFunction, List<ProbeResult>> _results =
            new Dictionary<ModbusFunction, List<ProbeResult>>();

        /// <summary>
        /// Enregistre les résultats d'une fonction.
        /// Si cette fonction avait déjà été enregistrée, ses résultats sont remplacés.
        /// </summary>
        public void Add(ModbusFunction function, IEnumerable<ProbeResult> results)
        {
            _results[function] = results.ToList();
        }

        /// <summary>Les fonctions qui ont été scannées, dans l'ordre FC01, FC02, FC03, FC04.</summary>
        public IEnumerable<ModbusFunction> Functions
        {
            get { return _results.Keys.OrderBy(f => (int)f); }
        }

        /// <summary>Tout ce qui a été retenu pour cette fonction (réponses et anomalies).</summary>
        public IReadOnlyList<ProbeResult> GetResults(ModbusFunction function)
        {
            List<ProbeResult> list;
            return _results.TryGetValue(function, out list) ? list : new List<ProbeResult>();
        }

        /// <summary>Les adresses qui ont répondu avec une valeur.</summary>
        public IReadOnlyList<ProbeResult> GetFound(ModbusFunction function)
        {
            return GetResults(function).Where(r => r.Exists).ToList();
        }

        /// <summary>Les anomalies : silence, trame corrompue, exception autre que 02.</summary>
        public IReadOnlyList<ProbeResult> GetAnomalies(ModbusFunction function)
        {
            return GetResults(function).Where(r => !r.Exists).ToList();
        }

        /// <summary>Nombre total d'adresses qui ont répondu, toutes fonctions confondues.</summary>
        public int TotalFound
        {
            get { return _results.Values.Sum(list => list.Count(r => r.Exists)); }
        }
    }
}
