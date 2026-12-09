using System;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;
using NModbus;
using NModbus.Serial;
using System.Collections.Generic;

namespace Mahys.FakeSlave
{
    internal static class Program
    {
        private static void Main()
        {
            Console.WriteLine("=== Mahys.FakeSlave : faux esclave Modbus RTU ===");
            Console.WriteLine("Ports disponibles : " + string.Join(", ", SerialPort.GetPortNames()));

            Console.Write("Port COM de l'esclave (ex. COM11) : ");
            string portName = (Console.ReadLine() ?? "").Trim();

            Console.Write("Vitesse en bauds (Entrée = 38400) : ");
            int baud = LireEntier(Console.ReadLine(), 38400);

            Console.Write("Mode (Entrée = esclave, 2 = espion qui affiche les octets reçus) : ");
            if ((Console.ReadLine() ?? "").Trim() == "2")
            {
                Espionner(portName, baud);
                return;
            }

            Console.Write("Numéro d'esclave (Entrée = 1) : ");
            byte slaveId = (byte)LireEntier(Console.ReadLine(), 1);

            SparseSlaveDataStore store = new SparseSlaveDataStore();
            RemplirLaCarte(store);

            try
            {
                using (SerialPort port = new SerialPort(portName, baud, Parity.None, 8, StopBits.One))
                {
                    port.Open();
                    Console.WriteLine("Port " + portName + " ouvert.");

                    //ModbusFactory factory = new ModbusFactory();
                    ModbusFactory factory = new ModbusFactory(logger: new ConsoleModbusLogger());

                    //IModbusSlaveNetwork network = factory.CreateRtuSlaveNetwork(new SerialPortAdapter(port));
                    SerialPortAdapter adapter = new SerialPortAdapter(port);
                    adapter.ReadTimeout = 1000;   // test : lecture limitée à 1 seconde (au lieu d'infinie)
                    IModbusSlaveNetwork network = factory.CreateRtuSlaveNetwork(adapter);

                    network.AddSlave(factory.CreateSlave(slaveId, store));

                    // L'écoute bloque son thread : on la lance sur un thread à part,
                    // sinon le programme principal n'avance plus.
                    CancellationTokenSource cts = new CancellationTokenSource();
                    Task ecoute = Task.Run(() => network.ListenAsync(cts.Token));

                    Console.WriteLine();
                    Console.WriteLine("Esclave " + slaveId + " à l'écoute sur " + portName
                                      + " (" + baud + " bauds, 8N1).");
                    AfficherLaCarte();
                    Console.WriteLine("Appuie sur Entrée pour arrêter.");
                    Console.ReadLine();

                    cts.Cancel();

                    // Une lecture série en cours ne s'interrompt pas proprement :
                    // on quitte directement le processus (Windows libère le port).
                    Environment.Exit(0);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
                Console.WriteLine("Appuie sur Entrée pour quitter.");
                Console.ReadLine();
            }
        }

        /// <summary>
        /// Mode espion : n'répond à rien, affiche les octets bruts reçus
        /// (une ligne par trame, séparées par un silence de 50 ms).
        /// </summary>
        private static void Espionner(string portName, int baud)
        {
            try
            {
                using (SerialPort port = new SerialPort(portName, baud, Parity.None, 8, StopBits.One))
                {
                    port.Open();

                    Console.WriteLine();
                    Console.WriteLine("Mode espion sur " + portName + " : une ligne par trame reçue.");
                    Console.WriteLine("Lance maintenant le test dans l'autre console.");
                    Console.WriteLine("Appuie sur une touche ici pour arrêter.");
                    Console.WriteLine();

                    List<byte> trame = new List<byte>();
                    byte[] tampon = new byte[256];
                    DateTime dernierOctet = DateTime.Now;

                    while (!Console.KeyAvailable)
                    {
                        int disponibles = port.BytesToRead;

                        if (disponibles > 0)
                        {
                            int lus = port.Read(tampon, 0, Math.Min(disponibles, tampon.Length));
                            for (int i = 0; i < lus; i++)
                            {
                                trame.Add(tampon[i]);
                            }
                            dernierOctet = DateTime.Now;
                        }
                        else
                        {
                            if (trame.Count > 0 && (DateTime.Now - dernierOctet).TotalMilliseconds > 50)
                            {
                                AfficherTrame(trame);
                                trame.Clear();
                            }
                            Thread.Sleep(1);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
                Console.WriteLine("Appuie sur Entrée pour quitter.");
                Console.ReadLine();
            }
        }

        private static void AfficherTrame(List<byte> trame)
        {
            Console.WriteLine(DateTime.Now.ToString("HH:mm:ss.fff") + "  " + trame.Count
                              + " octets : " + BitConverter.ToString(trame.ToArray()));
        }

        private static int LireEntier(string texte, int valeurParDefaut)
        {
            int valeur;
            if (int.TryParse(texte, out valeur))
            {
                return valeur;
            }
            return valeurParDefaut;
        }

        /// <summary>
        /// Définit les seules adresses qui existent dans notre appareil factice.
        /// Toute autre adresse répondra par l'exception Modbus 02.
        /// </summary>
        private static void RemplirLaCarte(SparseSlaveDataStore store)
        {
            // FC01 : bobines (coils), 3 adresses isolées
            store.Coils.Set(10, true);
            store.Coils.Set(11, false);
            store.Coils.Set(20, true);

            // FC02 : entrées discrètes
            store.DiscreteInputs.Set(5, true);
            store.DiscreteInputs.Set(6, true);

            // FC03 : registres de maintien 100 à 109 (valeurs 1000 à 1009)
            for (int i = 0; i < 10; i++)
            {
                store.HoldingRegisters.Set((ushort)(100 + i), (ushort)(1000 + i));
            }

            // Deux registres « capricieux » pour tester la relecture après écriture :
            //   108 : l'appareil plafonne à 1500
            //   109 : l'appareil accepte l'écriture mais l'ignore
            store.HoldingRegisters.SetCeiling(108, 1500);
            store.HoldingRegisters.SetWriteIgnored(109);

            // FC03 : un float 123.456 sur 2 registres (200-201), mot de poids fort d'abord
            uint bits = BitConverter.ToUInt32(BitConverter.GetBytes(123.456f), 0);
            store.HoldingRegisters.Set(200, (ushort)(bits >> 16));
            store.HoldingRegisters.Set(201, (ushort)(bits & 0xFFFF));

            // FC03 : registres 20090 à 20100 (valeurs 7000 à 7010)
            for (int i = 0; i <= 10; i++)
            {
                store.HoldingRegisters.Set((ushort)(20090 + i), (ushort)(7000 + i));
            }

            // FC03 : deux zones lisibles d'un bloc seulement (comme certains vrais appareils)
            //   400-401 : uniquement par une lecture de 2 registres commençant en 400
            //   500-503 : uniquement par une lecture de 4 registres commençant en 500
            store.HoldingRegisters.SetGroup(400, new ushort[] { 4000, 4001 });
            store.HoldingRegisters.SetGroup(500, new ushort[] { 5000, 5001, 5002, 5003 });

            // FC04 : registres d'entrée 300 à 305 (valeurs 500 à 505)
            for (int i = 0; i < 6; i++)
            {
                store.InputRegisters.Set((ushort)(300 + i), (ushort)(500 + i));
            }
        }

        private static void AfficherLaCarte()
        {
            Console.WriteLine();
            Console.WriteLine("Carte de l'appareil factice (tout le reste répond par l'exception 02) :");
            Console.WriteLine("  FC01 bobines          : 10, 11, 20");
            Console.WriteLine("  FC02 entrées          : 5, 6");
            Console.WriteLine("  FC03 registres maint. : 100-109, 200-201 (float 123.456), 20090-20100");
            Console.WriteLine("                          400-401 (lisibles par bloc de 2 seulement)");
            Console.WriteLine("                          500-503 (lisibles par bloc de 4 seulement)");
            Console.WriteLine("  FC04 registres entrée : 300-305");
            Console.WriteLine();
        }
    }
}
