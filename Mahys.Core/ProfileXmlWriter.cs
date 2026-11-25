using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;

namespace Mahys.Core
{
    /// <summary>
    /// Construit le document XML de profil d'un appareil à partir d'un scan.
    /// </summary>
    public static class ProfileXmlWriter
    {
        /// <summary>Version du format du fichier, pour pouvoir le faire évoluer plus tard.</summary>
        public const int FormatVersion = 1;

        public static XDocument Build(DeviceInfo device, ScanRange range,
                                      ScanReport report, DateTime scanDate)
        {
            XElement reads = new XElement("Reads");
            XElement anomalies = new XElement("Anomalies");

            foreach (ReadForm form in report.Forms)
            {
                IReadOnlyList<ProbeResult> found = report.GetFound(form);
                if (found.Count > 0)
                {
                    XElement read = new XElement("Read",
                        new XAttribute("functionCode", (int)form.Function),
                        new XAttribute("registerCount", form.Count));

                    foreach (ProbeResult result in found)
                    {
                        read.Add(new XElement("Point",
                            new XAttribute("address", result.Address),
                            new XAttribute("values", string.Join(" ", result.Values)),
                            new XAttribute("access", "r"),
                            new XAttribute("description", "")));
                    }

                    reads.Add(read);
                }

                foreach (ProbeResult result in report.GetAnomalies(form))
                {
                    XElement anomaly = new XElement("Anomaly",
                        new XAttribute("functionCode", (int)form.Function),
                        new XAttribute("registerCount", form.Count),
                        new XAttribute("address", result.Address),
                        new XAttribute("kind", result.Outcome.ToString()));

                    if (result.Outcome == ProbeOutcome.OtherException)
                    {
                        anomaly.Add(new XAttribute("exceptionCode", (int)result.ExceptionCode));
                    }

                    anomalies.Add(anomaly);
                }
            }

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
                    new XAttribute("stopBits", device.StopBits ?? "")),
                new XElement("Scan",
                    new XAttribute("rangeStart", range.Start),
                    new XAttribute("rangeEnd", range.End),
                    new XAttribute("date", scanDate.ToString("yyyy-MM-dd'T'HH:mm:ss",
                                                             CultureInfo.InvariantCulture))),
                reads,
                anomalies);

            return new XDocument(new XDeclaration("1.0", "utf-8", null), root);
        }

        /// <summary>
        /// Construit le profil et l'enregistre dans un fichier XML (UTF-8).
        /// </summary>
        public static void Save(string filePath, DeviceInfo device, ScanRange range,
                                ScanReport report, DateTime scanDate)
        {
            XDocument document = Build(device, range, report, scanDate);
            document.Save(filePath);
        }
    }
}
