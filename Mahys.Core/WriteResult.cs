namespace Mahys.Core
{
    /// <summary>
    /// Le résultat d'une écriture : ce que l'appareil a répondu.
    /// </summary>
    public sealed class WriteResult
    {
        /// <summary>Le code de fonction utilisé : 5 (un coil), 6 (un registre) ou 16 (plusieurs registres).</summary>
        public int FunctionCode { get; }

        public ushort Address { get; }

        /// <summary>Combien de points (coils ou registres) l'écriture portait.</summary>
        public int Count { get; }

        public ProbeOutcome Outcome { get; }

        /// <summary>Le code d'exception Modbus. Significatif seulement pour les exceptions.</summary>
        public byte ExceptionCode { get; }

        /// <summary>Vrai si l'appareil a accepté l'écriture.</summary>
        public bool Succeeded
        {
            get { return Outcome == ProbeOutcome.Ok; }
        }

        private WriteResult(int functionCode, ushort address, int count,
                            ProbeOutcome outcome, byte exceptionCode)
        {
            FunctionCode = functionCode;
            Address = address;
            Count = count;
            Outcome = outcome;
            ExceptionCode = exceptionCode;
        }

        public static WriteResult FromSuccess(int functionCode, ushort address, int count)
        {
            return new WriteResult(functionCode, address, count, ProbeOutcome.Ok, 0);
        }

        public static WriteResult FromException(int functionCode, ushort address, int count, byte exceptionCode)
        {
            // L'exception 02 (adresse inexistante) a son propre résultat, comme pour une lecture.
            ProbeOutcome outcome = (exceptionCode == 2)
                                   ? ProbeOutcome.IllegalAddress
                                   : ProbeOutcome.OtherException;

            return new WriteResult(functionCode, address, count, outcome, exceptionCode);
        }

        public static WriteResult FromNoResponse(int functionCode, ushort address, int count)
        {
            return new WriteResult(functionCode, address, count, ProbeOutcome.NoResponse, 0);
        }

        public static WriteResult FromBadResponse(int functionCode, ushort address, int count)
        {
            return new WriteResult(functionCode, address, count, ProbeOutcome.BadResponse, 0);
        }

        public override string ToString()
        {
            string prefix = $"FC{FunctionCode:D2} @{Address}" + (Count > 1 ? $" x{Count}" : "");

            switch (Outcome)
            {
                case ProbeOutcome.Ok: return prefix + " : écriture acceptée";
                case ProbeOutcome.IllegalAddress: return prefix + " : adresse inexistante (exception 02)";
                case ProbeOutcome.OtherException: return prefix + $" : exception {ExceptionCode:D2}";
                case ProbeOutcome.BadResponse: return prefix + " : réponse corrompue";
                default: return prefix + " : pas de réponse";
            }
        }
    }
}
