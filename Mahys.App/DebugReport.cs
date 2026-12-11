using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Mahys.Core;

namespace Mahys.App
{
    /// <summary>
    /// Fabrique le texte du fichier de débogage : les réglages du scan, puis, pour chaque forme de lecture,
    /// tout ce que l'appareil a répondu (valeurs brutes en décimal et en hexadécimal, et anomalies).
    /// </summary>
    internal static class DebugReport
    {
        public static string Build(ScanReport report, DeviceInfo device, ScanRangeSet ranges, DateTime scanDate,
                                   IEnumerable<ReadForm> requestedForms, string portName, int timeoutMs,
                                   bool highWordFirst)
        {
            CultureInfo inv = CultureInfo.InvariantCulture;
            StringBuilder text = new StringBuilder();

            text.AppendLine("MAHYS " + Application.ProductVersion + " - fichier de debogage");
            text.AppendLine("Genere le : " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", inv));
            text.AppendLine("Systeme : " + Environment.OSVersion + " ; runtime .NET " + Environment.Version);
            text.AppendLine();

            text.AppendLine("=== APPAREIL ET LIAISON ===");
            text.AppendLine("Marque / modele : " + device.Brand + " / " + device.Model);
            text.AppendLine("Port COM : " + portName);
            text.AppendLine("Esclave : " + device.SlaveId);
            text.AppendLine("Liaison : " + device.BaudRate + " bauds, parite " + device.Parity + ", "
                            + device.DataBits + " bits de donnees, bits d'arret " + device.StopBits);
            text.AppendLine("Delai de reponse : " + timeoutMs + " ms (aucun reessai)");
            text.AppendLine("Date du scan : " + scanDate.ToString("yyyy-MM-dd HH:mm:ss", inv));
            text.AppendLine("Plages : " + ranges);
            text.AppendLine("Ordre des mots (affichage seulement) : "
                            + (highWordFirst ? "poids fort en premier" : "poids faible en premier"));
            text.AppendLine("Formes demandees : " + string.Join(", ", requestedForms.Select(f => Label(f))));
            text.AppendLine("Formes terminees : " + string.Join(", ", report.Forms.Select(f => Label(f))));

            foreach (ReadForm form in report.Forms)
            {
                List<ProbeResult> results = report.GetResults(form).OrderBy(r => r.Address).ToList();
                int valid = results.Count(r => r.Exists);
                int anomalies = results.Count - valid;
                bool bits = (form.Function == ModbusFunction.ReadCoils
                             || form.Function == ModbusFunction.ReadDiscreteInputs);

                text.AppendLine();
                text.AppendLine("=== " + Label(form) + " ===");
                text.AppendLine("Adresses de depart sondees : " + StartCount(form, ranges)
                                + " ; reponses valides : " + valid + " ; anomalies : " + anomalies);
                text.AppendLine("(les adresses qui repondent par l'exception 02 ne sont pas conservees)");

                foreach (ProbeResult result in results)
                {
                    text.AppendLine(Line(result, bits));
                }
            }

            return text.ToString();
        }

        // « FC03 x2 » : la fonction, et le nombre de points par lecture s'il y en a plusieurs.
        private static string Label(ReadForm form)
        {
            return "FC" + ((int)form.Function).ToString("D2", CultureInfo.InvariantCulture)
                   + (form.Count > 1 ? " x" + form.Count : "");
        }

        // Combien d'adresses de départ le scanner a sondées pour cette forme.
        private static int StartCount(ReadForm form, ScanRangeSet ranges)
        {
            int lastPossibleStart = 65536 - form.Count;
            int total = 0;
            foreach (ScanRange range in ranges.Ranges)
            {
                total += Math.Max(0, Math.Min(range.End, lastPossibleStart) - range.Start + 1);
            }
            return total;
        }

        private static string Line(ProbeResult result, bool bits)
        {
            CultureInfo inv = CultureInfo.InvariantCulture;
            string address = result.Address.ToString(inv).PadRight(7);

            switch (result.Outcome)
            {
                case ProbeOutcome.Ok:
                    {
                        string dec = string.Join(" ", result.Values.Select(v => v.ToString(inv)));
                        if (bits)
                        {
                            return address + "OK    " + dec;
                        }
                        string hex = string.Join(" ", result.Values.Select(v => "0x" + v.ToString("X4", inv)));
                        return address + "OK    " + dec.PadRight(26) + hex;
                    }
                case ProbeOutcome.IllegalAddress:
                    return address + "EXCEPTION 02 (adresse inexistante)";
                case ProbeOutcome.OtherException:
                    return address + "EXCEPTION " + result.ExceptionCode.ToString("D2", inv);
                case ProbeOutcome.BadResponse:
                    return address + "REPONSE CORROMPUE (CRC)";
                default:
                    return address + "PAS DE REPONSE";
            }
        }
    }
}
