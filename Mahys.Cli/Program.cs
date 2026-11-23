using System;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using Mahys.Core;

namespace Mahys.Cli
{
    internal static class Program
    {
        private static int _ko = 0;

        private static void Main()
        {
            VerifierScanRange();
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
                       new SerialModbusConnection(portName, 38400, Parity.None, 8, StopBits.One, 500))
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
    }
}
