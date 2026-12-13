using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Mahys.Core
{
    /// <summary>
    /// Parcourt une ou plusieurs plages d'adresses avec une forme de lecture, en sondant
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
        /// Scanne une plage avec une forme de lecture : c'est un ensemble d'une seule plage.
        /// </summary>
        public List<ProbeResult> Scan(ReadForm form,
                                      ScanRange range,
                                      IProgress<ScanProgress> progress,
                                      CancellationToken cancellationToken)
        {
            return Scan(form, new ScanRangeSet(new[] { range }), progress, cancellationToken);
        }

        /// <summary>
        /// Scanne toutes les plages de l'ensemble avec une forme de lecture (fonction + nombre
        /// de points lus à chaque demande). Chaque adresse des plages sert de départ à une lecture,
        /// et les adresses entre deux plages ne sont jamais sondées.
        /// Retourne tout ce qui est intéressant, dans l'ordre des adresses : les lectures qui
        /// répondent, et les anomalies (silence, trame corrompue, autre exception). Les adresses
        /// simplement inexistantes (exception 02) ne sont pas gardées.
        /// La progression compte toutes les plages ensemble : Done et Total portent sur
        /// l'ensemble. Si l'arrêt est demandé, retourne ce qui a été trouvé jusque-là.
        /// </summary>
        public List<ProbeResult> Scan(ReadForm form,
                                      ScanRangeSet ranges,
                                      IProgress<ScanProgress> progress,
                                      CancellationToken cancellationToken)
        {
            if (ranges == null)
            {
                throw new ArgumentNullException("ranges");
            }

            List<ProbeResult> results = new List<ProbeResult>();

            // Une lecture de N points ne doit pas dépasser l'adresse 65535 :
            // le dernier départ possible est donc 65536 - N.
            int lastPossibleStart = 65536 - form.Count;

            int total = 0;
            foreach (ScanRange range in ranges.Ranges)
            {
                total += Math.Max(0, Math.Min(range.End, lastPossibleStart) - range.Start + 1);
            }

            int done = 0;
            int found = 0;

            // Les lectures valides trouvées depuis la dernière annonce de progression.
            List<ProbeResult> pending = new List<ProbeResult>();

            foreach (ScanRange range in ranges.Ranges)
            {
                int lastStart = Math.Min(range.End, lastPossibleStart);

                for (int address = range.Start; address <= lastStart; address++)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        return results;
                    }

                    ProbeResult result = _probe.Probe(form.Function, (ushort)address, form.Count);
                    done++;

                    if (result.Exists)
                    {
                        found++;
                        pending.Add(result);
                    }

                    if (result.Outcome != ProbeOutcome.IllegalAddress)
                    {
                        results.Add(result);
                    }

                    if (progress != null && (done % ProgressEvery == 0 || done == total))
                    {
                        progress.Report(new ScanProgress(form, address, done, total, found, pending.ToArray()));
                        pending.Clear();
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// Scanne la même plage avec plusieurs formes de lecture, l'une après l'autre,
        /// et rassemble les résultats dans un rapport.
        /// </summary>
        public ScanReport ScanForms(IEnumerable<ReadForm> forms,
                                    ScanRange range,
                                    IProgress<ScanProgress> progress,
                                    CancellationToken cancellationToken)
        {
            return ScanForms(forms, new ScanRangeSet(new[] { range }), progress, cancellationToken);
        }

        /// <summary>
        /// Scanne les mêmes plages avec plusieurs formes de lecture, l'une après l'autre,
        /// et rassemble les résultats dans un rapport.
        /// Si l'arrêt est demandé, on s'arrête là : le rapport contient les formes
        /// déjà terminées, plus ce qui avait été trouvé dans celle qui était en cours.
        /// </summary>
        public ScanReport ScanForms(IEnumerable<ReadForm> forms,
                                    ScanRangeSet ranges,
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

                List<ProbeResult> results = Scan(form, ranges, progress, cancellationToken);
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
