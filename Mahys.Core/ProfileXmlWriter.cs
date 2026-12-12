using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;

namespace Mahys.Core
{
    /// <summary>
    /// Construit le document XML de profil d'un appareil.
    /// </summary>
    public static class ProfileXmlWriter
    {
        /// <summary>
        /// Version du format du fichier, pour pouvoir le faire évoluer plus tard.
        /// Version 2 : le scan contient une ou plusieurs lignes Range.
        /// Version 3 : chaque Point porte son type (type) et, pour plusieurs registres, l'ordre des mots (wordOrder).
        /// Version 4 : gestion de la pause et du timeout, gardés en paramètres,
        /// </summary>
        public const int FormatVersion = 4;

        /// <summary>Le profil d'un scan complet : tout ce qui a été trouvé, avec les types par défaut.</summary>
        public static XDocument Build(DeviceInfo device, ScanRange range,
                                      ScanReport report, DateTime scanDate)
        {
            return Build(device, new ScanRangeSet(new[] { range }), report, scanDate);
        }

        public static XDocument Build(DeviceInfo device, ScanRangeSet ranges,
                                      ScanReport report, DateTime scanDate)
        {
            return Build(ScanProfile.FromReport(device, ranges, report, scanDate));
        }

        /// <summary>Le document XML d'un profil : seuls les points présents dans le profil sont écrits.</summary>
        public static XDocument Build(ScanProfile profile)
        {
            XElement reads = new XElement("Reads");
            foreach (ProfileRead profileRead in profile.Reads)
            {
                if (profileRead.Points.Count == 0)
                {
                    continue;
                }

                ReadForm form = profileRead.Form;
                XElement read = new XElement("Read",
                    new XAttribute("functionCode", (int)form.Function),
                    new XAttribute("registerCount", form.Count));

                foreach (ProfilePoint point in profileRead.Points)
                {
                    XElement element = new XElement("Point",
                        new XAttribute("address", point.Address),
                        new XAttribute("type", point.Kind.ToString()));

                    if (ValueKinds.NeedsWordOrder(form))
                    {
                        element.Add(new XAttribute("wordOrder", point.WordOrder.ToString()));
                    }

                    element.Add(new XAttribute("values", string.Join(" ", point.Values)));
                    element.Add(new XAttribute("access", point.Access ?? "r"));
                    element.Add(new XAttribute("description", point.Description ?? ""));
                    read.Add(element);
                }

                reads.Add(read);
            }

            XElement anomalies = new XElement("Anomalies");
            foreach (ProbeResult result in profile.Anomalies)
            {
                XElement anomaly = new XElement("Anomaly",
                    new XAttribute("functionCode", (int)result.Function),
                    new XAttribute("registerCount", result.Count),
                    new XAttribute("address", result.Address),
                    new XAttribute("kind", result.Outcome.ToString()));

                if (result.Outcome == ProbeOutcome.OtherException)
                {
                    anomaly.Add(new XAttribute("exceptionCode", (int)result.ExceptionCode));
                }

                anomalies.Add(anomaly);
            }

            XElement scan = new XElement("Scan",
                new XAttribute("date", profile.ScanDate.ToString("yyyy-MM-dd'T'HH:mm:ss",
                                                                 CultureInfo.InvariantCulture)));

            foreach (ScanRange range in profile.Ranges.Ranges)
            {
                scan.Add(new XElement("Range",
                    new XAttribute("start", range.Start),
                    new XAttribute("end", range.End)));
            }

            DeviceInfo device = profile.Device;
            XElement root = new XElement("MahysProfile",
                new XAttribute("formatVersion", FormatVersion),
                new XElement("Device",
                    new XAttribute("brand", device.Brand ?? ""),
                    new XAttribute("model", device.Model ?? "")),
                new XElement("Connection",
                    new XAttribute("slaveId", device.SlaveId),
                    new XAttribute("baudRate", device.BaudRate),
                    new XAttribute("parity", device.Parity ?? ""),
                    new XAttribute("dataBits", device.DataBits),
                    new XAttribute("stopBits", device.StopBits ?? ""),
                    new XAttribute("pauseMs", device.PauseMs),
                    new XAttribute("timeoutMs", device.TimeoutMs)),
                scan,
                reads,
                anomalies);

            return new XDocument(new XDeclaration("1.0", "utf-8", null), root);
        }

        /// <summary>Construit le profil d'un scan complet et l'enregistre (UTF-8).</summary>
        public static void Save(string filePath, DeviceInfo device, ScanRange range,
                                ScanReport report, DateTime scanDate)
        {
            Save(filePath, device, new ScanRangeSet(new[] { range }), report, scanDate);
        }

        public static void Save(string filePath, DeviceInfo device, ScanRangeSet ranges,
                                ScanReport report, DateTime scanDate)
        {
            Save(filePath, ScanProfile.FromReport(device, ranges, report, scanDate));
        }

        /// <summary>Enregistre un profil dans un fichier XML (UTF-8).</summary>
        public static void Save(string filePath, ScanProfile profile)
        {
            Build(profile).Save(filePath);
        }
    }
}
