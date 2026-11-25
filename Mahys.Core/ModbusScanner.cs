using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Mahys.Core
{
    /// <summary>
    /// Parcourt une plage d'adresses avec une forme de lecture, en sondant
    /// chaque adresse de départ l'une après l'autre.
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
        /// Scanne la plage avec une fonction, en lisant un point à la fois.
        /// </summary>
        public List<ProbeResult> Scan(ModbusFunction function,
                                      ScanRange range,
                                      IProgress<ScanProgress> progress,
                                      CancellationToken cancellationToken)
        {
            return Scan(new ReadForm(function), range, progress, cancellationToken);
        }

        /// <summary>
        /// Scanne la plage avec une forme de lecture (fonction + nombre de points
        /// lus à chaque demande). Chaque adresse de la plage sert de départ à une lecture.
        /// Retourne tout ce qui est intéressant : les lectures qui répondent, et les
        /// anomalies (silence, trame corrompue, autre exception). Les adresses
        /// simplement inexistantes (exception 02) ne sont pas gardées.
        /// Si l'arrêt est demandé, retourne ce qui a été trouvé jusque-là.
        /// </summary>
        public List<ProbeResult> Scan(ReadForm form,
                                      ScanRange range,
                                      IProgress<ScanProgress> progress,
                                      CancellationToken cancellationToken)
        {
            List<ProbeResult> results = new List<ProbeResult>();

            // Une lecture de N points ne doit pas dépasser l'adresse 65535 :
            // le dernier départ possible est donc 65536 - N.
            int lastStart = Math.Min(range.End, 65536 - form.Count);
            int total = Math.Max(0, lastStart - range.Start + 1);
            int done = 0;
            int found = 0;

            for (int address = range.Start; address <= lastStart; address++)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    break;
                }

                ProbeResult result = _probe.Probe(form.Function, (ushort)address, form.Count);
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
                    progress.Report(new ScanProgress(form, address, done, total, found));
                }
            }

            return results;
        }

        /// <summary>
        /// Scanne la même plage avec plusieurs formes de lecture, l'une après l'autre,
        /// et rassemble les résultats dans un rapport.
        /// Si l'arrêt est demandé, on s'arrête là : le rapport contient les formes
        /// déjà terminées, plus ce qui avait été trouvé dans celle qui était en cours.
        /// </summary>
        public ScanReport ScanForms(IEnumerable<ReadForm> forms,
                                    ScanRange range,
                                    IProgress<ScanProgress> progress,
                                    CancellationToken cancellationToken)
        {
            ScanReport report = new ScanReport();

            foreach (ReadForm form in forms)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    break;
                }

                List<ProbeResult> results = Scan(form, range, progress, cancellationToken);
                report.Add(form, results);
            }

            return report;
        }

        /// <summary>
        /// Scanne la même plage avec plusieurs fonctions, un point par lecture.
        /// </summary>
        public ScanReport ScanFunctions(IEnumerable<ModbusFunction> functions,
                                        ScanRange range,
                                        IProgress<ScanProgress> progress,
                                        CancellationToken cancellationToken)
        {
            return ScanForms(functions.Select(f => new ReadForm(f)),
                             range, progress, cancellationToken);
        }
    }
}
