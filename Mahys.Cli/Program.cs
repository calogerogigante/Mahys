using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Threading;
using System.Xml.Linq;
using Mahys.Core;
using System.Globalization;

namespace Mahys.Cli
{
    internal static class Program
    {
        private static int _ko = 0;

        private static void Main()
        {
            VerifierScanRange();
            VerifierReadForm();
            VerifierProfilXml();
            VerifierProfilInvalide();
            VerifierProfilPlusieursPlages();
            VerifierProfilV3();
            VerifierInterpretation();
            VerifierEncodage();
            VerifierOuvertureConnexion();
            VerifierEnsembleDePlages();
            VerifierSondeContreFauxEsclave();

            Console.WriteLine();
            Console.WriteLine(_ko == 0 ? "Tout est OK." : _ko + " vérification(s) en échec !");
            Console.WriteLine("Appuie sur une touche pour quitter...");
            Console.ReadKey();
        }

        private static void Verifier(string description, bool condition)
        {
            Console.WriteLine((condition ? "[OK] " : "[KO] ") + description);
            if (!condition)
            {
                _ko++;
            }
        }

        // ------------------------------------------------------------------
        //  Le profil XML (construit à la main, sans appareil)
        // ------------------------------------------------------------------
        private static void VerifierProfilXml()
        {
            Console.WriteLine();
            Console.WriteLine("=== Profil XML ===");

            DeviceInfo appareil = new DeviceInfo();
            appareil.Brand = "Acme";
            appareil.Model = "PM-100";
            appareil.SlaveId = 3;
            appareil.BaudRate = 19200;
            appareil.Parity = "Even";
            appareil.PauseMs = 15;
            appareil.TimeoutMs = 700;

            ModbusFunction fc01 = ModbusFunction.ReadCoils;
            ModbusFunction fc03 = ModbusFunction.ReadHoldingRegisters;
            ModbusFunction fc04 = ModbusFunction.ReadInputRegisters;

            ScanReport rapport = new ScanReport();
            rapport.Add(new ReadForm(fc01), new[]
            {
                ProbeResult.FromValue(fc01, 10, 1)
            });
            rapport.Add(new ReadForm(fc03), new[]
            {
                ProbeResult.FromValue(fc03, 100, 1000),
                ProbeResult.FromValue(fc03, 101, 1001),
                ProbeResult.FromNoResponse(fc03, 102),
                ProbeResult.FromException(fc03, 103, 4)
            });
            rapport.Add(new ReadForm(fc03, 2), new[]
            {
                ProbeResult.FromValues(fc03, 400, new ushort[] { 4000, 4001 })
            });
            rapport.Add(new ReadForm(fc04), new[]
            {
                ProbeResult.FromNoResponse(fc04, 300)
            });

            XDocument brut = ProfileXmlWriter.Build(appareil, new ScanRange(0, 310), rapport,
                                                    new DateTime(2026, 11, 25, 18, 30, 0));

            // On relit le texte produit, comme le ferait un autre programme.
            XElement racine = XDocument.Parse(brut.ToString()).Root;

            Verifier("racine : " + racine.Name + " version " + (string)racine.Attribute("formatVersion")
                     + "  (attendu : MahysProfile version 4)",
                     racine.Name == "MahysProfile" && (string)racine.Attribute("formatVersion") == "4");

            XElement dev = racine.Element("Device");
            string texteDev = (string)dev.Attribute("brand") + " / " + (string)dev.Attribute("model");
            Verifier("appareil : " + texteDev + "  (attendu : Acme / PM-100)",
                     texteDev == "Acme / PM-100");

            XElement con = racine.Element("Connection");
            string texteCon = (string)con.Attribute("slaveId") + "," + (string)con.Attribute("baudRate") + ","
                              + (string)con.Attribute("parity") + "," + (string)con.Attribute("dataBits") + ","
                              + (string)con.Attribute("stopBits") + "," + (string)con.Attribute("pauseMs") + ","
                              + (string)con.Attribute("timeoutMs");
            Verifier("connexion : " + texteCon + "  (attendu : 3,19200,Even,8,One,15,700)",
                     texteCon == "3,19200,Even,8,One,15,700");

            XElement scan = racine.Element("Scan");
            string texteScan = string.Join(", ", scan.Elements("Range").Select(r =>
                                   (string)r.Attribute("start") + ".." + (string)r.Attribute("end")))
                               + " le " + (string)scan.Attribute("date");
            Verifier("scan : " + texteScan + "  (attendu : 0..310 le 2026-11-25T18:30:00)",
                     texteScan == "0..310 le 2026-11-25T18:30:00");

            // Un <Read> par forme qui a trouvé quelque chose : FC04 (silence seulement) n'en a pas.
            IEnumerable<XElement> lectures = racine.Element("Reads").Elements("Read");
            string formes = string.Join(",", lectures.Select(e =>
                (string)e.Attribute("functionCode") + "/" + (string)e.Attribute("registerCount")));
            Verifier("lectures (fonction/nombre) : " + formes + "  (attendu : 1/1,3/1,3/2)",
                     formes == "1/1,3/1,3/2");

            XElement lecture3x1 = lectures.First(e => (string)e.Attribute("functionCode") == "3"
                                                    && (string)e.Attribute("registerCount") == "1");
            string adresses = string.Join(",", lecture3x1.Elements("Point").Select(p => (string)p.Attribute("address")));
            Verifier("FC03 x1 : points " + adresses + "  (attendu : 100,101, sans les anomalies)",
                     adresses == "100,101");

            XElement point = lectures.First(e => (string)e.Attribute("registerCount") == "2")
                                     .Element("Point");
            string textePoint = (string)point.Attribute("address") + " = " + (string)point.Attribute("values")
                                + ", accès " + (string)point.Attribute("access")
                                + ", description \"" + (string)point.Attribute("description") + "\"";
            Verifier("FC03 x2 : " + textePoint + "  (attendu : 400 = 4000 4001, accès r, description vide)",
                     textePoint == "400 = 4000 4001, accès r, description \"\"");

            string typeX2 = (string)point.Attribute("type") + ", " + (string)point.Attribute("wordOrder");
            Verifier("FC03 x2 : type et ordre " + typeX2 + "  (attendu : Unsigned, HighWordFirst)",
                     typeX2 == "Unsigned, HighWordFirst");

            XElement pointX1 = lecture3x1.Element("Point");
            Verifier("FC03 x1 : type " + (string)pointX1.Attribute("type") + ", sans ordre des mots  (attendu : Unsigned)",
                     (string)pointX1.Attribute("type") == "Unsigned" && pointX1.Attribute("wordOrder") == null);

            XElement pointBit = lectures.First(e => (string)e.Attribute("functionCode") == "1").Element("Point");
            Verifier("FC01 : type " + (string)pointBit.Attribute("type") + "  (attendu : Bit)",
                     (string)pointBit.Attribute("type") == "Bit");

            string anomalies = string.Join(",", racine.Element("Anomalies").Elements("Anomaly").Select(a =>
                (string)a.Attribute("kind") + "@" + (string)a.Attribute("address")
                + (a.Attribute("exceptionCode") != null ? "/" + (string)a.Attribute("exceptionCode") : "")));
            Verifier("anomalies : " + anomalies
                     + "  (attendu : NoResponse@102,OtherException@103/4,NoResponse@300)",
                     anomalies == "NoResponse@102,OtherException@103/4,NoResponse@300");

            // Écriture réelle dans un fichier temporaire, puis relecture du fichier.
            string chemin = Path.Combine(Path.GetTempPath(), "mahys_test_profil.xml");
            ProfileXmlWriter.Save(chemin, appareil, new ScanRange(0, 310), rapport,
                                  new DateTime(2026, 11, 25, 18, 30, 0));

            string texteFichier = File.ReadAllText(chemin);
            XElement racineFichier = XDocument.Parse(texteFichier).Root;
            bool memeContenu = racineFichier.ToString() == racine.ToString();
            bool enteteUtf8 = texteFichier.Contains("encoding=\"utf-8\"");
            ScanProfile profil = ProfileXmlReader.Load(chemin);
            File.Delete(chemin);

            Verifier("fichier relu : contenu identique à la version en mémoire = " + memeContenu
                     + "  (attendu : True)", memeContenu);
            Verifier("le fichier déclare l'encodage utf-8 = " + enteteUtf8 + "  (attendu : True)",
                     enteteUtf8);


            // --- Relecture du fichier avec ProfileXmlReader ---
            string texteAppareil = profil.Device.Brand + "/" + profil.Device.Model
                                   + ", esclave " + profil.Device.SlaveId
                                   + ", " + profil.Device.BaudRate + " " + profil.Device.Parity
                                   + " " + profil.Device.DataBits + " " + profil.Device.StopBits;
            Verifier("profil relu, appareil : " + texteAppareil
                     + "  (attendu : Acme/PM-100, esclave 3, 19200 Even 8 One)",
                     texteAppareil == "Acme/PM-100, esclave 3, 19200 Even 8 One");

            string texteScanRelu = profil.Ranges + " le " + profil.ScanDate.ToString("s");
            Verifier("profil relu, scan : " + texteScanRelu + "  (attendu : 0..310 le 2026-11-25T18:30:00)",
                     texteScanRelu == "0..310 le 2026-11-25T18:30:00");

            string formesRelues = string.Join(",", profil.Reads.Select(l => l.Form.ToString()));
            Verifier("profil relu, formes : " + formesRelues + "  (attendu : FC01 x1,FC03 x1,FC03 x2)",
                     formesRelues == "FC01 x1,FC03 x1,FC03 x2");

            ProfileRead lectureRelue3x1 = profil.Reads.First(l => l.Form.Equals(new ReadForm(fc03)));
            string adressesRelues = string.Join(",", lectureRelue3x1.Points.Select(p => p.Address.ToString()));
            Verifier("profil relu, FC03 x1 : points " + adressesRelues + "  (attendu : 100,101)",
                     adressesRelues == "100,101");

            ProfilePoint pointRelu = profil.Reads.First(l => l.Form.Equals(new ReadForm(fc03, 2))).Points[0];
            string textePointRelu = pointRelu.Address + " = " + string.Join(" ", pointRelu.Values)
                                    + ", accès " + pointRelu.Access;
            Verifier("profil relu, FC03 x2 : " + textePointRelu + "  (attendu : 400 = 4000 4001, accès r)",
                     textePointRelu == "400 = 4000 4001, accès r");

            string anomaliesRelues = string.Join(",", profil.Anomalies.Select(a =>
                a.Outcome + "@" + a.Address + (a.Outcome == ProbeOutcome.OtherException ? "/" + a.ExceptionCode : "")));
            Verifier("profil relu, anomalies : " + anomaliesRelues
                     + "  (attendu : NoResponse@102,OtherException@103/4,NoResponse@300)",
                     anomaliesRelues == "NoResponse@102,OtherException@103/4,NoResponse@300");

            // Un fichier qui n'est pas un profil Mahys doit être refusé, avec une exception claire.
            bool refuseAutre = false;
            try
            {
                ProfileXmlReader.Parse(XDocument.Parse("<Autre />"));
            }
            catch (InvalidDataException)
            {
                refuseAutre = true;
            }
            Verifier("un XML qui n'est pas un profil est refusé = " + refuseAutre + "  (attendu : True)",
                     refuseAutre);

            // Idem pour une version de format que Mahys ne connaît pas.
            bool refuseVersion = false;
            try
            {
                ProfileXmlReader.Parse(XDocument.Parse("<MahysProfile formatVersion=\"99\" />"));
            }
            catch (InvalidDataException)
            {
                refuseVersion = true;
            }
            Verifier("une version de format inconnue est refusée = " + refuseVersion + "  (attendu : True)",
                     refuseVersion);
        }

        // ------------------------------------------------------------------
        //  Un profil modifié à la main : les valeurs hors limites sont refusées
        // ------------------------------------------------------------------
        private static void VerifierProfilInvalide()
        {
            Console.WriteLine();
            Console.WriteLine("=== Profil : valeurs hors limites ===");

            // Un profil valide dont on remplace quatre valeurs : esclave, parité, nombre de points, adresse.
            Verifier("profil de base (esclave 1, None, x1, adresse 100) accepté = "
                     + ProfilEstRefuse("1", "None", "1", "100") + "  (attendu : False, il est valide)",
                     !ProfilEstRefuse("1", "None", "1", "100"));

            Verifier("esclave 300 refusé = " + ProfilEstRefuse("300", "None", "1", "100") + "  (attendu : True)",
                     ProfilEstRefuse("300", "None", "1", "100"));

            Verifier("parité Space refusée = " + ProfilEstRefuse("1", "Space", "1", "100") + "  (attendu : True)",
                     ProfilEstRefuse("1", "Space", "1", "100"));

            Verifier("FC03 en 126 registres refusé = " + ProfilEstRefuse("1", "None", "126", "100") + "  (attendu : True)",
                     ProfilEstRefuse("1", "None", "126", "100"));

            Verifier("adresse 65535 lue en paire refusée = " + ProfilEstRefuse("1", "None", "2", "65535") + "  (attendu : True)",
                     ProfilEstRefuse("1", "None", "2", "65535"));

            Verifier("adresse 70000 refusée (et non transformée en 4464) = "
                     + ProfilEstRefuse("1", "None", "1", "70000") + "  (attendu : True)",
                     ProfilEstRefuse("1", "None", "1", "70000"));

            Verifier("adresse 65535 lue seule acceptée = " + !ProfilEstRefuse("1", "None", "1", "65535") + "  (attendu : True)",
                     !ProfilEstRefuse("1", "None", "1", "65535"));

            Verifier("adresse 65534 lue en paire acceptée = " + !ProfilEstRefuse("1", "None", "2", "65534") + "  (attendu : True)",
                     !ProfilEstRefuse("1", "None", "2", "65534"));
        }

        /// <summary>
        /// Construit un petit profil avec les valeurs données et dit si le lecteur le refuse.
        /// </summary>
        private static bool ProfilEstRefuse(string esclave, string parite, string nombre, string adresse)
        {
            string xml = "<MahysProfile formatVersion=\"4\">"
                + "<Device brand=\"A\" model=\"B\" />"
                + "<Connection slaveId=\"" + esclave + "\" baudRate=\"38400\" parity=\"" + parite
                + "\" dataBits=\"8\" stopBits=\"One\" pauseMs=\"30\" timeoutMs=\"500\" />"
                + "<Scan date=\"2026-11-25T18:30:00\"><Range start=\"0\" end=\"100\" /></Scan>"
                + "<Reads><Read functionCode=\"3\" registerCount=\"" + nombre + "\">"
                + "<Point address=\"" + adresse + "\" type=\"Unsigned\" wordOrder=\"HighWordFirst\""
                + " values=\"\" access=\"r\" description=\"\" />"
                + "</Read></Reads>"
                + "<Anomalies />"
                + "</MahysProfile>";

            try
            {
                ProfileXmlReader.Parse(XDocument.Parse(xml));
                return false;
            }
            catch (InvalidDataException)
            {
                return true;
            }
        }

        private static void VerifierProfilPlusieursPlages()
        {
            Console.WriteLine();
            Console.WriteLine("=== Profil XML : plusieurs plages ===");

            ModbusFunction fc03 = ModbusFunction.ReadHoldingRegisters;
            ScanReport rapport = new ScanReport();
            rapport.Add(new ReadForm(fc03), new[]
            {
                ProbeResult.FromValue(fc03, 1000, 1234),
                ProbeResult.FromValue(fc03, 40000, 5678)
            });

            ScanRangeSet plages = new ScanRangeSet(new[] { new ScanRange(40000, 40010), new ScanRange(1000, 1005) });
            DateTime date = new DateTime(2026, 11, 28, 14, 0, 0);

            // Ce qui est écrit : une ligne Range par plage, triées.
            XDocument document = ProfileXmlWriter.Build(new DeviceInfo(), plages, rapport, date);
            XElement scan = document.Root.Element("Scan");
            string plagesEcrites = string.Join(",", scan.Elements("Range").Select(r =>
                (string)r.Attribute("start") + ".." + (string)r.Attribute("end")));
            Verifier("plages écrites dans le fichier : " + plagesEcrites
                     + "  (attendu : 1000..1005,40000..40010, triées)",
                     plagesEcrites == "1000..1005,40000..40010");

            // Écriture dans un fichier, puis relecture.
            string chemin = Path.Combine(Path.GetTempPath(), "mahys_test_plages.xml");
            ProfileXmlWriter.Save(chemin, new DeviceInfo(), plages, rapport, date);
            ScanProfile relu = ProfileXmlReader.Load(chemin);
            File.Delete(chemin);

            Verifier("plages relues : " + relu.Ranges + "  (attendu : 1000..1005, 40000..40010)",
                     relu.Ranges.ToString() == "1000..1005, 40000..40010");

            string pointsRelus = string.Join(",", relu.Reads.SelectMany(l => l.Points).Select(p => p.Address.ToString()));
            Verifier("points relus : " + pointsRelus + "  (attendu : 1000,40000)",
                     pointsRelus == "1000,40000");

            // Un profil écrit à la main, avec des plages qui se chevauchent : elles sont fusionnées.
            ScanProfile fusionne = ProfileXmlReader.Parse(XDocument.Parse(ProfilAvecScan(
                "<Range start=\"10\" end=\"20\" /><Range start=\"15\" end=\"30\" />", "4")));
            Verifier("plages 10..20 et 15..30 relues : " + fusionne.Ranges + "  (attendu : 10..30)",
                     fusionne.Ranges.ToString() == "10..30");

            // Les profils refusés.
            bool refuseSansPlage = XmlProfilEstRefuse(ProfilAvecScan("", "4"));
            Verifier("profil sans aucune plage refusé = " + refuseSansPlage + "  (attendu : True)",
                     refuseSansPlage);

            bool refuse70000 = XmlProfilEstRefuse(ProfilAvecScan("<Range start=\"0\" end=\"70000\" />", "4"));
            Verifier("plage finissant à 70000 refusée = " + refuse70000 + "  (attendu : True)",
                     refuse70000);

            bool refuseVersion1 = XmlProfilEstRefuse(ProfilAvecScan("<Range start=\"0\" end=\"100\" />", "1"));
            Verifier("ancien format (version 1) refusé = " + refuseVersion1 + "  (attendu : True)",
                     refuseVersion1);
            bool refuseVersion2 = XmlProfilEstRefuse(ProfilAvecScan("<Range start=\"0\" end=\"100\" />", "2"));
            Verifier("ancien format (version 2) refusé = " + refuseVersion2 + "  (attendu : True)",
                     refuseVersion2);
            bool refuseVersion3 = XmlProfilEstRefuse(ProfilAvecScan("<Range start=\"0\" end=\"100\" />", "3"));
            Verifier("ancien format (version 3) refusé = " + refuseVersion3 + "  (attendu : True)",
                     refuseVersion3);
        }

        // ------------------------------------------------------------------
        //  Profil v3 : types permis, type et ordre des mots écrits puis relus
        // ------------------------------------------------------------------
        private static string TypesPermis(ReadForm forme)
        {
            return string.Join(",", ValueKinds.AllowedFor(forme));
        }

        private static void VerifierProfilV3()
        {
            Console.WriteLine();
            Console.WriteLine("=== Profil v3 : types et ordre des mots ===");

            ModbusFunction fc01 = ModbusFunction.ReadCoils;
            ModbusFunction fc03 = ModbusFunction.ReadHoldingRegisters;
            ReadForm x1 = new ReadForm(fc03, 1);
            ReadForm x2 = new ReadForm(fc03, 2);
            ReadForm x4 = new ReadForm(fc03, 4);

            string permisBits = TypesPermis(new ReadForm(fc01));
            Verifier("types permis FC01 : " + permisBits + "  (attendu : Bit)", permisBits == "Bit");
            string permisX1 = TypesPermis(x1);
            Verifier("types permis FC03 x1 : " + permisX1 + "  (attendu : Unsigned,Signed,Binary)",
                     permisX1 == "Unsigned,Signed,Binary");
            string permisX2 = TypesPermis(x2);
            Verifier("types permis FC03 x2 : " + permisX2 + "  (attendu : Unsigned,Signed,Float32,Binary)",
                     permisX2 == "Unsigned,Signed,Float32,Binary");
            string permisX4 = TypesPermis(x4);
            Verifier("types permis FC03 x4 : " + permisX4 + "  (attendu : Unsigned,Signed,Float64,Binary)",
                     permisX4 == "Unsigned,Signed,Float64,Binary");

            // Un profil construit à la main, comme le fera l'onglet rapport.
            ScanProfile profil = new ScanProfile();
            profil.Device.Brand = "Acme";
            profil.Device.Model = "PM-100";
            profil.Ranges = new ScanRangeSet(new[] { new ScanRange(0, 500) });
            profil.ScanDate = new DateTime(2026, 12, 2, 10, 0, 0);

            ProfileRead bits = new ProfileRead(new ReadForm(fc01));
            bits.Points.Add(new ProfilePoint { Address = 10, Values = new ushort[] { 1 }, Kind = ValueKind.Bit, Description = "Contact" });
            ProfileRead simples = new ProfileRead(x1);
            simples.Points.Add(new ProfilePoint { Address = 110, Values = new ushort[] { 1025 }, Kind = ValueKind.Binary, Description = "Mot d'état" });
            ProfileRead paires = new ProfileRead(x2);
            paires.Points.Add(new ProfilePoint
            {
                Address = 200,
                Values = new ushort[] { 17142, 59769 },
                Kind = ValueKind.Float32,
                WordOrder = WordOrder.LowWordFirst,
                Description = "Tension L1"
            });
            ProfileRead quadruples = new ProfileRead(x4);
            quadruples.Points.Add(new ProfilePoint
            {
                Address = 500,
                Values = new ushort[] { 0, 0, 0, 5 },
                Kind = ValueKind.Signed,
                WordOrder = WordOrder.HighWordFirst,
                Description = "Compteur"
            });
            profil.Reads.AddRange(new[] { bits, simples, paires, quadruples });

            // Ce qui est écrit : l'ordre des mots seulement pour plusieurs registres.
            XElement racine = ProfileXmlWriter.Build(profil).Root;
            List<XElement> pointsEcrits = racine.Element("Reads").Elements("Read")
                                                .Select(r => r.Element("Point")).ToList();
            string typesEcrits = string.Join(",", pointsEcrits.Select(p => (string)p.Attribute("type")));
            Verifier("types écrits : " + typesEcrits + "  (attendu : Bit,Binary,Float32,Signed)",
                     typesEcrits == "Bit,Binary,Float32,Signed");
            string ordresEcrits = string.Join(",", pointsEcrits.Select(p =>
                (string)p.Attribute("wordOrder") ?? "-"));
            Verifier("ordres écrits : " + ordresEcrits + "  (attendu : -,-,LowWordFirst,HighWordFirst)",
                     ordresEcrits == "-,-,LowWordFirst,HighWordFirst");

            // Écriture dans un fichier puis relecture.
            string chemin = Path.Combine(Path.GetTempPath(), "mahys_test_v3.xml");
            ProfileXmlWriter.Save(chemin, profil);
            ScanProfile relu = ProfileXmlReader.Load(chemin);
            File.Delete(chemin);

            string resume = string.Join(" | ", relu.Reads.Select(r =>
            {
                ProfilePoint p = r.Points[0];
                return r.Form + " @" + p.Address + " " + p.Kind + " " + p.WordOrder + " \"" + p.Description + "\" = "
                       + string.Join(" ", p.Values);
            }));
            string attendu = "FC01 x1 @10 Bit HighWordFirst \"Contact\" = 1"
                           + " | FC03 x1 @110 Binary HighWordFirst \"Mot d'état\" = 1025"
                           + " | FC03 x2 @200 Float32 LowWordFirst \"Tension L1\" = 17142 59769"
                           + " | FC03 x4 @500 Signed HighWordFirst \"Compteur\" = 0 0 0 5";
            Verifier("profil relu : " + resume, resume == attendu);

            // Un point non présent dans le profil n'est pas écrit : ici 1 seul point par forme.
            Verifier("un seul point par forme dans le fichier : "
                     + string.Join(",", relu.Reads.Select(r => r.Points.Count)) + "  (attendu : 1,1,1,1)",
                     relu.Reads.All(r => r.Points.Count == 1));

            // Les profils v3 invalides sont refusés.
            Verifier("Float32 sur 1 registre refusé = " + ProfilV3EstRefuse(3, 1, "Float32", null) + "  (attendu : True)",
                     ProfilV3EstRefuse(3, 1, "Float32", null));
            Verifier("Float64 sur 2 registres refusé = " + ProfilV3EstRefuse(3, 2, "Float64", "HighWordFirst") + "  (attendu : True)",
                     ProfilV3EstRefuse(3, 2, "Float64", "HighWordFirst"));
            Verifier("Bit sur FC03 refusé = " + ProfilV3EstRefuse(3, 1, "Bit", null) + "  (attendu : True)",
                     ProfilV3EstRefuse(3, 1, "Bit", null));
            Verifier("Unsigned sur FC01 refusé = " + ProfilV3EstRefuse(1, 1, "Unsigned", null) + "  (attendu : True)",
                     ProfilV3EstRefuse(1, 1, "Unsigned", null));
            Verifier("type inconnu (Hex) refusé = " + ProfilV3EstRefuse(3, 1, "Hex", null) + "  (attendu : True)",
                     ProfilV3EstRefuse(3, 1, "Hex", null));
            Verifier("2 registres sans ordre des mots refusé = " + ProfilV3EstRefuse(3, 2, "Unsigned", null) + "  (attendu : True)",
                     ProfilV3EstRefuse(3, 2, "Unsigned", null));
            Verifier("ordre des mots inconnu (Middle) refusé = " + ProfilV3EstRefuse(3, 2, "Unsigned", "Middle") + "  (attendu : True)",
                     ProfilV3EstRefuse(3, 2, "Unsigned", "Middle"));
            Verifier("Unsigned sur 5 registres refusé = " + ProfilV3EstRefuse(3, 5, "Unsigned", "HighWordFirst") + "  (attendu : True)",
                     ProfilV3EstRefuse(3, 5, "Unsigned", "HighWordFirst"));
            Verifier("Float32 sur 2 registres, poids faible d'abord, accepté = " + !ProfilV3EstRefuse(3, 2, "Float32", "LowWordFirst") + "  (attendu : True)",
                     !ProfilV3EstRefuse(3, 2, "Float32", "LowWordFirst"));
            Verifier("Binary sur 5 registres accepté = " + !ProfilV3EstRefuse(3, 5, "Binary", "HighWordFirst") + "  (attendu : True)",
                     !ProfilV3EstRefuse(3, 5, "Binary", "HighWordFirst"));
            Verifier("Bit sur FC01 accepté = " + !ProfilV3EstRefuse(1, 1, "Bit", null) + "  (attendu : True)",
                     !ProfilV3EstRefuse(1, 1, "Bit", null));
        }

        /// <summary>Un petit profil v3 avec un point dont on choisit la forme, le type et l'ordre des mots.</summary>
        private static bool ProfilV3EstRefuse(int fonction, int nombre, string type, string ordre)
        {
            string attributOrdre = (ordre == null) ? "" : " wordOrder=\"" + ordre + "\"";
            string xml = "<MahysProfile formatVersion=\"4\">"
                + "<Device brand=\"A\" model=\"B\" />"
                + "<Connection slaveId=\"1\" baudRate=\"38400\" parity=\"None\" dataBits=\"8\" stopBits=\"One\" pauseMs=\"30\" timeoutMs=\"500\" />"
                + "<Scan date=\"2026-11-25T18:30:00\"><Range start=\"0\" end=\"200\" /></Scan>"
                + "<Reads><Read functionCode=\"" + fonction + "\" registerCount=\"" + nombre + "\">"
                + "<Point address=\"100\" type=\"" + type + "\"" + attributOrdre
                + " values=\"\" access=\"r\" description=\"\" />"
                + "</Read></Reads>"
                + "<Anomalies />"
                + "</MahysProfile>";
            return XmlProfilEstRefuse(xml);
        }

        /// <summary>Un petit profil valide dont on choisit le contenu de Scan et la version du format.</summary>
        private static string ProfilAvecScan(string contenuScan, string version)
        {
            return "<MahysProfile formatVersion=\"" + version + "\">"
                + "<Device brand=\"A\" model=\"B\" />"
                + "<Connection slaveId=\"1\" baudRate=\"38400\" parity=\"None\" dataBits=\"8\" stopBits=\"One\" pauseMs=\"30\" timeoutMs=\"500\" />"
                + "<Scan date=\"2026-11-28T14:00:00\">" + contenuScan + "</Scan>"
                + "<Reads />"
                + "<Anomalies />"
                + "</MahysProfile>";
        }

        private static bool XmlProfilEstRefuse(string xml)
        {
            try
            {
                ProfileXmlReader.Parse(XDocument.Parse(xml));
                return false;
            }
            catch (InvalidDataException)
            {
                return true;
            }
        }

        // ------------------------------------------------------------------
        //  Lire les registres sous toutes leurs formes (sans matériel)
        // ------------------------------------------------------------------
        private static void VerifierInterpretation()
        {
            Console.WriteLine();
            Console.WriteLine("=== Interprétation des valeurs ===");

            string binaire = ValueInterpreter.ToBinary(new ushort[] { 0x0001, 0x8000 });
            Verifier("binaire de 0x0001 0x8000 : " + binaire + "  (attendu : 0000000000000001 1000000000000000)",
                     binaire == "0000000000000001 1000000000000000");

            ulong nonSigne = ValueInterpreter.ToUnsigned(new ushort[] { 65535 }, WordOrder.HighWordFirst);
            long signe = ValueInterpreter.ToSigned(new ushort[] { 65535 }, WordOrder.HighWordFirst);
            Verifier("un registre à 65535 : non signé " + nonSigne + ", signé " + signe + "  (attendu : 65535 et -1)",
                     nonSigne == 65535 && signe == -1);

            ulong fortD = ValueInterpreter.ToUnsigned(new ushort[] { 1, 2 }, WordOrder.HighWordFirst);
            ulong faibleD = ValueInterpreter.ToUnsigned(new ushort[] { 1, 2 }, WordOrder.LowWordFirst);
            Verifier("registres 1 et 2 : poids fort d'abord " + fortD + ", poids faible d'abord " + faibleD
                     + "  (attendu : 65538 et 131073)",
                     fortD == 65538 && faibleD == 131073);

            long deux = ValueInterpreter.ToSigned(new ushort[] { 0xFFFF, 0xFFFE }, WordOrder.HighWordFirst);
            Verifier("2 registres 0xFFFF 0xFFFE signé : " + deux + "  (attendu : -2)", deux == -2);

            long trois = ValueInterpreter.ToSigned(new ushort[] { 0xFFFF, 0xFFFF, 0xFFFE }, WordOrder.HighWordFirst);
            Verifier("3 registres 0xFFFF 0xFFFF 0xFFFE signé (48 bits) : " + trois + "  (attendu : -2)", trois == -2);

            long quatre = ValueInterpreter.ToSigned(new ushort[] { 0xFFFF, 0xFFFF, 0xFFFF, 0xFFFF }, WordOrder.HighWordFirst);
            Verifier("4 registres à 0xFFFF signé : " + quatre + "  (attendu : -1)", quatre == -1);

            ulong quatreNonSigne = ValueInterpreter.ToUnsigned(new ushort[] { 0, 0, 0, 1 }, WordOrder.LowWordFirst);
            Verifier("4 registres 0 0 0 1, poids faible d'abord : " + quatreNonSigne
                     + "  (attendu : 281474976710656, soit 1 décalé de 48 bits)",
                     quatreNonSigne == 281474976710656UL);

            // Le float 123,456, une fois avec le poids fort d'abord, une fois avec le poids faible d'abord.
            uint bitsFloat = BitConverter.ToUInt32(BitConverter.GetBytes(123.456f), 0);
            ushort fort = (ushort)(bitsFloat >> 16);
            ushort faible = (ushort)(bitsFloat & 0xFFFF);
            float f1 = ValueInterpreter.ToFloat(new ushort[] { fort, faible }, WordOrder.HighWordFirst);
            float f2 = ValueInterpreter.ToFloat(new ushort[] { faible, fort }, WordOrder.LowWordFirst);
            Verifier("float 123,456 dans les deux ordres : " + f1 + " et " + f2 + "  (attendu : 123.456 deux fois)",
                     Math.Abs(f1 - 123.456f) < 0.001f && Math.Abs(f2 - 123.456f) < 0.001f);

            // Le double 1,5 sur 4 registres.
            ulong bitsDouble = (ulong)BitConverter.DoubleToInt64Bits(1.5);
            ushort[] motsDouble = new ushort[]
            {
                (ushort)((bitsDouble >> 48) & 0xFFFF),
                (ushort)((bitsDouble >> 32) & 0xFFFF),
                (ushort)((bitsDouble >> 16) & 0xFFFF),
                (ushort)(bitsDouble & 0xFFFF)
            };
            double d = ValueInterpreter.ToDouble(motsDouble, WordOrder.HighWordFirst);
            Verifier("double sur 4 registres : " + d + "  (attendu : 1,5)", d == 1.5);

            bool refuse = LeveArgumentException(() => ValueInterpreter.ToFloat(new ushort[] { 1 }, WordOrder.HighWordFirst))
                          && LeveArgumentException(() => ValueInterpreter.ToUnsigned(new ushort[0], WordOrder.HighWordFirst))
                          && LeveArgumentException(() => ValueInterpreter.ToUnsigned(new ushort[5], WordOrder.HighWordFirst));
            Verifier("float sur 1 registre, entier sur 0 ou 5 registres : tous refusés = " + refuse + "  (attendu : True)",
                     refuse);
        }

        // ------------------------------------------------------------------
        //  Encodage d'une valeur saisie en registres (sans matériel)
        // ------------------------------------------------------------------
        private static void VerifierMots(string description, EncodeResult resultat, string attendu)
        {
            string obtenu = resultat.Succeeded
                            ? string.Join(" ", resultat.Words)
                            : "refusé : " + resultat.Error;
            Verifier(description + " : " + obtenu + "  (attendu : " + attendu + ")", obtenu == attendu);
        }

        private static void VerifierEncodage()
        {
            Console.WriteLine();
            Console.WriteLine("=== Encodage des valeurs à écrire ===");

            CultureInfo inv = CultureInfo.InvariantCulture;
            ReadForm coil = new ReadForm(ModbusFunction.ReadCoils);
            ReadForm x1 = new ReadForm(ModbusFunction.ReadHoldingRegisters);
            ReadForm x2 = new ReadForm(ModbusFunction.ReadHoldingRegisters, 2);
            ReadForm x3 = new ReadForm(ModbusFunction.ReadHoldingRegisters, 3);
            ReadForm x4 = new ReadForm(ModbusFunction.ReadHoldingRegisters, 4);
            WordOrder haut = WordOrder.HighWordFirst;
            WordOrder bas = WordOrder.LowWordFirst;

            // Qui est inscriptible
            Verifier("FC01 et FC03 inscriptibles, FC02 et FC04 non",
                     ValueKinds.IsWritable(coil) && ValueKinds.IsWritable(x1)
                     && !ValueKinds.IsWritable(new ReadForm(ModbusFunction.ReadDiscreteInputs))
                     && !ValueKinds.IsWritable(new ReadForm(ModbusFunction.ReadInputRegisters)));

            // Bit
            VerifierMots("Bit « 1 »", ValueEncoder.Encode(coil, ValueKind.Bit, haut, "1", inv), "1");
            VerifierMots("Bit « 0 »", ValueEncoder.Encode(coil, ValueKind.Bit, haut, "0", inv), "0");
            VerifierMots("Bit « 2 »", ValueEncoder.Encode(coil, ValueKind.Bit, haut, "2", inv), "refusé : NotABit");
            VerifierMots("Bit « true »", ValueEncoder.Encode(coil, ValueKind.Bit, haut, "true", inv), "refusé : NotABit");
            VerifierMots("Bit vide", ValueEncoder.Encode(coil, ValueKind.Bit, haut, "  ", inv), "refusé : Empty");

            // Non signé
            VerifierMots("Non signé x1 « 1000 »", ValueEncoder.Encode(x1, ValueKind.Unsigned, haut, "1000", inv), "1000");
            VerifierMots("Non signé x1 « 65535 »", ValueEncoder.Encode(x1, ValueKind.Unsigned, haut, "65535", inv), "65535");
            VerifierMots("Non signé x1 « 65536 »", ValueEncoder.Encode(x1, ValueKind.Unsigned, haut, "65536", inv), "refusé : OutOfRange");
            VerifierMots("Non signé x1 « -1 »", ValueEncoder.Encode(x1, ValueKind.Unsigned, haut, "-1", inv), "refusé : OutOfRange");
            VerifierMots("Non signé x1 « 12.5 »", ValueEncoder.Encode(x1, ValueKind.Unsigned, haut, "12.5", inv), "refusé : NotAnInteger");
            VerifierMots("Non signé x1 « abc »", ValueEncoder.Encode(x1, ValueKind.Unsigned, haut, "abc", inv), "refusé : NotAnInteger");

            EncodeResult trop = ValueEncoder.Encode(x1, ValueKind.Unsigned, haut, "65536", inv);
            Verifier("bornes d'un non signé sur 1 registre : " + trop.Minimum + " .. " + trop.Maximum + "  (attendu : 0 .. 65535)",
                     trop.Minimum == "0" && trop.Maximum == "65535");

            VerifierMots("Non signé x2 « 65537001 », poids fort d'abord",
                         ValueEncoder.Encode(x2, ValueKind.Unsigned, haut, "65537001", inv), "1000 1001");
            VerifierMots("Non signé x2 « 65537001 », poids faible d'abord",
                         ValueEncoder.Encode(x2, ValueKind.Unsigned, bas, "65537001", inv), "1001 1000");
            VerifierMots("Non signé x2 « 65,537,001 » (milliers)",
                         ValueEncoder.Encode(x2, ValueKind.Unsigned, haut, "65,537,001", inv), "1000 1001");
            VerifierMots("Non signé x2 « 4294967295 »",
                         ValueEncoder.Encode(x2, ValueKind.Unsigned, haut, "4294967295", inv), "65535 65535");
            VerifierMots("Non signé x2 « 4294967296 »",
                         ValueEncoder.Encode(x2, ValueKind.Unsigned, haut, "4294967296", inv), "refusé : OutOfRange");
            VerifierMots("Non signé x4 « 18446744073709551615 »",
                         ValueEncoder.Encode(x4, ValueKind.Unsigned, haut, "18446744073709551615", inv), "65535 65535 65535 65535");
            VerifierMots("Non signé x4 « 18446744073709551616 »",
                         ValueEncoder.Encode(x4, ValueKind.Unsigned, haut, "18446744073709551616", inv), "refusé : OutOfRange");

            // Signé
            VerifierMots("Signé x1 « -1 »", ValueEncoder.Encode(x1, ValueKind.Signed, haut, "-1", inv), "65535");
            VerifierMots("Signé x1 « 32767 »", ValueEncoder.Encode(x1, ValueKind.Signed, haut, "32767", inv), "32767");
            VerifierMots("Signé x1 « -32768 »", ValueEncoder.Encode(x1, ValueKind.Signed, haut, "-32768", inv), "32768");
            VerifierMots("Signé x1 « 32768 »", ValueEncoder.Encode(x1, ValueKind.Signed, haut, "32768", inv), "refusé : OutOfRange");
            VerifierMots("Signé x1 « -32769 »", ValueEncoder.Encode(x1, ValueKind.Signed, haut, "-32769", inv), "refusé : OutOfRange");
            VerifierMots("Signé x2 « -2 »", ValueEncoder.Encode(x2, ValueKind.Signed, haut, "-2", inv), "65535 65534");
            VerifierMots("Signé x3 « -2 » (48 bits)", ValueEncoder.Encode(x3, ValueKind.Signed, haut, "-2", inv), "65535 65535 65534");
            VerifierMots("Signé x4 « -1 »", ValueEncoder.Encode(x4, ValueKind.Signed, haut, "-1", inv), "65535 65535 65535 65535");
            VerifierMots("Signé x4, plus petit entier 64 bits",
                         ValueEncoder.Encode(x4, ValueKind.Signed, haut, "-9223372036854775808", inv), "32768 0 0 0");
            VerifierMots("Signé x4, plus grand entier 64 bits",
                         ValueEncoder.Encode(x4, ValueKind.Signed, haut, "9223372036854775807", inv), "32767 65535 65535 65535");
            VerifierMots("Signé x4 « 9223372036854775808 »",
                         ValueEncoder.Encode(x4, ValueKind.Signed, haut, "9223372036854775808", inv), "refusé : OutOfRange");

            // Float 32 (123,456 = registres 17142 et 59769 : ce sont ceux du faux esclave)
            VerifierMots("Float32 « 123.456 », poids fort d'abord",
                         ValueEncoder.Encode(x2, ValueKind.Float32, haut, "123.456", inv), "17142 59769");
            VerifierMots("Float32 « 123.456 », poids faible d'abord",
                         ValueEncoder.Encode(x2, ValueKind.Float32, bas, "123.456", inv), "59769 17142");
            VerifierMots("Float32 « 1.5 »", ValueEncoder.Encode(x2, ValueKind.Float32, haut, "1.5", inv), "16320 0");
            VerifierMots("Float32 « 1,5 » (virgule française)",
                         ValueEncoder.Encode(x2, ValueKind.Float32, haut, "1,5", new CultureInfo("fr-FR")), "16320 0");
            VerifierMots("Float32 « abc »", ValueEncoder.Encode(x2, ValueKind.Float32, haut, "abc", inv), "refusé : NotANumber");
            VerifierMots("Float32 « NaN »", ValueEncoder.Encode(x2, ValueKind.Float32, haut, "NaN", inv), "refusé : NotFinite");
            VerifierMots("Float32 « Infinity »", ValueEncoder.Encode(x2, ValueKind.Float32, haut, "Infinity", inv), "refusé : NotFinite");
            VerifierMots("Float32 « 1e39 »", ValueEncoder.Encode(x2, ValueKind.Float32, haut, "1e39", inv), "refusé : OutOfRange");

            EncodeResult aller = ValueEncoder.Encode(x2, ValueKind.Float32, bas, "123.456", inv);
            float retour = ValueInterpreter.ToFloat(aller.Words, bas);
            Verifier("aller-retour Float32 poids faible d'abord : " + retour + "  (attendu : 123,456)",
                     Math.Abs(retour - 123.456f) < 0.0001f);

            // Float 64
            VerifierMots("Float64 « 1.5 »", ValueEncoder.Encode(x4, ValueKind.Float64, haut, "1.5", inv), "16376 0 0 0");
            EncodeResult aller64 = ValueEncoder.Encode(x4, ValueKind.Float64, bas, "-2.25", inv);
            double retour64 = ValueInterpreter.ToDouble(aller64.Words, bas);
            Verifier("aller-retour Float64 poids faible d'abord : " + retour64 + "  (attendu : -2,25)", retour64 == -2.25);

            // Binaire
            VerifierMots("Binaire x1 « 0000001111101111 »",
                         ValueEncoder.Encode(x1, ValueKind.Binary, haut, "0000001111101111", inv), "1007");
            VerifierMots("Binaire x2 avec espace",
                         ValueEncoder.Encode(x2, ValueKind.Binary, haut, "0000000000000001 1000000000000000", inv), "1 32768");
            VerifierMots("Binaire x2 sans espace",
                         ValueEncoder.Encode(x2, ValueKind.Binary, haut, "00000000000000011000000000000000", inv), "1 32768");
            VerifierMots("Binaire x1 « 101 »",
                         ValueEncoder.Encode(x1, ValueKind.Binary, haut, "101", inv), "refusé : WrongBinaryLength");
            VerifierMots("Binaire x2 avec 16 chiffres seulement",
                         ValueEncoder.Encode(x2, ValueKind.Binary, haut, "0000000000000001", inv), "refusé : WrongBinaryLength");
            VerifierMots("Binaire x1 avec un « 2 »",
                         ValueEncoder.Encode(x1, ValueKind.Binary, haut, "0000001111101112", inv), "refusé : NotBinary");

            EncodeResult court = ValueEncoder.Encode(x2, ValueKind.Binary, haut, "1", inv);
            Verifier("chiffres attendus pour un binaire sur 2 registres : " + court.ExpectedBits + "  (attendu : 32)",
                     court.ExpectedBits == 32);

            // Un type qui n'est pas permis pour la forme : erreur de programmation, pas de saisie
            Verifier("Float32 sur 1 registre : refusé",
                     LeveArgumentException(() => ValueEncoder.Encode(x1, ValueKind.Float32, haut, "1", inv)));
            Verifier("Non signé sur un coil : refusé",
                     LeveArgumentException(() => ValueEncoder.Encode(coil, ValueKind.Unsigned, haut, "1", inv)));
        }

        /// <summary>Dit si l'action lève bien une ArgumentException (ou une de ses sous-classes).</summary>
        private static bool LeveArgumentException(Action action)
        {
            try
            {
                action();
                return false;
            }
            catch (ArgumentException)
            {
                return true;
            }
        }

        // ------------------------------------------------------------------
        //  Ouvrir une connexion avec un DeviceInfo : réglages refusés (sans matériel)
        // ------------------------------------------------------------------
        private static void VerifierOuvertureConnexion()
        {
            Console.WriteLine();
            Console.WriteLine("=== Ouverture d'une connexion : réglages refusés ===");

            // Le port COM99 n'existe pas : si la vérification passe, c'est que le refus
            // a lieu avant toute tentative d'ouverture du port.
            DeviceInfo mauvaiseParite = new DeviceInfo();
            mauvaiseParite.Parity = "Space";
            bool refuseParite = LeveArgumentException(() => SerialModbusConnection.Open("COM99", mauvaiseParite, 500));
            Verifier("parité Space refusée = " + refuseParite + "  (attendu : True)", refuseParite);

            DeviceInfo mauvaisArret = new DeviceInfo();
            mauvaisArret.StopBits = "OnePointFive";
            bool refuseArret = LeveArgumentException(() => SerialModbusConnection.Open("COM99", mauvaisArret, 500));
            Verifier("bits d'arrêt OnePointFive refusés = " + refuseArret + "  (attendu : True)", refuseArret);

            DeviceInfo mauvaisesDonnees = new DeviceInfo();
            mauvaisesDonnees.DataBits = 9;
            bool refuseDonnees = LeveArgumentException(() => SerialModbusConnection.Open("COM99", mauvaisesDonnees, 500));
            Verifier("9 bits de données refusés = " + refuseDonnees + "  (attendu : True)", refuseDonnees);
        }

        // ------------------------------------------------------------------
        //  Plusieurs plages d'adresses (sans matériel)
        // ------------------------------------------------------------------
        private static void VerifierEnsembleDePlages()
        {
            Console.WriteLine();
            Console.WriteLine("=== Ensemble de plages ===");

            ScanRangeSet une = new ScanRangeSet(new[] { new ScanRange(10, 20) });
            Verifier("une seule plage : " + une + ", " + une.Count + " adresses  (attendu : 10..20, 11 adresses)",
                     une.ToString() == "10..20" && une.Count == 11);

            ScanRangeSet deux = new ScanRangeSet(new[] { new ScanRange(40000, 40010), new ScanRange(1000, 1005) });
            Verifier("deux plages séparées, données dans le désordre : " + deux + ", " + deux.Count
                     + " adresses  (attendu : 1000..1005, 40000..40010, 17 adresses)",
                     deux.ToString() == "1000..1005, 40000..40010" && deux.Count == 17);

            ScanRangeSet chevauche = new ScanRangeSet(new[] { new ScanRange(10, 20), new ScanRange(15, 30) });
            Verifier("plages qui se chevauchent : " + chevauche + "  (attendu : 10..30)",
                     chevauche.ToString() == "10..30");

            ScanRangeSet touche = new ScanRangeSet(new[] { new ScanRange(10, 20), new ScanRange(21, 30) });
            Verifier("plages qui se touchent : " + touche + "  (attendu : 10..30)",
                     touche.ToString() == "10..30");

            ScanRangeSet trou = new ScanRangeSet(new[] { new ScanRange(10, 20), new ScanRange(22, 30) });
            Verifier("plages séparées par une adresse libre : " + trou + "  (attendu : 10..20, 22..30)",
                     trou.ToString() == "10..20, 22..30");

            ScanRangeSet incluse = new ScanRangeSet(new[] { new ScanRange(10, 100), new ScanRange(20, 30) });
            Verifier("plage incluse dans une autre : " + incluse + "  (attendu : 10..100)",
                     incluse.ToString() == "10..100");

            ScanRangeSet quatre = new ScanRangeSet(new[]
            {
                new ScanRange(3000, 3010), new ScanRange(1000, 1010),
                new ScanRange(1005, 1020), new ScanRange(40000, 40000)
            });
            Verifier("quatre plages mélangées : " + quatre + ", " + quatre.Count
                     + " adresses  (attendu : 1000..1020, 3000..3010, 40000..40000, 33 adresses)",
                     quatre.ToString() == "1000..1020, 3000..3010, 40000..40000" && quatre.Count == 33);

            bool refuseVide = LeveArgumentException(() => new ScanRangeSet(new ScanRange[0]));
            Verifier("aucune plage : refusé = " + refuseVide + "  (attendu : True)", refuseVide);
        }

        // ------------------------------------------------------------------
        //  ScanRange (inchangé)
        // ------------------------------------------------------------------
        private static void VerifierScanRange()
        {
            Console.WriteLine("=== ScanRange ===");

            var normale = new ScanRange(10, 14);
            Verifier("10..14 contient 5 adresses", normale.Count == 5);
            Verifier("10..14 donne 10,11,12,13,14",
                     string.Join(",", normale.Addresses()) == "10,11,12,13,14");

            var inversee = new ScanRange(14, 10);
            Verifier("bornes inversées (14,10) -> Start=10 et End=14",
                     inversee.Start == 10 && inversee.End == 14);

            var unique = new ScanRange(100, 100);
            Verifier("une seule adresse (100..100) : Count = 1", unique.Count == 1);

            var fin = new ScanRange(65534, 65535);
            Verifier("fin à 65535 : la boucle s'arrête après 2 adresses",
                     fin.Addresses().Count() == 2);

            var complete = new ScanRange(0, 65535);
            Verifier("0..65535 : Count = 65536", complete.Count == 65536);
        }

        // ------------------------------------------------------------------
        //  ReadForm
        // ------------------------------------------------------------------
        private static void VerifierReadForm()
        {
            Console.WriteLine();
            Console.WriteLine("=== ReadForm ===");

            ReadForm a = new ReadForm(ModbusFunction.ReadHoldingRegisters, 2);
            ReadForm b = new ReadForm(ModbusFunction.ReadHoldingRegisters, 2);
            ReadForm c = new ReadForm(ModbusFunction.ReadHoldingRegisters, 4);

            Verifier("deux formes identiques sont égales", a.Equals(b));
            Verifier("FC03 x2 et FC03 x4 sont différentes", !a.Equals(c));
            Verifier("affichage : " + a + "  (attendu : FC03 x2)", a.ToString() == "FC03 x2");

            Dictionary<ReadForm, string> dico = new Dictionary<ReadForm, string>();
            dico[a] = "deux";
            Verifier("utilisable comme clé de dictionnaire (retrouvée avec une forme égale)",
                     dico.ContainsKey(b) && !dico.ContainsKey(c));
        }

        // ------------------------------------------------------------------
        //  La sonde, contre Mahys.FakeSlave
        // ------------------------------------------------------------------
        private static void VerifierSondeContreFauxEsclave()
        {
            Console.WriteLine();
            Console.WriteLine("=== Sonde contre Mahys.FakeSlave ===");
            Console.WriteLine("(Le faux esclave doit tourner sur son port, ici COM12.)");
            Console.WriteLine("Ports disponibles : " + string.Join(", ", SerialPort.GetPortNames()));
            Console.Write("Port COM du scanner (Entrée = COM14) : ");

            string portName = (Console.ReadLine() ?? "").Trim();
            if (portName.Length == 0)
            {
                portName = "COM14";
            }

            try
            {
                using (SerialModbusConnection connexion =
                        SerialModbusConnection.Open(portName, new DeviceInfo(), 500))
                {
                    ModbusProbe sonde = connexion.CreateProbe(1);

                    // FC03 : registres de maintien
                    VerifierOk(sonde, ModbusFunction.ReadHoldingRegisters, 100, 1000);
                    VerifierOk(sonde, ModbusFunction.ReadHoldingRegisters, 109, 1009);
                    VerifierInexistante(sonde, ModbusFunction.ReadHoldingRegisters, 110);
                    VerifierOk(sonde, ModbusFunction.ReadHoldingRegisters, 20090, 7000);
                    VerifierOk(sonde, ModbusFunction.ReadHoldingRegisters, 20100, 7010);
                    VerifierInexistante(sonde, ModbusFunction.ReadHoldingRegisters, 20101);
                    VerifierInexistante(sonde, ModbusFunction.ReadHoldingRegisters, 0);

                    // Le float 123.456 sur 2 registres (200-201), mot de poids fort d'abord
                    ProbeResult haut = sonde.Probe(ModbusFunction.ReadHoldingRegisters, 200);
                    ProbeResult bas = sonde.Probe(ModbusFunction.ReadHoldingRegisters, 201);
                    uint bits = ((uint)haut.Value << 16) | bas.Value;
                    float valeur = BitConverter.ToSingle(BitConverter.GetBytes(bits), 0);
                    Verifier("registres 200-201 forment le float " + valeur + "  (attendu : 123.456)",
                             haut.Exists && bas.Exists && Math.Abs(valeur - 123.456f) < 0.001f);

                    // FC04 : registres d'entrée
                    VerifierOk(sonde, ModbusFunction.ReadInputRegisters, 300, 500);
                    VerifierOk(sonde, ModbusFunction.ReadInputRegisters, 305, 505);
                    VerifierInexistante(sonde, ModbusFunction.ReadInputRegisters, 306);

                    // FC01 : bobines
                    VerifierOk(sonde, ModbusFunction.ReadCoils, 10, 1);
                    VerifierOk(sonde, ModbusFunction.ReadCoils, 11, 0);
                    VerifierOk(sonde, ModbusFunction.ReadCoils, 20, 1);
                    VerifierInexistante(sonde, ModbusFunction.ReadCoils, 12);

                    // FC02 : entrées discrètes
                    VerifierOk(sonde, ModbusFunction.ReadDiscreteInputs, 5, 1);
                    VerifierOk(sonde, ModbusFunction.ReadDiscreteInputs, 6, 1);
                    VerifierInexistante(sonde, ModbusFunction.ReadDiscreteInputs, 7);

                    VerifierLecturesMultiples(sonde);
                    VerifierScanner(sonde);
                    VerifierScannerFormes(sonde);
                    VerifierScannerPlusieursPlages(sonde);
                    VerifierRapport(sonde);
                    VerifierRapportFormes(sonde);
                    VerifierZonesParBlocs(sonde);
                    VerifierProfilDeScan(sonde);
                    VerifierRescan(sonde);

                    VerifierEcriture(sonde, connexion.CreateWriter(1), connexion.CreateWriter(2));

                    // Silence : on interroge l'esclave n°2, qui n'existe pas.
                    // Attendu : pas de réponse, après UN SEUL délai de 500 ms
                    // (pas de réessais, sinon ce serait bien plus long).
                    ModbusProbe mauvaisEsclave = connexion.CreateProbe(2);
                    Stopwatch chrono = Stopwatch.StartNew();
                    ProbeResult silence = mauvaisEsclave.Probe(ModbusFunction.ReadHoldingRegisters, 100);
                    chrono.Stop();

                    Verifier(silence.ToString() + "  (attendu : pas de réponse)",
                             silence.Outcome == ProbeOutcome.NoResponse);
                    Verifier("le silence a duré " + chrono.ElapsedMilliseconds
                             + " ms  (attendu : environ 500 ms, sans réessais)",
                             chrono.ElapsedMilliseconds < 1200);
                }
            }
            catch (Exception ex)
            {
                Verifier("ouverture/utilisation du port " + portName + " : " + ex.Message, false);
            }
        }

        private static void VerifierOk(ModbusProbe sonde, ModbusFunction fonction,
                                       ushort adresse, ushort attendu)
        {
            ProbeResult r = sonde.Probe(fonction, adresse);
            Verifier(r.ToString() + "  (attendu : " + attendu + ")",
                     r.Outcome == ProbeOutcome.Ok && r.Value == attendu);
        }

        private static void VerifierInexistante(ModbusProbe sonde, ModbusFunction fonction,
                                                ushort adresse)
        {
            ProbeResult r = sonde.Probe(fonction, adresse);
            Verifier(r.ToString() + "  (attendu : exception 02)",
                     r.Outcome == ProbeOutcome.IllegalAddress);
        }

        // ------------------------------------------------------------------
        //  Lecture de plusieurs points à la fois, contre Mahys.FakeSlave
        // ------------------------------------------------------------------
        private static void VerifierLecturesMultiples(ModbusProbe sonde)
        {
            Console.WriteLine();
            Console.WriteLine("=== Lectures de plusieurs points ===");

            ProbeResult trois = sonde.Probe(ModbusFunction.ReadHoldingRegisters, 100, 3);
            Verifier(trois.ToString() + "  (attendu : 1000 1001 1002)",
                     trois.Exists && trois.Count == 3
                     && string.Join(" ", trois.Values) == "1000 1001 1002");

            // 108, 109 existent mais pas 110 : l'appareil refuse toute la demande.
            ProbeResult troue = sonde.Probe(ModbusFunction.ReadHoldingRegisters, 108, 3);
            Verifier(troue.ToString() + "  (attendu : exception 02 pour tout le bloc)",
                     troue.Outcome == ProbeOutcome.IllegalAddress && troue.Count == 3);

            // Le float 123.456 lu d'un seul coup sur 2 registres.
            ProbeResult paire = sonde.Probe(ModbusFunction.ReadHoldingRegisters, 200, 2);
            float valeur = 0;
            if (paire.Exists && paire.Values.Count == 2)
            {
                uint bits = ((uint)paire.Values[0] << 16) | paire.Values[1];
                valeur = BitConverter.ToSingle(BitConverter.GetBytes(bits), 0);
            }
            Verifier("200 x2 forment le float " + valeur + "  (attendu : 123.456)",
                     paire.Exists && Math.Abs(valeur - 123.456f) < 0.001f);

            ProbeResult bobines = sonde.Probe(ModbusFunction.ReadCoils, 10, 2);
            Verifier(bobines.ToString() + "  (attendu : 1 0)",
                     bobines.Exists && string.Join(" ", bobines.Values) == "1 0");

            ProbeResult entrees = sonde.Probe(ModbusFunction.ReadInputRegisters, 304, 2);
            Verifier(entrees.ToString() + "  (attendu : 504 505)",
                     entrees.Exists && string.Join(" ", entrees.Values) == "504 505");
        }

        // ------------------------------------------------------------------
        //  Le scanner, contre Mahys.FakeSlave
        // ------------------------------------------------------------------
        private static void VerifierScanner(ModbusProbe sonde)
        {
            Console.WriteLine();
            Console.WriteLine("=== Scanner ===");

            ModbusScanner scanner = new ModbusScanner(sonde);

            // Plages dont on connaît le contenu exact (voir la carte du faux esclave).
            VerifierPlage(scanner, ModbusFunction.ReadHoldingRegisters, 20085, 20105, Suite(20090, 20100));
            VerifierPlage(scanner, ModbusFunction.ReadInputRegisters, 295, 310, Suite(300, 305));
            VerifierPlage(scanner, ModbusFunction.ReadCoils, 0, 25, "10,11,20");
            VerifierPlage(scanner, ModbusFunction.ReadDiscreteInputs, 0, 10, "5,6");

            // Scan complet 0..300 en FC03, avec suivi de la progression.
            ProgressionSynchrone progression = new ProgressionSynchrone();
            List<ProbeResult> resultats = scanner.Scan(ModbusFunction.ReadHoldingRegisters,
                                                       new ScanRange(0, 300), progression,
                                                       CancellationToken.None);

            Verifier("FC03 0..300 : " + resultats.Count + " adresses trouvées  (attendu : 12)",
                     string.Join(",", resultats.Select(r => r.Address)) == Suite(100, 109) + ",200,201");

            ScanProgress derniere = progression.Rapports.Last();
            Verifier("progression : " + progression.Rapports.Count + " annonces  (attendu : 7)",
                     progression.Rapports.Count == 7);
            Verifier("dernière annonce : " + derniere.Done + "/" + derniere.Total + ", "
                     + derniere.Found + " trouvées, " + derniere.Percent + " %  (attendu : 301/301, 12, 100 %)",
                     derniere.Done == 301 && derniere.Total == 301
                     && derniere.Found == 12 && derniere.Percent == 100);

            // Arrêt demandé en cours de route : on coupe dès que 150 adresses sont faites.
            using (CancellationTokenSource cts = new CancellationTokenSource())
            {
                ProgressionSynchrone p = new ProgressionSynchrone();
                p.SurRapport = rapport =>
                {
                    if (rapport.Done >= 150)
                    {
                        cts.Cancel();
                    }
                };

                List<ProbeResult> partiel = scanner.Scan(ModbusFunction.ReadHoldingRegisters,
                                                         new ScanRange(0, 300), p, cts.Token);

                Verifier("arrêt demandé : le scan s'est arrêté à " + p.Rapports.Last().Done
                         + "/301  (attendu : 150/301)",
                         p.Rapports.Last().Done == 150);
                Verifier("résultats partiels conservés : " + partiel.Count + " adresses  (attendu : 10, soit 100..109)",
                         string.Join(",", partiel.Select(r => r.Address)) == Suite(100, 109));
            }
        }

        // ------------------------------------------------------------------
        //  Le scanner avec une forme de lecture (plusieurs points à la fois)
        // ------------------------------------------------------------------
        private static void VerifierScannerFormes(ModbusProbe sonde)
        {
            Console.WriteLine();
            Console.WriteLine("=== Scanner : formes de lecture ===");

            ModbusScanner scanner = new ModbusScanner(sonde);
            ReadForm paires = new ReadForm(ModbusFunction.ReadHoldingRegisters, 2);

            // 100..110 en paires : les départs 100 à 108 réussissent (108 lit 108+109).
            // Le départ 109 lit 109+110 et 110 n'existe pas : refus du bloc, non gardé.
            ProgressionSynchrone suivi = new ProgressionSynchrone();
            List<ProbeResult> trouves = scanner.Scan(paires, new ScanRange(100, 110),
                                                     suivi, CancellationToken.None);

            Verifier("FC03 x2 sur 100..110 : départs trouvés " + Adresses(trouves)
                     + "  (attendu : " + Suite(100, 108) + ")",
                     trouves.All(r => r.Exists) && Adresses(trouves) == Suite(100, 108));

            Verifier("première lecture : " + (trouves.Count > 0 ? trouves[0].ToString() : "(aucune)")
                     + "  (attendu : 1000 1001)",
                     trouves.Count > 0 && string.Join(" ", trouves[0].Values) == "1000 1001");

            ScanProgress derniere = suivi.Rapports.Count > 0 ? suivi.Rapports.Last() : null;
            Verifier("progression : "
                     + (derniere == null ? "(aucune)" : derniere.Form + " " + derniere.Done + "/" + derniere.Total)
                     + "  (attendu : FC03 x2 11/11)",
                     derniere != null && derniere.Form.Equals(paires)
                     && derniere.Done == 11 && derniere.Total == 11);

            // 199..202 en paires : seul 200 réussit (200+201). Le float 123.456 revient d'un coup.
            List<ProbeResult> flottant = scanner.Scan(paires, new ScanRange(199, 202),
                                                      null, CancellationToken.None);
            Verifier("FC03 x2 sur 199..202 : départs trouvés " + Adresses(flottant) + "  (attendu : 200)",
                     Adresses(flottant) == "200");

            float valeur = 0;
            if (flottant.Count == 1 && flottant[0].Values.Count == 2)
            {
                uint bits = ((uint)flottant[0].Values[0] << 16) | flottant[0].Values[1];
                valeur = BitConverter.ToSingle(BitConverter.GetBytes(bits), 0);
            }
            Verifier("la paire en 200 forme le float " + valeur + "  (attendu : 123.456)",
                     Math.Abs(valeur - 123.456f) < 0.001f);

            // Fin de plage : le dernier départ possible pour 2 points est 65534.
            ProgressionSynchrone suiviFin = new ProgressionSynchrone();
            List<ProbeResult> fin = scanner.Scan(paires, new ScanRange(65534, 65535),
                                                 suiviFin, CancellationToken.None);
            Verifier("65534..65535 en paires : " + suiviFin.Rapports.LastOrDefault()?.Total
                     + " lecture(s), " + fin.Count + " trouvée(s)  (attendu : 1 lecture, 0 trouvée)",
                     suiviFin.Rapports.Count == 1 && suiviFin.Rapports.Last().Total == 1 && fin.Count == 0);

            // Départ au-delà du dernier possible : rien à scanner.
            ProgressionSynchrone suiviVide = new ProgressionSynchrone();
            List<ProbeResult> vide = scanner.Scan(paires, new ScanRange(65535, 65535),
                                                  suiviVide, CancellationToken.None);
            Verifier("65535..65535 en paires : " + vide.Count + " résultat(s), "
                     + suiviVide.Rapports.Count + " annonce(s)  (attendu : rien du tout)",
                     vide.Count == 0 && suiviVide.Rapports.Count == 0);
        }

        private static void VerifierScannerPlusieursPlages(ModbusProbe sonde)
        {
            Console.WriteLine();
            Console.WriteLine("=== Scanner : plusieurs plages ===");

            ModbusScanner scanner = new ModbusScanner(sonde);
            ReadForm simple = new ReadForm(ModbusFunction.ReadHoldingRegisters);
            ReadForm paires = new ReadForm(ModbusFunction.ReadHoldingRegisters, 2);

            // Deux zones éloignées : on ne trouve que ce qu'elles contiennent.
            ScanRangeSet deuxZones = new ScanRangeSet(new[] { new ScanRange(100, 105), new ScanRange(20090, 20095) });
            List<ProbeResult> deuxTrouves = scanner.Scan(simple, deuxZones, null, CancellationToken.None);
            string attenduDeuxZones = Suite(100, 105) + "," + Suite(20090, 20095);
            Verifier("FC03 sur " + deuxZones + " : " + Adresses(deuxTrouves)
                     + "  (attendu : " + attenduDeuxZones + ")",
                     deuxTrouves.All(r => r.Exists) && Adresses(deuxTrouves) == attenduDeuxZones);

            // Progression sur l'ensemble : 50 + 50 adresses, annonces à 50 puis à 100.
            ScanRangeSet cent = new ScanRangeSet(new[] { new ScanRange(100, 149), new ScanRange(20090, 20139) });
            ProgressionSynchrone suivi = new ProgressionSynchrone();
            scanner.Scan(simple, cent, suivi, CancellationToken.None);

            Verifier("progression sur " + cent + " : " + suivi.Rapports.Count + " annonces  (attendu : 2)",
                     suivi.Rapports.Count == 2);
            Verifier("première annonce : " + DecrireProgression(suivi.Rapports.FirstOrDefault())
                     + "  (attendu : 50/100, 10 trouvées, 50 %)",
                     DecrireProgression(suivi.Rapports.FirstOrDefault()) == "50/100, 10 trouvées, 50 %");
            Verifier("dernière annonce : " + DecrireProgression(suivi.Rapports.LastOrDefault())
                     + "  (attendu : 100/100, 21 trouvées, 100 %)",
                     DecrireProgression(suivi.Rapports.LastOrDefault()) == "100/100, 21 trouvées, 100 %");

            // L'écart entre deux plages n'est jamais sondé : 6 adresses au total, pas 40 003.
            ScanRangeSet ecart = new ScanRangeSet(new[] { new ScanRange(100, 102), new ScanRange(40000, 40002) });
            ProgressionSynchrone suiviEcart = new ProgressionSynchrone();
            List<ProbeResult> trouvesEcart = scanner.Scan(simple, ecart, suiviEcart, CancellationToken.None);

            Verifier("FC03 sur " + ecart + " : " + Adresses(trouvesEcart) + "  (attendu : 100,101,102)",
                     Adresses(trouvesEcart) == "100,101,102");
            Verifier("écart non sondé : " + DecrireProgression(suiviEcart.Rapports.LastOrDefault())
                     + "  (attendu : 6/6, 3 trouvées, 100 %)",
                     DecrireProgression(suiviEcart.Rapports.LastOrDefault()) == "6/6, 3 trouvées, 100 %");

            // Paires sur deux zones : 108 (108+109) et 400 (400+401) réussissent.
            ScanRangeSet zonesPaires = new ScanRangeSet(new[] { new ScanRange(108, 109), new ScanRange(400, 401) });
            ProgressionSynchrone suiviPaires = new ProgressionSynchrone();
            List<ProbeResult> trouvesPaires = scanner.Scan(paires, zonesPaires, suiviPaires, CancellationToken.None);

            Verifier("FC03 x2 sur " + zonesPaires + " : départs trouvés " + Adresses(trouvesPaires)
                     + "  (attendu : 108,400)",
                     Adresses(trouvesPaires) == "108,400");
            Verifier("progression en paires : " + DecrireProgression(suiviPaires.Rapports.LastOrDefault())
                     + "  (attendu : 4/4, 2 trouvées, 100 %)",
                     DecrireProgression(suiviPaires.Rapports.LastOrDefault()) == "4/4, 2 trouvées, 100 %");

            // Fin de l'espace d'adresses : en paires, le départ 65535 n'existe pas.
            ScanRangeSet finEspace = new ScanRangeSet(new[] { new ScanRange(100, 101), new ScanRange(65534, 65535) });
            ProgressionSynchrone suiviFin = new ProgressionSynchrone();
            List<ProbeResult> trouvesFin = scanner.Scan(paires, finEspace, suiviFin, CancellationToken.None);

            Verifier("FC03 x2 sur " + finEspace + " : départs trouvés " + Adresses(trouvesFin)
                     + "  (attendu : 100,101)",
                     Adresses(trouvesFin) == "100,101");
            Verifier("fin d'espace : " + DecrireProgression(suiviFin.Rapports.LastOrDefault())
                     + "  (attendu : 3/3, 2 trouvées, 100 %)",
                     DecrireProgression(suiviFin.Rapports.LastOrDefault()) == "3/3, 2 trouvées, 100 %");

            // Arrêt demandé à la fin de la première plage : tout s'arrête, rien n'est perdu.
            using (CancellationTokenSource cts = new CancellationTokenSource())
            {
                ProgressionSynchrone suiviArret = new ProgressionSynchrone();
                suiviArret.SurRapport = annonce =>
                {
                    if (annonce.Done >= 50)
                    {
                        cts.Cancel();
                    }
                };

                List<ProbeResult> partiel = scanner.Scan(simple, cent, suiviArret, cts.Token);

                Verifier("arrêt demandé : " + DecrireProgression(suiviArret.Rapports.LastOrDefault())
                         + "  (attendu : 50/100, 10 trouvées, 50 %)",
                         DecrireProgression(suiviArret.Rapports.LastOrDefault()) == "50/100, 10 trouvées, 50 %");
                Verifier("résultats partiels : " + Adresses(partiel) + "  (attendu : " + Suite(100, 109) + ")",
                         Adresses(partiel) == Suite(100, 109));
            }

            // Un rapport à deux formes sur deux zones.
            ScanRangeSet deuxBlocs = new ScanRangeSet(new[] { new ScanRange(100, 109), new ScanRange(20090, 20100) });
            ScanReport rapport = scanner.ScanForms(new[] { simple, paires }, deuxBlocs,
                                                   null, CancellationToken.None);

            Verifier("formes du rapport : " + string.Join(",", rapport.Forms) + "  (attendu : FC03 x1,FC03 x2)",
                     string.Join(",", rapport.Forms) == "FC03 x1,FC03 x2");
            Verifier("FC03 x1 : " + rapport.GetFound(simple).Count + " lecture(s) réussie(s)  (attendu : 21)",
                     rapport.GetFound(simple).Count == 21);
            Verifier("FC03 x2 : " + rapport.GetFound(paires).Count + " lecture(s) réussie(s)  (attendu : 19)",
                     rapport.GetFound(paires).Count == 19);
            Verifier("total trouvé : " + rapport.TotalFound + "  (attendu : 40)",
                     rapport.TotalFound == 40);

            // Un ensemble d'une seule plage donne le même résultat qu'une plage.
            List<ProbeResult> viaEnsemble = scanner.Scan(new ReadForm(ModbusFunction.ReadCoils),
                                                         new ScanRangeSet(new[] { new ScanRange(0, 25) }),
                                                         null, CancellationToken.None);
            Verifier("FC01 sur 0..25 via un ensemble : " + Adresses(viaEnsemble) + "  (attendu : 10,11,20)",
                     Adresses(viaEnsemble) == "10,11,20");
        }

        private static string DecrireProgression(ScanProgress p)
        {
            if (p == null)
            {
                return "(aucune annonce)";
            }

            return p.Done + "/" + p.Total + ", " + p.Found + " trouvées, " + p.Percent + " %";
        }

        // ------------------------------------------------------------------
        //  Le rapport (plusieurs fonctions), contre Mahys.FakeSlave
        // ------------------------------------------------------------------
        private static void VerifierRapport(ModbusProbe sonde)
        {
            Console.WriteLine();
            Console.WriteLine("=== Rapport (4 fonctions, plage 0..310) ===");

            ModbusScanner scanner = new ModbusScanner(sonde);

            ModbusFunction[] fonctions =
            {
                ModbusFunction.ReadCoils,
                ModbusFunction.ReadDiscreteInputs,
                ModbusFunction.ReadHoldingRegisters,
                ModbusFunction.ReadInputRegisters
            };

            ScanReport rapport = scanner.ScanFunctions(fonctions, new ScanRange(0, 310),
                                                       null, CancellationToken.None);

            string scannees = NomsDesFonctions(rapport);
            Verifier("fonctions scannées : " + scannees + "  (attendu : FC01,FC02,FC03,FC04)",
                     scannees == "FC01,FC02,FC03,FC04");

            VerifierFonctionDuRapport(rapport, ModbusFunction.ReadCoils, "10,11,20");
            VerifierFonctionDuRapport(rapport, ModbusFunction.ReadDiscreteInputs, "5,6");
            VerifierFonctionDuRapport(rapport, ModbusFunction.ReadHoldingRegisters,
                                      Suite(100, 109) + ",200,201");
            VerifierFonctionDuRapport(rapport, ModbusFunction.ReadInputRegisters, Suite(300, 305));

            Verifier("total trouvé : " + rapport.TotalFound + "  (attendu : 23)",
                     rapport.TotalFound == 23);

            //bool aucuneAnomalie = fonctions.All(f => rapport.GetAnomalies(f).Count == 0);
            //Verifier("aucune anomalie dans le rapport  (attendu : aucune)", aucuneAnomalie);
            List<ProbeResult> anomalies = fonctions.SelectMany(f => rapport.GetAnomalies(f)).ToList();
            string detailAnomalies = string.Join(" ; ", anomalies.Select(a =>
                "FC0" + (int)a.Function + " @" + a.Address + " " + a.Outcome));
            Verifier("aucune anomalie dans le rapport : " + (anomalies.Count == 0 ? "aucune" : detailAnomalies)
                     + "  (attendu : aucune)", anomalies.Count == 0);

            // Arrêt demandé pendant la 2e fonction (FC02), dès que 100 adresses sont faites.
            using (CancellationTokenSource cts = new CancellationTokenSource())
            {
                ProgressionSynchrone suivi = new ProgressionSynchrone();
                suivi.SurRapport = annonce =>
                {
                    if (annonce.Function == ModbusFunction.ReadDiscreteInputs && annonce.Done >= 100)
                    {
                        cts.Cancel();
                    }
                };

                ScanReport partiel = scanner.ScanFunctions(fonctions, new ScanRange(0, 310),
                                                           suivi, cts.Token);

                string noms = NomsDesFonctions(partiel);
                Verifier("arrêt pendant FC02 : fonctions dans le rapport : " + noms + "  (attendu : FC01,FC02)",
                         noms == "FC01,FC02");
                Verifier("FC01 est complète : " + Adresses(partiel.GetFound(ModbusFunction.ReadCoils))
                         + "  (attendu : 10,11,20)",
                         Adresses(partiel.GetFound(ModbusFunction.ReadCoils)) == "10,11,20");
                Verifier("FC02 partielle conservée : " + Adresses(partiel.GetFound(ModbusFunction.ReadDiscreteInputs))
                         + "  (attendu : 5,6)",
                         Adresses(partiel.GetFound(ModbusFunction.ReadDiscreteInputs)) == "5,6");
            }
        }

        // ------------------------------------------------------------------
        //  Le rapport rangé par forme de lecture
        // ------------------------------------------------------------------
        private static void VerifierRapportFormes(ModbusProbe sonde)
        {
            Console.WriteLine();
            Console.WriteLine("=== Rapport par forme de lecture (FC03 x1 et FC03 x2, plage 100..110) ===");

            ModbusScanner scanner = new ModbusScanner(sonde);
            ReadForm seul = new ReadForm(ModbusFunction.ReadHoldingRegisters, 1);
            ReadForm paires = new ReadForm(ModbusFunction.ReadHoldingRegisters, 2);

            ScanReport rapport = scanner.ScanForms(new[] { paires, seul },
                                                   new ScanRange(100, 110),
                                                   null, CancellationToken.None);

            string formes = string.Join(",", rapport.Forms.Select(f => f.ToString()));
            Verifier("formes du rapport : " + formes + "  (attendu : FC03 x1,FC03 x2, triées)",
                     formes == "FC03 x1,FC03 x2");

            int nbSeul = rapport.GetFound(seul).Count;
            Verifier("FC03 x1 : " + nbSeul + " lecture(s) réussie(s)  (attendu : 10, soit 100..109)",
                     nbSeul == 10);

            int nbPaires = rapport.GetFound(paires).Count;
            Verifier("FC03 x2 : " + nbPaires + " lecture(s) réussie(s)  (attendu : 9, soit 100..108)",
                     nbPaires == 9);

            Verifier("total trouvé : " + rapport.TotalFound + "  (attendu : 19)",
                     rapport.TotalFound == 19);

            //string fonctions = NomsDesFonctions(rapport.Functions);
            string fonctions = NomsDesFonctions(rapport);
            Verifier("fonctions du rapport : " + fonctions + "  (attendu : FC03, une seule fois)",
                     fonctions == "FC03");
        }

        // ------------------------------------------------------------------
        //  Les zones lisibles d'un bloc seulement
        // ------------------------------------------------------------------
        private static void VerifierZonesParBlocs(ModbusProbe sonde)
        {
            Console.WriteLine();
            Console.WriteLine("=== Zones lisibles d'un bloc seulement (FC03 400-401 et 500-503) ===");

            ModbusScanner scanner = new ModbusScanner(sonde);
            ReadForm seul = new ReadForm(ModbusFunction.ReadHoldingRegisters, 1);
            ReadForm paires = new ReadForm(ModbusFunction.ReadHoldingRegisters, 2);
            ReadForm quadruples = new ReadForm(ModbusFunction.ReadHoldingRegisters, 4);

            ProbeResult r = sonde.Probe(ModbusFunction.ReadHoldingRegisters, 400, 1);
            Verifier("FC03 @400 seul : " + r + "  (attendu : refusé, exception 02)",
                     r.Outcome == ProbeOutcome.IllegalAddress);

            r = sonde.Probe(ModbusFunction.ReadHoldingRegisters, 401, 1);
            Verifier("FC03 @401 seul : " + r + "  (attendu : refusé, exception 02)",
                     r.Outcome == ProbeOutcome.IllegalAddress);

            r = sonde.Probe(ModbusFunction.ReadHoldingRegisters, 400, 2);
            Verifier("FC03 @400 x2 : " + r + "  (attendu : 4000 4001)",
                     r.Exists && string.Join(" ", r.Values) == "4000 4001");

            r = sonde.Probe(ModbusFunction.ReadHoldingRegisters, 500, 2);
            Verifier("FC03 @500 x2 : " + r + "  (attendu : refusé, il faut 4 registres)",
                     r.Outcome == ProbeOutcome.IllegalAddress);

            r = sonde.Probe(ModbusFunction.ReadHoldingRegisters, 500, 4);
            Verifier("FC03 @500 x4 : " + r + "  (attendu : 5000 5001 5002 5003)",
                     r.Exists && string.Join(" ", r.Values) == "5000 5001 5002 5003");

            List<ProbeResult> parUn = scanner.Scan(seul, new ScanRange(395, 505), null, CancellationToken.None);
            Verifier("scan x1 sur 395..505 : " + parUn.Count + " trouvée(s)  (attendu : 0)",
                     parUn.Count == 0);

            List<ProbeResult> parDeux = scanner.Scan(paires, new ScanRange(395, 505), null, CancellationToken.None);
            Verifier("scan x2 sur 395..505 : départs trouvés " + Adresses(parDeux) + "  (attendu : 400)",
                     Adresses(parDeux) == "400");

            List<ProbeResult> parQuatre = scanner.Scan(quadruples, new ScanRange(395, 505), null, CancellationToken.None);
            Verifier("scan x4 sur 395..505 : départs trouvés " + Adresses(parQuatre) + "  (attendu : 500)",
                     Adresses(parQuatre) == "500");

            ScanReport rapport = scanner.ScanForms(new[] { seul, paires, quadruples },
                                                   new ScanRange(395, 505),
                                                   null, CancellationToken.None);
            string formes = string.Join(",", rapport.Forms.Select(f => f.ToString()));
            Verifier("formes du rapport : " + formes + "  (attendu : FC03 x1,FC03 x2,FC03 x4)",
                     formes == "FC03 x1,FC03 x2,FC03 x4");

            Verifier("total trouvé : " + rapport.TotalFound + "  (attendu : 2)",
                     rapport.TotalFound == 2);
        }

        // ------------------------------------------------------------------
        //  Le circuit complet : scan réel -> fichier XML -> relecture
        // ------------------------------------------------------------------
        private static void VerifierProfilDeScan(ModbusProbe sonde)
        {
            Console.WriteLine();
            Console.WriteLine("=== Profil d'un vrai scan (FC03 x1, x2, x4 sur 90..520) ===");
            Console.WriteLine("(Une bonne minute possible : environ 1300 lectures.)");

            ModbusFunction fc03 = ModbusFunction.ReadHoldingRegisters;
            ScanRange plage = new ScanRange(90, 520);

            ModbusScanner scanner = new ModbusScanner(sonde);
            ScanReport rapport = scanner.ScanForms(
                new[] { new ReadForm(fc03, 1), new ReadForm(fc03, 2), new ReadForm(fc03, 4) },
                plage, null, CancellationToken.None);

            DeviceInfo appareil = new DeviceInfo();
            appareil.Brand = "Mahys";
            appareil.Model = "FakeSlave";

            string chemin = Path.Combine(Path.GetTempPath(), "mahys_test_scan.xml");
            ProfileXmlWriter.Save(chemin, appareil, plage, rapport, DateTime.Now);
            ScanProfile profil = ProfileXmlReader.Load(chemin);
            File.Delete(chemin);

            string formes = string.Join(",", profil.Reads.Select(l => l.Form.ToString()));
            Verifier("formes du profil : " + formes + "  (attendu : FC03 x1,FC03 x2,FC03 x4)",
                     formes == "FC03 x1,FC03 x2,FC03 x4");

            // x1 : 100..109 et 200,201 = 12. x2 : départs 100..108, 200 et 400 = 11.
            // x4 : départs 100..106 et 500 = 8 (le float 200-201 n'a que 2 registres).
            string nombres = string.Join(",", profil.Reads.Select(l => l.Points.Count));
            Verifier("nombre de points par forme : " + nombres + "  (attendu : 12,11,8)",
                     nombres == "12,11,8");

            ProfilePoint bloc4 = profil.Reads.First(l => l.Form.Count == 4).Points.Last();
            string texteBloc4 = bloc4.Address + " = " + string.Join(" ", bloc4.Values);
            Verifier("dernier point x4 : " + texteBloc4 + "  (attendu : 500 = 5000 5001 5002 5003)",
                     texteBloc4 == "500 = 5000 5001 5002 5003");

            ProfilePoint paire = profil.Reads.First(l => l.Form.Count == 2).Points.First(p => p.Address == 200);
            uint bits = ((uint)paire.Values[0] << 16) | paire.Values[1];
            float valeur = BitConverter.ToSingle(BitConverter.GetBytes(bits), 0);
            Verifier("point x2 en 200 : float " + valeur + "  (attendu : 123.456)",
                     Math.Abs(valeur - 123.456f) < 0.001f);

            Verifier("anomalies dans le profil : " + profil.Anomalies.Count + "  (attendu : 0)",
                     profil.Anomalies.Count == 0);

            string texteProfil = profil.Device.Brand + "/" + profil.Device.Model + ", plage "
                                 + profil.Ranges;
            Verifier("en-tête : " + texteProfil + "  (attendu : Mahys/FakeSlave, plage 90..520)",
                     texteProfil == "Mahys/FakeSlave, plage 90..520");
        }

        // ------------------------------------------------------------------
        //  Re-scan à partir d'un profil
        // ------------------------------------------------------------------
        private static void VerifierRescan(ModbusProbe sonde)
        {
            Console.WriteLine();
            Console.WriteLine("=== Re-scan à partir d'un profil ===");

            // Un profil fait à la main : 7 points, dont 2 qui n'existent pas sur le faux appareil
            // (FC03 @110, et FC03 @401 lu en paire : 401 + 402, refusé).
            ScanProfile profil = new ScanProfile();

            ProfileRead lecture01 = new ProfileRead(new ReadForm(ModbusFunction.ReadCoils));
            lecture01.Points.Add(new ProfilePoint { Address = 10 });
            profil.Reads.Add(lecture01);

            ProfileRead lecture03 = new ProfileRead(new ReadForm(ModbusFunction.ReadHoldingRegisters));
            lecture03.Points.Add(new ProfilePoint { Address = 100 });
            lecture03.Points.Add(new ProfilePoint { Address = 109 });
            lecture03.Points.Add(new ProfilePoint { Address = 110 });
            profil.Reads.Add(lecture03);

            ProfileRead lecturePaires = new ProfileRead(new ReadForm(ModbusFunction.ReadHoldingRegisters, 2));
            lecturePaires.Points.Add(new ProfilePoint { Address = 400 });
            lecturePaires.Points.Add(new ProfilePoint { Address = 401 });
            profil.Reads.Add(lecturePaires);

            ProfileRead lectureQuadruples = new ProfileRead(new ReadForm(ModbusFunction.ReadHoldingRegisters, 4));
            lectureQuadruples.Points.Add(new ProfilePoint { Address = 500 });
            profil.Reads.Add(lectureQuadruples);

            ProfileRescanner rescanner = new ProfileRescanner(sonde);
            ProgressionSynchrone suivi = new ProgressionSynchrone();
            List<PointCheck> controles = rescanner.Rescan(profil, suivi, CancellationToken.None);

            string statuts = string.Join(",", controles.Select(c => c.Status.ToString()));
            Verifier("statuts : " + statuts
                     + "  (attendu : Responds,Responds,Responds,Missing,Responds,Missing,Responds)",
                     statuts == "Responds,Responds,Responds,Missing,Responds,Missing,Responds");

            int repondent = controles.Count(c => c.Status == PointStatus.Responds);
            int manquants = controles.Count(c => c.Status == PointStatus.Missing);
            Verifier("bilan : " + repondent + " répondent, " + manquants + " manquent  (attendu : 5 et 2)",
                     repondent == 5 && manquants == 2);

            PointCheck dernier = controles.Last();
            string texteDernier = dernier.Form + " @" + dernier.Expected.Address + " = "
                                  + string.Join(" ", dernier.Result.Values);
            Verifier("dernier contrôle : " + texteDernier + "  (attendu : FC03 x4 @500 = 5000 5001 5002 5003)",
                     texteDernier == "FC03 x4 @500 = 5000 5001 5002 5003");

            ScanProgress derniere = suivi.Rapports.Count > 0 ? suivi.Rapports.Last() : null;
            Verifier("progression : "
                     + (derniere == null ? "(aucune)" : derniere.Done + "/" + derniere.Total + ", " + derniere.Found + " trouvés")
                     + "  (attendu : 7/7, 5 trouvés)",
                     derniere != null && derniere.Done == 7 && derniere.Total == 7 && derniere.Found == 5);

            // Arrêt déjà demandé : rien n'est sondé.
            CancellationTokenSource arret = new CancellationTokenSource();
            arret.Cancel();
            List<PointCheck> arrete = rescanner.Rescan(profil, null, arret.Token);
            Verifier("arrêt demandé d'avance : " + arrete.Count + " contrôle(s)  (attendu : 0)",
                     arrete.Count == 0);

            // Profil sans aucun point : rien à faire, rien à annoncer.
            ProgressionSynchrone suiviVide = new ProgressionSynchrone();
            List<PointCheck> vide = rescanner.Rescan(new ScanProfile(), suiviVide, CancellationToken.None);
            Verifier("profil vide : " + vide.Count + " contrôle(s), " + suiviVide.Rapports.Count
                     + " annonce(s)  (attendu : rien du tout)",
                     vide.Count == 0 && suiviVide.Rapports.Count == 0);
        }

        // ------------------------------------------------------------------
        //  Écriture contre Mahys.FakeSlave (chaque valeur modifiée est remise à l'origine)
        // ------------------------------------------------------------------
        private static void VerifierEcriture(ModbusProbe sonde, ModbusWriter ecrivain, ModbusWriter mauvaisEsclave)
        {
            Console.WriteLine();
            Console.WriteLine("=== Écriture contre Mahys.FakeSlave ===");

            // FC05 : un coil
            WriteResult r = ecrivain.WriteCoil(11, true);
            Verifier(r.ToString() + "  (attendu : acceptée)", r.Succeeded);
            ProbeResult relu = sonde.Probe(ModbusFunction.ReadCoils, 11);
            Verifier("relecture du coil 11 : " + relu.Value + "  (attendu : 1)", relu.Exists && relu.Value == 1);
            ecrivain.WriteCoil(11, false);

            // FC06 : un registre
            r = ecrivain.WriteRegisters(100, new ushort[] { 4242 });
            Verifier(r.ToString() + "  (attendu : FC06 acceptée)", r.Succeeded && r.FunctionCode == 6);
            relu = sonde.Probe(ModbusFunction.ReadHoldingRegisters, 100);
            Verifier("relecture du registre 100 : " + relu.Value + "  (attendu : 4242)", relu.Exists && relu.Value == 4242);
            ecrivain.WriteRegisters(100, new ushort[] { 1000 });

            // FC16 : deux registres d'un coup (un float 1.5 : 0x3FC0 0x0000, poids fort d'abord)
            r = ecrivain.WriteRegisters(200, new ushort[] { 0x3FC0, 0x0000 });
            Verifier(r.ToString() + "  (attendu : FC16 acceptée)", r.Succeeded && r.FunctionCode == 16);
            relu = sonde.Probe(ModbusFunction.ReadHoldingRegisters, 200, 2);
            float lu = relu.Exists ? ValueInterpreter.ToFloat(relu.Values.ToArray(), WordOrder.HighWordFirst) : float.NaN;
            Verifier("relecture du float en 200 : " + lu + "  (attendu : 1,5)", lu == 1.5f);
            ecrivain.WriteRegisters(200, new ushort[] { 17142, 59769 });   // 123.456 d'origine

            // Une adresse inexistante : refusée, et elle n'a pas été créée par l'écriture
            r = ecrivain.WriteRegisters(110, new ushort[] { 7 });
            Verifier(r.ToString() + "  (attendu : exception 02)", r.Outcome == ProbeOutcome.IllegalAddress);
            relu = sonde.Probe(ModbusFunction.ReadHoldingRegisters, 110);
            Verifier("registre 110 après l'écriture refusée : " + relu.Outcome + "  (attendu : toujours inexistant)",
                     relu.Outcome == ProbeOutcome.IllegalAddress);

            // Un groupe lisible d'un bloc (400-401) ne s'écrit que d'un bloc
            r = ecrivain.WriteRegisters(400, new ushort[] { 1 });
            Verifier(r.ToString() + "  (attendu : exception 02, il faut écrire les 2 registres)",
                     r.Outcome == ProbeOutcome.IllegalAddress);
            r = ecrivain.WriteRegisters(400, new ushort[] { 11, 12 });
            Verifier(r.ToString() + "  (attendu : acceptée)", r.Succeeded);
            relu = sonde.Probe(ModbusFunction.ReadHoldingRegisters, 400, 2);
            Verifier("relecture du bloc 400 x2 : " + string.Join(" ", relu.Values) + "  (attendu : 11 12)",
                     relu.Exists && relu.Values.SequenceEqual(new ushort[] { 11, 12 }));
            ecrivain.WriteRegisters(400, new ushort[] { 4000, 4001 });

            // Quatre registres d'un coup
            r = ecrivain.WriteRegisters(500, new ushort[] { 1, 2, 3, 4 });
            Verifier(r.ToString() + "  (attendu : acceptée)", r.Succeeded);
            relu = sonde.Probe(ModbusFunction.ReadHoldingRegisters, 500, 4);
            Verifier("relecture du bloc 500 x4 : " + string.Join(" ", relu.Values) + "  (attendu : 1 2 3 4)",
                     relu.Exists && relu.Values.SequenceEqual(new ushort[] { 1, 2, 3, 4 }));
            ecrivain.WriteRegisters(500, new ushort[] { 5000, 5001, 5002, 5003 });

            // FC15 : plusieurs coils d'un coup (10 et 11 existent tous les deux)
            r = ecrivain.WriteCoils(10, new bool[] { false, true });
            Verifier(r.ToString() + "  (attendu : FC15 acceptée)", r.Succeeded && r.FunctionCode == 15);
            ProbeResult coil10 = sonde.Probe(ModbusFunction.ReadCoils, 10);
            ProbeResult coil11 = sonde.Probe(ModbusFunction.ReadCoils, 11);
            Verifier("relecture des coils 10 et 11 : " + coil10.Value + " " + coil11.Value + "  (attendu : 0 1)",
                     coil10.Exists && coil11.Exists && coil10.Value == 0 && coil11.Value == 1);
            ecrivain.WriteCoils(10, new bool[] { true, false });   // valeurs d'origine

            // FC15 sur plusieurs coils dont un n'existe pas (12) : tout est refusé, rien ne change
            r = ecrivain.WriteCoils(11, new bool[] { true, true });
            Verifier(r.ToString() + "  (attendu : exception 02)", r.Outcome == ProbeOutcome.IllegalAddress);
            coil11 = sonde.Probe(ModbusFunction.ReadCoils, 11);
            Verifier("coil 11 après l'écriture refusée : " + coil11.Value + "  (attendu : 0, inchangé)",
                     coil11.Exists && coil11.Value == 0);

            // Un seul point avec les fonctions « multiples » (appareils qui refusent FC05 et FC06)
            r = ecrivain.WriteCoil(11, true, true);
            Verifier(r.ToString() + "  (attendu : FC15 acceptée)", r.Succeeded && r.FunctionCode == 15);
            ecrivain.WriteCoil(11, false);

            r = ecrivain.WriteRegisters(100, new ushort[] { 4243 }, true);
            Verifier(r.ToString() + "  (attendu : FC16 acceptée)", r.Succeeded && r.FunctionCode == 16);
            ecrivain.WriteRegisters(100, new ushort[] { 1000 });

            Verifier("0 coil refusé", LeveArgumentException(() => ecrivain.WriteCoils(10, new bool[0])));
            Verifier("1969 coils refusés", LeveArgumentException(() => ecrivain.WriteCoils(10, new bool[1969])));

            // Le Core refuse une écriture absurde avant même d'envoyer quoi que ce soit
            Verifier("0 registre refusé", LeveArgumentException(() => ecrivain.WriteRegisters(100, new ushort[0])));
            Verifier("124 registres refusés", LeveArgumentException(() => ecrivain.WriteRegisters(100, new ushort[124])));
            Verifier("dépassement de l'adresse 65535 refusé",
                     LeveArgumentException(() => ecrivain.WriteRegisters(65535, new ushort[2])));

            // Silence : l'esclave n°2 n'existe pas
            r = mauvaisEsclave.WriteRegisters(100, new ushort[] { 1 });
            Verifier(r.ToString() + "  (attendu : pas de réponse)", r.Outcome == ProbeOutcome.NoResponse);
        }

        private static void VerifierFonctionDuRapport(ScanReport rapport, ModbusFunction fonction,
                                                      string attendu)
        {
            IReadOnlyList<ProbeResult> trouvees = rapport.GetFound(fonction);
            string adresses = Adresses(trouvees);
            Verifier("FC" + ((int)fonction).ToString("D2") + " : " + trouvees.Count
                     + " adresse(s) trouvée(s)", adresses == attendu);

            if (adresses != attendu)
            {
                Console.WriteLine("     trouvé  : " + adresses);
                Console.WriteLine("     attendu : " + attendu);
            }
        }

        private static string NomsDesFonctions(ScanReport rapport)
        {
            return string.Join(",", rapport.Functions.Select(f => "FC" + ((int)f).ToString("D2")));
        }

        private static string Adresses(IEnumerable<ProbeResult> resultats)
        {
            return string.Join(",", resultats.Select(r => r.Address));
        }

        private static void VerifierPlage(ModbusScanner scanner, ModbusFunction fonction,
                                          ushort de, ushort a, string attendu)
        {
            List<ProbeResult> resultats = scanner.Scan(fonction, new ScanRange(de, a),
                                                       null, CancellationToken.None);
            string trouve = string.Join(",", resultats.Select(r => r.Address));
            bool juste = resultats.All(r => r.Exists) && trouve == attendu;

            Verifier("FC" + ((int)fonction).ToString("D2") + " plage " + de + ".." + a
                     + " : " + resultats.Count + " adresse(s) trouvée(s)", juste);

            if (!juste)
            {
                Console.WriteLine("     trouvé  : " + trouve);
                Console.WriteLine("     attendu : " + attendu);
            }
        }

        private static string Suite(int de, int a)
        {
            return string.Join(",", Enumerable.Range(de, a - de + 1));
        }

        // Console : on veut recevoir les annonces TOUT DE SUITE et dans l'ordre.
        // (La classe Progress<T> de .NET les posterait sur un autre thread,
        //  ce qui rendrait la vérification incertaine.)
        private sealed class ProgressionSynchrone : IProgress<ScanProgress>
        {
            public readonly List<ScanProgress> Rapports = new List<ScanProgress>();
            public Action<ScanProgress> SurRapport;

            public void Report(ScanProgress value)
            {
                Rapports.Add(value);
                if (SurRapport != null)
                {
                    SurRapport(value);
                }
            }
        }
    }
}
