using System;
using System.Globalization;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;

namespace Mahys.Core
{
    /// <summary>
    /// Relit un fichier de profil XML. Si le fichier n'est pas un profil Mahys valide,
    /// ou contient une valeur hors limites, lève une InvalidDataException avec un message
    /// qui dit ce qui ne va pas.
    /// </summary>
    public static class ProfileXmlReader
    {
        // Limites du protocole Modbus pour une lecture.
        private const int MaxRegisterCount = 125;
        private const int MaxBitCount = 2000;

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

            int version = ReadInt(root, "formatVersion", int.MinValue, int.MaxValue);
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
            profile.Device.SlaveId = (byte)ReadInt(connection, "slaveId", 1, 247);
            profile.Device.BaudRate = ReadInt(connection, "baudRate", 1, int.MaxValue);
            profile.Device.Parity = ReadChoice(connection, "parity", "None", "Even", "Odd");
            profile.Device.DataBits = ReadInt(connection, "dataBits", 7, 8);
            profile.Device.StopBits = ReadChoice(connection, "stopBits", "One", "Two");
            profile.Device.PauseMs = ReadInt(connection, "pauseMs", 0, 1000);
            profile.Device.TimeoutMs = ReadInt(connection, "timeoutMs", 50, 10000);

            XElement scan = Required(root, "Scan");
            List<ScanRange> ranges = new List<ScanRange>();
            foreach (XElement rangeElement in scan.Elements("Range"))
            {
                ranges.Add(new ScanRange((ushort)ReadInt(rangeElement, "start", 0, 65535),
                                         (ushort)ReadInt(rangeElement, "end", 0, 65535)));
            }
            if (ranges.Count == 0)
            {
                throw new InvalidDataException("Au moins une plage <Range> est attendue dans <Scan>.");
            }
            profile.Ranges = new ScanRangeSet(ranges);

            DateTime date;
            if (!DateTime.TryParseExact(ReadText(scan, "date"), "yyyy-MM-dd'T'HH:mm:ss",
                                        CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                throw new InvalidDataException("Date du scan illisible : \"" + ReadText(scan, "date") + "\".");
            }
            profile.ScanDate = date;

            foreach (XElement readElement in Required(root, "Reads").Elements("Read"))
            {
                ReadForm form = ReadForm(readElement);
                ProfileRead read = new ProfileRead(form);

                foreach (XElement pointElement in readElement.Elements("Point"))
                {
                    ProfilePoint point = new ProfilePoint();
                    point.Address = ReadAddress(pointElement, form);
                    point.Values = ReadValues(pointElement, form);
                    point.Kind = ReadKind(pointElement, form);
                    point.WordOrder = ReadWordOrder(pointElement, form);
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
            int code = ReadInt(element, "functionCode", int.MinValue, int.MaxValue);
            if (!Enum.IsDefined(typeof(ModbusFunction), code))
            {
                throw new InvalidDataException("Code de fonction inconnu : " + code + ".");
            }

            ModbusFunction function = (ModbusFunction)code;
            bool readsBits = function == ModbusFunction.ReadCoils
                             || function == ModbusFunction.ReadDiscreteInputs;
            int maxCount = readsBits ? MaxBitCount : MaxRegisterCount;

            int count = ReadInt(element, "registerCount", 1, maxCount);

            return new ReadForm(function, count);
        }

        /// <summary>L'adresse de départ, qui doit laisser la place de lire tous les points de la forme.</summary>
        private static ushort ReadAddress(XElement element, ReadForm form)
        {
            int address = ReadInt(element, "address", 0, 65535);
            if (address + form.Count > 65536)
            {
                throw new InvalidDataException("Adresse " + address + " : une lecture de " + form.Count
                                               + " point(s) dépasse l'adresse 65535.");
            }
            return (ushort)address;
        }

        private static ProbeResult ReadAnomaly(XElement element)
        {
            ReadForm form = ReadForm(element);
            ushort address = ReadAddress(element, form);

            switch (ReadText(element, "kind"))
            {
                case "NoResponse":
                    return ProbeResult.FromNoResponse(form.Function, address, form.Count);

                case "BadResponse":
                    return ProbeResult.FromBadResponse(form.Function, address, form.Count);

                case "OtherException":
                    return ProbeResult.FromException(form.Function, address,
                                                     (byte)ReadInt(element, "exceptionCode", 0, 255), form.Count);

                default:
                    throw new InvalidDataException("Type d'anomalie inconnu : \"" + ReadText(element, "kind") + "\".");
            }
        }

        /// <summary>
        /// Les valeurs lues. Un profil écrit à la main peut les laisser vides ;
        /// sinon il en faut exactement une par point de la forme.
        /// </summary>
        private static ushort[] ReadValues(XElement element, ReadForm form)
        {
            string[] parts = ReadText(element, "values")
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 0 && parts.Length != form.Count)
            {
                throw new InvalidDataException("Le point en " + ReadText(element, "address") + " a " + parts.Length
                                               + " valeur(s) alors que la forme en lit " + form.Count + ".");
            }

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

        /// <summary>Le type du point : un type connu, et permis pour la forme de lecture.</summary>
        private static ValueKind ReadKind(XElement element, ReadForm form)
        {
            string text = ReadText(element, "type");
            ValueKind kind;
            if (!Enum.TryParse(text, false, out kind) || !Enum.IsDefined(typeof(ValueKind), kind))
            {
                throw new InvalidDataException("Type inconnu : \"" + text + "\".");
            }
            if (!ValueKinds.IsAllowed(form, kind))
            {
                throw new InvalidDataException("Le type " + text + " n'est pas permis pour la forme " + form + ".");
            }
            return kind;
        }

        /// <summary>L'ordre des mots : obligatoire pour plusieurs registres, sans objet sinon.</summary>
        private static WordOrder ReadWordOrder(XElement element, ReadForm form)
        {
            if (!ValueKinds.NeedsWordOrder(form))
            {
                return WordOrder.HighWordFirst;
            }

            string text = ReadText(element, "wordOrder");
            WordOrder order;
            if (!Enum.TryParse(text, false, out order) || !Enum.IsDefined(typeof(WordOrder), order))
            {
                throw new InvalidDataException("Ordre des mots inconnu : \"" + text + "\".");
            }
            return order;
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

        /// <summary>Un texte qui doit être l'une des valeurs permises (casse comprise).</summary>
        private static string ReadChoice(XElement element, string attributeName, params string[] allowed)
        {
            string text = ReadText(element, attributeName);
            if (Array.IndexOf(allowed, text) < 0)
            {
                throw new InvalidDataException(attributeName + " : \"" + text + "\" n'est pas permis (attendu : "
                                               + string.Join(", ", allowed) + ").");
            }
            return text;
        }

        /// <summary>Un entier qui doit rester entre min et max (inclus).</summary>
        private static int ReadInt(XElement element, string attributeName, int min, int max)
        {
            string text = ReadText(element, attributeName);
            int value;
            if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
            {
                throw new InvalidDataException("Nombre illisible dans " + attributeName + " : \"" + text + "\".");
            }
            if (value < min || value > max)
            {
                throw new InvalidDataException(attributeName + " : " + value + " est hors limites (de "
                                               + min + " à " + max + ").");
            }
            return value;
        }
    }
}
