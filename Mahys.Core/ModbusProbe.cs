using System;
using System.IO;
using System.Linq;
using NModbus;

namespace Mahys.Core
{
    /// <summary>
    /// Sonde UNE adresse avec UNE fonction Modbus, et traduit la réponse de
    /// NModbus en un ProbeResult. La lecture peut porter sur plusieurs points
    /// d'un coup (par exemple 2 registres pour une valeur sur 32 bits).
    /// </summary>
    public sealed class ModbusProbe
    {
        // Limites du protocole Modbus pour une seule lecture.
        private const int MaxRegisters = 125;
        private const int MaxBits = 2000;

        private readonly IModbusMaster _master;
        private readonly byte _slaveId;
        private readonly int _pauseMs;

        public ModbusProbe(IModbusMaster master, byte slaveId, int pauseMs = 30)
        {
            _master = master;
            _slaveId = slaveId;
            _pauseMs = pauseMs;
        }

        public ProbeResult Probe(ModbusFunction function, ushort address, int count = 1)
        {
            bool bits = (function == ModbusFunction.ReadCoils
                         || function == ModbusFunction.ReadDiscreteInputs);
            int max = bits ? MaxBits : MaxRegisters;

            if (count < 1 || count > max)
            {
                throw new ArgumentOutOfRangeException("count",
                    "Le nombre de points doit être compris entre 1 et " + max + ".");
            }

            if (address + count > 65536)
            {
                throw new ArgumentOutOfRangeException("count",
                    "La lecture dépasserait l'adresse 65535.");
            }

            if (_pauseMs > 0)
            {
                System.Threading.Thread.Sleep(_pauseMs);
            }

            try
            {
                switch (function)
                {
                    case ModbusFunction.ReadCoils:
                        {
                            bool[] values = _master.ReadCoils(_slaveId, address, (ushort)count);
                            return ProbeResult.FromValues(function, address, BitsToWords(values, count));
                        }

                    case ModbusFunction.ReadDiscreteInputs:
                        {
                            bool[] values = _master.ReadInputs(_slaveId, address, (ushort)count);
                            return ProbeResult.FromValues(function, address, BitsToWords(values, count));
                        }

                    case ModbusFunction.ReadHoldingRegisters:
                        {
                            ushort[] regs = _master.ReadHoldingRegisters(_slaveId, address, (ushort)count);
                            return ProbeResult.FromValues(function, address, regs);
                        }

                    case ModbusFunction.ReadInputRegisters:
                        {
                            ushort[] regs = _master.ReadInputRegisters(_slaveId, address, (ushort)count);
                            return ProbeResult.FromValues(function, address, regs);
                        }

                    default:
                        throw new ArgumentOutOfRangeException("function");
                }
            }
            catch (SlaveException ex)
            {
                // L'appareil a répondu, mais par une exception Modbus.
                return ProbeResult.FromException(function, address, (byte)ex.SlaveExceptionCode, count);
            }
            catch (TimeoutException)
            {
                // L'appareil n'a rien répondu dans le délai.
                return ProbeResult.FromNoResponse(function, address, count);
            }
            catch (IOException)
            {
                // Une réponse est arrivée, mais elle est abîmée (mauvais CRC, trame tronquée).
                return ProbeResult.FromBadResponse(function, address, count);
            }
            catch (NotImplementedException)
            {
                // La trame est abîmée au point que son code fonction n'existe pas
                // (typiquement : parité ou vitesse mal réglées) : même traitement qu'un mauvais CRC.
                return ProbeResult.FromBadResponse(function, address, count);
            }
        }

        // Les bits sont représentés par 0 ou 1, comme une valeur de registre.
        private static ushort[] BitsToWords(bool[] bits, int count)
        {
            return bits.Take(count).Select(b => (ushort)(b ? 1 : 0)).ToArray();
        }
    }
}
