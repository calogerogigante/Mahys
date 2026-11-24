using System;
using NModbus;

namespace Mahys.Core
{
    /// <summary>
    /// Le résultat du sondage d'UNE adresse avec UNE fonction Modbus,
    /// pour une lecture d'un ou de plusieurs points (registres ou bits).
    /// </summary>
    public sealed class ProbeResult
    {
        private readonly ushort[] _values;

        public ModbusFunction Function { get; }
        public ushort Address { get; }
        public ProbeOutcome Outcome { get; }

        /// <summary>Combien de points (registres ou bits) la lecture demandait.</summary>
        public int Count { get; }

        /// <summary>Les valeurs lues, dans l'ordre. Vide si Outcome n'est pas Ok.</summary>
        public System.Collections.Generic.IReadOnlyList<ushort> Values
        {
            get { return Array.AsReadOnly(_values); }
        }

        /// <summary>La première valeur lue (0 s'il n'y en a pas). Pratique quand Count vaut 1.</summary>
        public ushort Value
        {
            get { return _values.Length > 0 ? _values[0] : (ushort)0; }
        }

        /// <summary>Le code d'exception Modbus. Significatif seulement pour les exceptions.</summary>
        public byte ExceptionCode { get; }

        /// <summary>Vrai si l'appareil a répondu avec des valeurs.</summary>
        public bool Exists
        {
            get { return Outcome == ProbeOutcome.Ok; }
        }

        private ProbeResult(ModbusFunction function, ushort address, int count,
                            ProbeOutcome outcome, ushort[] values, byte exceptionCode)
        {
            Function = function;
            Address = address;
            Count = count;
            Outcome = outcome;
            _values = values;
            ExceptionCode = exceptionCode;
        }

        /// <summary>Lecture d'un seul point qui a réussi.</summary>
        public static ProbeResult FromValue(ModbusFunction function, ushort address, ushort value)
        {
            return FromValues(function, address, new ushort[] { value });
        }

        /// <summary>Lecture de plusieurs points qui a réussi.</summary>
        public static ProbeResult FromValues(ModbusFunction function, ushort address, ushort[] values)
        {
            if (values == null || values.Length == 0)
            {
                throw new ArgumentException("Il faut au moins une valeur.", "values");
            }

            return new ProbeResult(function, address, values.Length,
                                   ProbeOutcome.Ok, (ushort[])values.Clone(), 0);
        }

        public static ProbeResult FromException(ModbusFunction function, ushort address,
                                                byte exceptionCode, int count = 1)
        {
            ProbeOutcome outcome = (exceptionCode == SlaveExceptionCodes.IllegalDataAddress)
                                   ? ProbeOutcome.IllegalAddress
                                   : ProbeOutcome.OtherException;

            return new ProbeResult(function, address, count, outcome, new ushort[0], exceptionCode);
        }

        public static ProbeResult FromNoResponse(ModbusFunction function, ushort address, int count = 1)
        {
            return new ProbeResult(function, address, count, ProbeOutcome.NoResponse, new ushort[0], 0);
        }

        public static ProbeResult FromBadResponse(ModbusFunction function, ushort address, int count = 1)
        {
            return new ProbeResult(function, address, count, ProbeOutcome.BadResponse, new ushort[0], 0);
        }

        public override string ToString()
        {
            string prefix = $"FC{(int)Function:D2} @{Address}" + (Count > 1 ? $" x{Count}" : "");

            switch (Outcome)
            {
                case ProbeOutcome.Ok: return $"{prefix} = {string.Join(" ", _values)}";
                case ProbeOutcome.IllegalAddress: return $"{prefix} : adresse inexistante (exception 02)";
                case ProbeOutcome.OtherException: return $"{prefix} : exception {ExceptionCode:D2}";
                case ProbeOutcome.BadResponse: return $"{prefix} : réponse corrompue";
                default: return $"{prefix} : pas de réponse";
            }
        }
    }
}
