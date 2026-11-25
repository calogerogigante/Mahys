using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace Mahys.Core
{
    /// <summary>
    /// Relit un fichier de profil XML. Si le fichier n'est pas un profil Mahys valide,
    /// lève une InvalidDataException avec un message qui dit ce qui ne va pas.
    /// </summary>
    public static class ProfileXmlReader
    {
        public static ScanProfile Load(string filePath)
        {
            return Parse(XDocument.Load(filePath));
        }

        public static ScanProfile Parse(XDocument document)
        {
            XElement root = document.Root;
            if (root == null || root.Name != "MahysProfile")
            {
                throw new InvalidDataException("Ce n'est pas un profil Mahys (élément racine MahysProfile attendu).");
            }

            int version = ReadInt(root, "formatVersion");
            if (version != ProfileXmlWriter.FormatVersion)
            {
                throw new InvalidDataException("Version de format non gérée : " + version
                                               + " (attendue : " + ProfileXmlWriter.FormatVersion + ").");
            }

            ScanProfile profile = new ScanProfile();

            XElement device = Required(root, "Device");
            profile.Device.Brand = ReadText(device, "brand");
            profile.Device.Model = ReadText(device, "model");

            XElement connection = Required(root, "Connection");
            profile.Device.SlaveId = (byte)ReadInt(connection, "slaveId");
            profile.Device.BaudRate = ReadInt(connection, "baudRate");
            profile.Device.Parity = ReadText(connection, "parity");
            profile.Device.DataBits = ReadInt(connection, "dataBits");
            profile.Device.StopBits = ReadText(connection, "stopBits");

            XElement scan = Required(root, "Scan");
            profile.Range = new ScanRange((ushort)ReadInt(scan, "rangeStart"),
                                          (ushort)ReadInt(scan, "rangeEnd"));

            DateTime date;
            if (!DateTime.TryParseExact(ReadText(scan, "date"), "yyyy-MM-dd'T'HH:mm:ss",
                                        CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                throw new InvalidDataException("Date du scan illisible : \"" + ReadText(scan, "date") + "\".");
            }
            profile.ScanDate = date;

            foreach (XElement readElement in Required(root, "Reads").Elements("Read"))
            {
                ProfileRead read = new ProfileRead(ReadForm(readElement));

                foreach (XElement pointElement in readElement.Elements("Point"))
                {
                    ProfilePoint point = new ProfilePoint();
                    point.Address = (ushort)ReadInt(pointElement, "address");
                    point.Values = ReadValues(pointElement);
                    point.Access = ReadText(pointElement, "access");
                    point.Description = ReadText(pointElement, "description");
                    read.Points.Add(point);
                }

                profile.Reads.Add(read);
            }

            foreach (XElement anomalyElement in Required(root, "Anomalies").Elements("Anomaly"))
            {
                profile.Anomalies.Add(ReadAnomaly(anomalyElement));
            }

            return profile;
        }

        private static ReadForm ReadForm(XElement element)
        {
            int code = ReadInt(element, "functionCode");
            if (!Enum.IsDefined(typeof(ModbusFunction), code))
            {
                throw new InvalidDataException("Code de fonction inconnu : " + code + ".");
            }

            int count = ReadInt(element, "registerCount");
            if (count < 1)
            {
                throw new InvalidDataException("registerCount doit être au moins 1 (trouvé : " + count + ").");
            }

            return new ReadForm((ModbusFunction)code, count);
        }

        private static ProbeResult ReadAnomaly(XElement element)
        {
            ReadForm form = ReadForm(element);
            ushort address = (ushort)ReadInt(element, "address");

            switch (ReadText(element, "kind"))
            {
                case "NoResponse":
                    return ProbeResult.FromNoResponse(form.Function, address, form.Count);

                case "BadResponse":
                    return ProbeResult.FromBadResponse(form.Function, address, form.Count);

                case "OtherException":
                    return ProbeResult.FromException(form.Function, address,
                                                     (byte)ReadInt(element, "exceptionCode"), form.Count);

                default:
                    throw new InvalidDataException("Type d'anomalie inconnu : \"" + ReadText(element, "kind") + "\".");
            }
        }

        private static ushort[] ReadValues(XElement element)
        {
            string[] parts = ReadText(element, "values")
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            ushort[] values = new ushort[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                ushort value;
                if (!ushort.TryParse(parts[i], NumberStyles.None, CultureInfo.InvariantCulture, out value))
                {
                    throw new InvalidDataException("Valeur illisible : \"" + parts[i] + "\".");
                }
                values[i] = value;
            }
            return values;
        }

        private static XElement Required(XElement parent, string name)
        {
            XElement child = parent.Element(name);
            if (child == null)
            {
                throw new InvalidDataException("Élément manquant : " + name + ".");
            }
            return child;
        }

        private static string ReadText(XElement element, string attributeName)
        {
            XAttribute attribute = element.Attribute(attributeName);
            if (attribute == null)
            {
                throw new InvalidDataException("Attribut manquant : " + attributeName
                                               + " dans <" + element.Name + ">.");
            }
            return attribute.Value;
        }

        private static int ReadInt(XElement element, string attributeName)
        {
            string text = ReadText(element, attributeName);
            int value;
            if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
            {
                throw new InvalidDataException("Nombre illisible dans " + attributeName + " : \"" + text + "\".");
            }
            return value;
        }
    }
}
