using System.Collections.Generic;
using System.Linq;

namespace Mahys.Core
{
    /// <summary>
    /// Le résultat d'un scan : pour chaque forme de lecture scannée
    /// (fonction + nombre de points), la liste de ce qui a été trouvé.
    /// </summary>
    public sealed class ScanReport
    {
        private readonly Dictionary<ReadForm, List<ProbeResult>> _results
            = new Dictionary<ReadForm, List<ProbeResult>>();

        /// <summary>Ajoute (ou remplace) les résultats d'une forme de lecture.</summary>
        public void Add(ReadForm form, IEnumerable<ProbeResult> results)
        {
            _results[form] = new List<ProbeResult>(results);
        }

        /// <summary>Raccourci : la forme de cette fonction avec un seul point par lecture.</summary>
        public void Add(ModbusFunction function, IEnumerable<ProbeResult> results)
        {
            Add(new ReadForm(function), results);
        }

        /// <summary>Les formes scannées, triées par fonction puis par nombre de points.</summary>
        public IReadOnlyList<ReadForm> Forms
        {
            get
            {
                return _results.Keys
                    .OrderBy(f => (int)f.Function)
                    .ThenBy(f => f.Count)
                    .ToList();
            }
        }

        /// <summary>Les fonctions présentes dans le rapport (une seule fois chacune), triées.</summary>
        public IReadOnlyList<ModbusFunction> Functions
        {
            get
            {
                return _results.Keys
                    .Select(f => f.Function)
                    .Distinct()
                    .OrderBy(f => (int)f)
                    .ToList();
            }
        }

        /// <summary>Tout ce qui a été gardé pour une forme (lectures réussies et anomalies).</summary>
        public IReadOnlyList<ProbeResult> GetResults(ReadForm form)
        {
            List<ProbeResult> list;
            if (_results.TryGetValue(form, out list))
            {
                return list.AsReadOnly();
            }
            return new ProbeResult[0];
        }

        public IReadOnlyList<ProbeResult> GetResults(ModbusFunction function)
        {
            return GetResults(new ReadForm(function));
        }

        /// <summary>Les lectures qui ont répondu avec des valeurs.</summary>
        public IReadOnlyList<ProbeResult> GetFound(ReadForm form)
        {
            return GetResults(form).Where(r => r.Exists).ToList();
        }

        public IReadOnlyList<ProbeResult> GetFound(ModbusFunction function)
        {
            return GetFound(new ReadForm(function));
        }

        /// <summary>Les anomalies (silence, trame corrompue, autre exception).</summary>
        public IReadOnlyList<ProbeResult> GetAnomalies(ReadForm form)
        {
            return GetResults(form).Where(r => !r.Exists).ToList();
        }

        public IReadOnlyList<ProbeResult> GetAnomalies(ModbusFunction function)
        {
            return GetAnomalies(new ReadForm(function));
        }

        /// <summary>Nombre total de lectures réussies, toutes formes confondues.</summary>
        public int TotalFound
        {
            get { return _results.Values.Sum(list => list.Count(r => r.Exists)); }
        }
    }
}
