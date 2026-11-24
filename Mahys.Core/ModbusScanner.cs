using System;
using System.Collections.Generic;
using System.Threading;

namespace Mahys.Core
{
    /// <summary>
    /// Parcourt une plage d'adresses avec UNE fonction Modbus, en sondant
    /// chaque adresse l'une après l'autre.
    /// </summary>
    public sealed class ModbusScanner
    {
        // On n'annonce la progression que toutes les N adresses, pour ne pas
        // inonder l'interface (65 536 annonces, ce serait inutile).
        private const int ProgressEvery = 50;

        private readonly ModbusProbe _probe;

        public ModbusScanner(ModbusProbe probe)
        {
            _probe = probe;
        }

        /// <summary>
        /// Scanne la plage. Retourne tout ce qui est intéressant : les adresses
        /// qui répondent, et les anomalies (silence, trame corrompue, autre exception).
        /// Les adresses simplement inexistantes (exception 02) ne sont pas gardées.
        /// Si l'arrêt est demandé, retourne ce qui a été trouvé jusque-là.
        /// </summary>
        public List<ProbeResult> Scan(ModbusFunction function,
                                      ScanRange range,
                                      IProgress<ScanProgress> progress,
                                      CancellationToken cancellationToken)
        {
            List<ProbeResult> results = new List<ProbeResult>();

            int total = range.Count;
            int done = 0;
            int found = 0;

            foreach (ushort address in range.Addresses())
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    break;
                }

                ProbeResult result = _probe.Probe(function, address);
                done++;

                if (result.Exists)
                {
                    found++;
                }

                if (result.Outcome != ProbeOutcome.IllegalAddress)
                {
                    results.Add(result);
                }

                if (progress != null && (done % ProgressEvery == 0 || done == total))
                {
                    progress.Report(new ScanProgress(function, address, done, total, found));
                }
            }

            return results;
        }
        /// <summary>
        /// Scanne la même plage avec plusieurs fonctions, l'une après l'autre,
        /// et rassemble les résultats dans un rapport.
        /// Si l'arrêt est demandé, on s'arrête là : le rapport contient les fonctions
        /// déjà terminées, plus ce qui avait été trouvé dans celle qui était en cours.
        /// </summary>
        public ScanReport ScanFunctions(IEnumerable<ModbusFunction> functions,
                                        ScanRange range,
                                        IProgress<ScanProgress> progress,
                                        CancellationToken cancellationToken)
        {
            ScanReport report = new ScanReport();

            foreach (ModbusFunction function in functions)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    break;
                }

                List<ProbeResult> results = Scan(function, range, progress, cancellationToken);
                report.Add(function, results);
            }

            return report;
        }
    }
}
