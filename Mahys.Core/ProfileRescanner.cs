using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Mahys.Core
{
    /// <summary>
    /// Sonde, sur l'appareil actuellement connecté, les points listés dans un profil
    /// (et seulement eux), avec la forme de lecture de chacun.
    /// </summary>
    public sealed class ProfileRescanner
    {
        //private const int ProgressEvery = 50;
        private const int ProgressEvery = 1;

        private readonly ModbusProbe _probe;

        public ProfileRescanner(ModbusProbe probe)
        {
            _probe = probe;
        }

        /// <summary>
        /// Contrôle chaque point du profil, dans l'ordre du fichier.
        /// Si l'arrêt est demandé, retourne les contrôles faits jusque-là.
        /// </summary>
        public List<PointCheck> Rescan(ScanProfile profile,
                                       IProgress<ScanProgress> progress,
                                       CancellationToken cancellationToken)
        {
            List<PointCheck> checks = new List<PointCheck>();

            int total = profile.Reads.Sum(read => read.Points.Count);
            int done = 0;
            int found = 0;

            foreach (ProfileRead read in profile.Reads)
            {
                foreach (ProfilePoint point in read.Points)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        return checks;
                    }

                    ProbeResult result = _probe.Probe(read.Form.Function, point.Address, read.Form.Count);
                    done++;

                    if (result.Exists)
                    {
                        found++;
                    }

                    checks.Add(new PointCheck(read.Form, point, result));

                    if (progress != null && (done % ProgressEvery == 0 || done == total))
                    {
                        progress.Report(new ScanProgress(read.Form, point.Address, done, total, found));
                    }
                }
            }

            return checks;
        }
    }
}
