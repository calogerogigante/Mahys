using System;
using System.IO;
using NModbus;

namespace Mahys.Core
{
    /// <summary>
    /// Sonde UNE adresse avec UNE fonction Modbus, et traduit la réponse de
    /// NModbus en un ProbeResult.
    /// </summary>
    public sealed class ModbusProbe
    {
        private readonly IModbusMaster _master;
        private readonly byte _slaveId;

        public ModbusProbe(IModbusMaster master, byte slaveId)
        {
            _master = master;
            _slaveId = slaveId;
        }

        public ProbeResult Probe(ModbusFunction function, ushort address)
        {
            try
            {
                switch (function)
                {
                    case ModbusFunction.ReadCoils:
                        {
                            bool[] bits = _master.ReadCoils(_slaveId, address, 1);
                            return ProbeResult.FromValue(function, address, (ushort)(bits[0] ? 1 : 0));
                        }

                    case ModbusFunction.ReadDiscreteInputs:
                        {
                            bool[] bits = _master.ReadInputs(_slaveId, address, 1);
                            return ProbeResult.FromValue(function, address, (ushort)(bits[0] ? 1 : 0));
                        }

                    case ModbusFunction.ReadHoldingRegisters:
                        {
                            ushort[] regs = _master.ReadHoldingRegisters(_slaveId, address, 1);
                            return ProbeResult.FromValue(function, address, regs[0]);
                        }

                    case ModbusFunction.ReadInputRegisters:
                        {
                            ushort[] regs = _master.ReadInputRegisters(_slaveId, address, 1);
                            return ProbeResult.FromValue(function, address, regs[0]);
                        }

                    default:
                        throw new ArgumentOutOfRangeException("function");
                }
            }
            catch (SlaveException ex)
            {
                // L'appareil a répondu, mais par une exception Modbus.
                return ProbeResult.FromException(function, address, (byte)ex.SlaveExceptionCode);
            }
            catch (TimeoutException)
            {
                // L'appareil n'a rien répondu dans le délai.
                return ProbeResult.FromNoResponse(function, address);
            }
            catch (IOException)
            {
                // Une réponse est arrivée, mais elle est abîmée (mauvais CRC, trame tronquée).
                return ProbeResult.FromBadResponse(function, address);
            }
        }
    }
}
