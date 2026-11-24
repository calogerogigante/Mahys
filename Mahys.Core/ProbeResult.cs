using NModbus;

namespace Mahys.Core
{
    /// <summary>
    /// Le résultat du sondage d'UNE adresse avec UNE fonction Modbus.
    /// </summary>
    public sealed class ProbeResult
    {
        public ModbusFunction Function { get; }
        public ushort Address { get; }
        public ProbeOutcome Outcome { get; }

        /// <summary>La valeur lue (0 ou 1 pour une bobine). Significatif seulement si Outcome = Ok.</summary>
        public ushort Value { get; }

        /// <summary>Le code d'exception Modbus. Significatif seulement pour les exceptions.</summary>
        public byte ExceptionCode { get; }

        /// <summary>Vrai si l'appareil a répondu avec une valeur.</summary>
        public bool Exists
        {
            get { return Outcome == ProbeOutcome.Ok; }
        }

        private ProbeResult(ModbusFunction function, ushort address,
                            ProbeOutcome outcome, ushort value, byte exceptionCode)
        {
            Function = function;
            Address = address;
            Outcome = outcome;
            Value = value;
            ExceptionCode = exceptionCode;
        }

        public static ProbeResult FromValue(ModbusFunction function, ushort address, ushort value)
        {
            return new ProbeResult(function, address, ProbeOutcome.Ok, value, 0);
        }

        public static ProbeResult FromException(ModbusFunction function, ushort address, byte exceptionCode)
        {
            ProbeOutcome outcome = (exceptionCode == SlaveExceptionCodes.IllegalDataAddress)
                                   ? ProbeOutcome.IllegalAddress
                                   : ProbeOutcome.OtherException;

            return new ProbeResult(function, address, outcome, 0, exceptionCode);
        }

        public static ProbeResult FromNoResponse(ModbusFunction function, ushort address)
        {
            return new ProbeResult(function, address, ProbeOutcome.NoResponse, 0, 0);
        }
        public static ProbeResult FromBadResponse(ModbusFunction function, ushort address)
        {
            return new ProbeResult(function, address, ProbeOutcome.BadResponse, 0, 0);
        }
        public override string ToString()
        {
            string prefix = $"FC{(int)Function:D2} @{Address}";

            switch (Outcome)
            {
                case ProbeOutcome.Ok: return $"{prefix} = {Value}";
                case ProbeOutcome.IllegalAddress: return $"{prefix} : adresse inexistante (exception 02)";
                case ProbeOutcome.OtherException: return $"{prefix} : exception {ExceptionCode:D2}";
                case ProbeOutcome.BadResponse: return $"{prefix} : réponse corrompue";
                default: return $"{prefix} : pas de réponse";
            }
        }
    }
}
