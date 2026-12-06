using System.Collections.Generic;
using System.Linq;

namespace Mahys.Core
{
    /// <summary>
    /// Le type retenu pour interpréter un point du profil (choisi dans l'onglet rapport).
    /// </summary>
    public enum ValueKind
    {
        /// <summary>Un bit (FC01 et FC02).</summary>
        Bit,

        /// <summary>Un mot d'état ou d'alarme : on veut voir les bits.</summary>
        Binary,

        Unsigned,
        Signed,

        /// <summary>Nombre à virgule flottante sur 2 registres.</summary>
        Float32,

        /// <summary>Nombre à virgule flottante sur 4 registres.</summary>
        Float64
    }

    /// <summary>Quels types sont permis pour une forme de lecture.</summary>
    public static class ValueKinds
    {
        /// <summary>
        /// Les types permis, le premier étant celui par défaut.
        /// Bits : Bit. Registres : Unsigned et Signed (jusqu'à 4 registres), Float32 pour 2 registres,
        /// Float64 pour 4 registres, et Binary toujours.
        /// </summary>
        public static IReadOnlyList<ValueKind> AllowedFor(ReadForm form)
        {
            if (!ReadsRegisters(form))
            {
                return new[] { ValueKind.Bit };
            }

            List<ValueKind> kinds = new List<ValueKind>();
            if (form.Count <= 4)
            {
                kinds.Add(ValueKind.Unsigned);
                kinds.Add(ValueKind.Signed);
            }
            if (form.Count == 2)
            {
                kinds.Add(ValueKind.Float32);
            }
            if (form.Count == 4)
            {
                kinds.Add(ValueKind.Float64);
            }
            kinds.Add(ValueKind.Binary);
            return kinds;
        }

        public static bool IsAllowed(ReadForm form, ValueKind kind)
        {
            return AllowedFor(form).Contains(kind);
        }

        /// <summary>Vrai si l'ordre des mots a un sens : une lecture de plusieurs registres.</summary>
        public static bool NeedsWordOrder(ReadForm form)
        {
            return ReadsRegisters(form) && form.Count > 1;
        }

        /// <summary>
        /// Vrai si Modbus permet d'écrire ce genre de point : les coils (FC01) et les registres
        /// de maintien (FC03). Les entrées discrètes (FC02) et les registres d'entrée (FC04)
        /// sont en lecture seule.
        /// </summary>
        public static bool IsWritable(ReadForm form)
        {
            return form.Function == ModbusFunction.ReadCoils
                   || form.Function == ModbusFunction.ReadHoldingRegisters;
        }


        private static bool ReadsRegisters(ReadForm form)
        {
            return form.Function == ModbusFunction.ReadHoldingRegisters
                   || form.Function == ModbusFunction.ReadInputRegisters;
        }
    }
}
