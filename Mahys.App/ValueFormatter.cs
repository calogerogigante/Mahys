using System;
using Mahys.Core;

namespace Mahys.App
{
    /// <summary>
    /// Le texte affiché pour une valeur, selon le type choisi.
    /// </summary>
    internal static class ValueFormatter
    {
        private const double TinyFloat = 1e-30;
        private const double TinyDouble = 1e-100;

        public const string Dash = "–";

        public static string Format(ValueKind kind, ushort[] words, WordOrder order)
        {
            switch (kind)
            {
                case ValueKind.Bit:
                    return words.Length > 0 ? words[0].ToString() : Dash;
                case ValueKind.Binary:
                    return ValueInterpreter.ToBinary(words);
                case ValueKind.Unsigned:
                    return ValueInterpreter.ToUnsigned(words, order).ToString("N0");
                case ValueKind.Signed:
                    return ValueInterpreter.ToSigned(words, order).ToString("N0");
                case ValueKind.Float32:
                case ValueKind.Float64:
                    return FloatText(words, order);
                default:
                    return Dash;
            }
        }

        /// <summary>
        /// Un float (2 registres) ou un double (4 registres). Un tiret si ce n'est pas un nombre
        /// ou si la valeur est microscopique sans être nulle.
        /// </summary>
        public static string FloatText(ushort[] words, WordOrder order)
        {
            bool isDouble = (words.Length == 4);
            double value = isDouble
                ? ValueInterpreter.ToDouble(words, order)
                : ValueInterpreter.ToFloat(words, order);
            double tiny = isDouble ? TinyDouble : TinyFloat;

            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return Dash;
            }
            if (value != 0 && Math.Abs(value) < tiny)
            {
                return Dash;
            }
            return isDouble ? value.ToString("G15") : ((float)value).ToString("G7");
        }
    }
}
