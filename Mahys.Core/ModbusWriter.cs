using System;
using System.IO;
using NModbus;

namespace Mahys.Core
{
    /// <summary>
    /// Écrit des valeurs dans un esclave Modbus : un coil (FC05) ou plusieurs (FC15),
    /// un registre (FC06) ou plusieurs (FC16). La réponse de NModbus est traduite
    /// en un WriteResult, comme ModbusProbe le fait pour les lectures.
    /// Certains appareils refusent FC05 et FC06 : avec useMultiple, même un seul point
    /// est envoyé avec FC15 ou FC16.
    /// </summary>
    public sealed class ModbusWriter
    {
        // Limites du protocole Modbus pour une seule écriture.
        private const int MaxCoils = 1968;       // FC15
        private const int MaxRegisters = 123;    // FC16

        private readonly IModbusMaster _master;
        private readonly byte _slaveId;
        private readonly int _pauseMs;

        public ModbusWriter(IModbusMaster master, byte slaveId, int pauseMs = 30)
        {
            _master = master;
            _slaveId = slaveId;
            _pauseMs = pauseMs;
        }

        /// <summary>Écrit un coil : FC05, ou FC15 si useMultiple est vrai.</summary>
        public WriteResult WriteCoil(ushort address, bool value, bool useMultiple = false)
        {
            if (useMultiple)
            {
                return WriteCoils(address, new bool[] { value });
            }

            return Execute(5, address, 1, () => _master.WriteSingleCoil(_slaveId, address, value));
        }

        /// <summary>Écrit plusieurs coils d'un seul coup (FC15).</summary>
        public WriteResult WriteCoils(ushort address, bool[] values)
        {
            if (values == null)
            {
                throw new ArgumentNullException("values");
            }

            if (values.Length < 1 || values.Length > MaxCoils)
            {
                throw new ArgumentOutOfRangeException("values",
                    "Le nombre de coils doit être compris entre 1 et " + MaxCoils + ".");
            }

            if (address + values.Length > 65536)
            {
                throw new ArgumentOutOfRangeException("values",
                    "L'écriture dépasserait l'adresse 65535.");
            }

            return Execute(15, address, values.Length,
                           () => _master.WriteMultipleCoils(_slaveId, address, values));
        }

        /// <summary>
        /// Écrit un ou plusieurs registres. Un seul registre : FC06 (ou FC16 si useMultiple).
        /// Plusieurs : FC16, en une seule trame (l'appareil reçoit tous les mots ensemble).
        /// </summary>
        public WriteResult WriteRegisters(ushort address, ushort[] values, bool useMultiple = false)
        {
            if (values == null)
            {
                throw new ArgumentNullException("values");
            }

            if (values.Length < 1 || values.Length > MaxRegisters)
            {
                throw new ArgumentOutOfRangeException("values",
                    "Le nombre de registres doit être compris entre 1 et " + MaxRegisters + ".");
            }

            if (address + values.Length > 65536)
            {
                throw new ArgumentOutOfRangeException("values",
                    "L'écriture dépasserait l'adresse 65535.");
            }

            if (values.Length == 1 && !useMultiple)
            {
                return Execute(6, address, 1,
                               () => _master.WriteSingleRegister(_slaveId, address, values[0]));
            }

            return Execute(16, address, values.Length,
                           () => _master.WriteMultipleRegisters(_slaveId, address, values));
        }

        private WriteResult Execute(int functionCode, ushort address, int count, Action write)
        {
            if (_pauseMs > 0)
            {
                System.Threading.Thread.Sleep(_pauseMs);
            }

            try
            {
                write();
                return WriteResult.FromSuccess(functionCode, address, count);
            }
            catch (SlaveException ex)
            {
                // L'appareil a répondu, mais par une exception Modbus.
                return WriteResult.FromException(functionCode, address, count, (byte)ex.SlaveExceptionCode);
            }
            catch (TimeoutException)
            {
                return WriteResult.FromNoResponse(functionCode, address, count);
            }
            catch (IOException)
            {
                return WriteResult.FromBadResponse(functionCode, address, count);
            }
            catch (NotImplementedException)
            {
                // Trame abîmée (code fonction inexistant) : même traitement qu'un mauvais CRC.
                return WriteResult.FromBadResponse(functionCode, address, count);
            }
        }
    }
}
