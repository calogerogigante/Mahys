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

        /// <summary>
        /// Ouvre le port. Lève une exception si le port est inaccessible
        /// (déjà utilisé, débranché...).
        /// </summary>
        public SerialModbusConnection(string portName, int baudRate, Parity parity,
                                      int dataBits, StopBits stopBits, int timeoutMs)
        {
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

        /// <summary>Crée une sonde pour interroger l'esclave dont on donne l'adresse.</summary>
        public ModbusProbe CreateProbe(byte slaveId)
        {
            return new ModbusProbe(_master, slaveId);
        }

        public void Dispose()
        {
            _master.Dispose();
            _port.Dispose();
        }
    }
}
