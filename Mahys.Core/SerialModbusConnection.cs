using System;
using System.IO.Ports;
using NModbus;
using NModbus.Serial;

namespace Mahys.Core
{
    /// <summary>
    /// Une liaison série Modbus RTU ouverte. À refermer avec Dispose()
    /// (le plus simple : l'utiliser dans un bloc using).
    /// </summary>
    public sealed class SerialModbusConnection : IDisposable
    {
        private readonly SerialPort _port;
        private readonly IModbusSerialMaster _master;
        private readonly int _pauseMs;

        /// <summary>
        /// Ouvre le port. Lève une exception si le port est inaccessible
        /// (déjà utilisé, débranché...).
        /// </summary>
        public SerialModbusConnection(string portName, int baudRate, Parity parity,
                                      int dataBits, StopBits stopBits, int timeoutMs, int pauseMs = 30)
        {
            _pauseMs = pauseMs;
            _port = new SerialPort(portName, baudRate, parity, dataBits, stopBits);
            _port.Open();

            try
            {
                SerialPortAdapter adapter = new SerialPortAdapter(_port);
                adapter.ReadTimeout = timeoutMs;
                adapter.WriteTimeout = timeoutMs;

                _master = new ModbusFactory().CreateRtuMaster(adapter);

                // Par défaut NModbus réessaie plusieurs fois après un timeout.
                // Pour un scan, ce serait désastreux : on désactive les réessais.
                _master.Transport.Retries = 0;
            }
            catch
            {
                // Si la préparation échoue, on ne laisse pas le port ouvert.
                _port.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Ouvre la connexion avec les réglages d'un DeviceInfo (vitesse, parité, bits de données,
        /// bits d'arrêt). Seules les valeurs que Mahys accepte sont permises : tout le reste est refusé
        /// avant d'ouvrir le port.
        /// </summary>
        public static SerialModbusConnection Open(string portName, DeviceInfo device, int timeoutMilliseconds, int pauseMilliseconds = 30)
        {
            Parity parity;
            switch (device.Parity)
            {
                case "None": parity = Parity.None; break;
                case "Even": parity = Parity.Even; break;
                case "Odd": parity = Parity.Odd; break;
                default:
                    throw new System.ArgumentException("Parité non permise : \"" + device.Parity
                                                       + "\" (attendu : None, Even ou Odd).", "device");
            }

            StopBits stopBits;
            switch (device.StopBits)
            {
                case "One": stopBits = StopBits.One; break;
                case "Two": stopBits = StopBits.Two; break;
                default:
                    throw new System.ArgumentException("Bits d'arrêt non permis : \"" + device.StopBits
                                                       + "\" (attendu : One ou Two).", "device");
            }

            if (device.DataBits < 7 || device.DataBits > 8)
            {
                throw new System.ArgumentException("Bits de données non permis : " + device.DataBits
                                                   + " (attendu : 7 ou 8).", "device");
            }

            return new SerialModbusConnection(portName, device.BaudRate, parity, device.DataBits,
                                              stopBits, timeoutMilliseconds, pauseMilliseconds);
        }

        /// <summary>Crée une sonde pour interroger l'esclave dont on donne l'adresse.</summary>
        public ModbusProbe CreateProbe(byte slaveId)
        {
            return new ModbusProbe(_master, slaveId, _pauseMs);
        }

        /// <summary>Crée un écrivain pour envoyer des valeurs à l'esclave dont on donne l'adresse.</summary>
        public ModbusWriter CreateWriter(byte slaveId)
        {
            return new ModbusWriter(_master, slaveId, _pauseMs);
        }

        public void Dispose()
        {
            _master.Dispose();
            _port.Dispose();
        }
    }
}
