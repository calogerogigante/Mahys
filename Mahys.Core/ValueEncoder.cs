using System;
using System.Globalization;

namespace Mahys.Core
{
    /// <summary>Pourquoi une valeur saisie est refusée.</summary>
    public enum EncodeError
    {
        None,

        /// <summary>Rien n'a été saisi.</summary>
        Empty,

        /// <summary>Un bit ne vaut que 0 ou 1.</summary>
        NotABit,

        /// <summary>Un binaire ne contient que des 0 et des 1.</summary>
        NotBinary,

        /// <summary>Le binaire n'a pas le bon nombre de chiffres (voir ExpectedBits).</summary>
        WrongBinaryLength,

        /// <summary>Un entier était attendu.</summary>
        NotAnInteger,

        /// <summary>Un nombre était attendu.</summary>
        NotANumber,

        /// <summary>NaN et l'infini ne s'écrivent pas.</summary>
        NotFinite,

        /// <summary>La valeur est trop petite ou trop grande (voir Minimum et Maximum).</summary>
        OutOfRange
    }

    /// <summary>Le résultat de l'encodage d'une valeur saisie : les registres à écrire, ou la raison du refus.</summary>
    public sealed class EncodeResult
    {
        public EncodeError Error { get; }

        public bool Succeeded
        {
            get { return Error == EncodeError.None; }
        }

        /// <summary>Les registres à écrire, dans l'ordre où on les envoie. Vide en cas de refus.
        /// Pour un bit : un seul mot, 0 ou 1.</summary>
        public ushort[] Words { get; }

        /// <summary>Les bornes permises (pour OutOfRange), déjà écrites avec la culture demandée.</summary>
        public string Minimum { get; }

        public string Maximum { get; }

        /// <summary>Le nombre de chiffres attendus (pour WrongBinaryLength).</summary>
        public int ExpectedBits { get; }

        private EncodeResult(EncodeError error, ushort[] words, string minimum, string maximum, int expectedBits)
        {
            Error = error;
            Words = words;
            Minimum = minimum;
            Maximum = maximum;
            ExpectedBits = expectedBits;
        }

        public static EncodeResult Ok(ushort[] words)
        {
            return new EncodeResult(EncodeError.None, words, "", "", 0);
        }

        public static EncodeResult Fail(EncodeError error)
        {
            return new EncodeResult(error, new ushort[0], "", "", 0);
        }

        public static EncodeResult OutOfRange(string minimum, string maximum)
        {
            return new EncodeResult(EncodeError.OutOfRange, new ushort[0], minimum, maximum, 0);
        }

        public static EncodeResult WrongBinaryLength(int expectedBits)
        {
            return new EncodeResult(EncodeError.WrongBinaryLength, new ushort[0], "", "", expectedBits);
        }
    }

    /// <summary>
    /// Transforme une valeur saisie (du texte) en registres à écrire, selon le type du point
    /// et l'ordre des mots. C'est l'inverse de ValueInterpreter. Tout ce qui n'est pas
    /// exactement dans le format du point est refusé.
    /// </summary>
    public static class ValueEncoder
    {
        public static EncodeResult Encode(ReadForm form, ValueKind kind, WordOrder order,
                                          string text, CultureInfo culture)
        {
            if (form == null)
            {
                throw new ArgumentNullException("form");
            }
            if (culture == null)
            {
                throw new ArgumentNullException("culture");
            }
            if (!ValueKinds.IsAllowed(form, kind))
            {
                throw new ArgumentException("Le type " + kind + " n'est pas permis pour " + form + ".", "kind");
            }

            string trimmed = (text ?? "").Trim();
            if (trimmed.Length == 0)
            {
                return EncodeResult.Fail(EncodeError.Empty);
            }

            switch (kind)
            {
                case ValueKind.Bit:
                    return EncodeBit(trimmed);
                case ValueKind.Binary:
                    return EncodeBinary(trimmed, form.Count);
                case ValueKind.Unsigned:
                    return EncodeUnsigned(trimmed, form.Count, order, culture);
                case ValueKind.Signed:
                    return EncodeSigned(trimmed, form.Count, order, culture);
                case ValueKind.Float32:
                    return EncodeFloat32(trimmed, order, culture);
                default:
                    return EncodeFloat64(trimmed, order, culture);
            }
        }

        private static EncodeResult EncodeBit(string text)
        {
            if (text == "0")
            {
                return EncodeResult.Ok(new ushort[] { 0 });
            }
            if (text == "1")
            {
                return EncodeResult.Ok(new ushort[] { 1 });
            }
            return EncodeResult.Fail(EncodeError.NotABit);
        }

        // Les groupes de 16 chiffres sont les registres, dans l'ordre où ils sont envoyés
        // (comme ValueInterpreter.ToBinary les affiche : l'ordre des mots n'y joue pas).
        private static EncodeResult EncodeBinary(string text, int registerCount)
        {
            string digits = text.Replace(" ", "");

            foreach (char c in digits)
            {
                if (c != '0' && c != '1')
                {
                    return EncodeResult.Fail(EncodeError.NotBinary);
                }
            }

            if (digits.Length != 16 * registerCount)
            {
                return EncodeResult.WrongBinaryLength(16 * registerCount);
            }

            ushort[] words = new ushort[registerCount];
            for (int i = 0; i < registerCount; i++)
            {
                words[i] = Convert.ToUInt16(digits.Substring(16 * i, 16), 2);
            }
            return EncodeResult.Ok(words);
        }

        private static EncodeResult EncodeUnsigned(string text, int registerCount, WordOrder order, CultureInfo culture)
        {
            decimal value;
            if (!TryParseInteger(text, culture, out value))
            {
                return EncodeResult.Fail(EncodeError.NotAnInteger);
            }

            int bits = 16 * registerCount;
            decimal min = 0;
            decimal max = (bits == 64) ? (decimal)ulong.MaxValue : (decimal)((1UL << bits) - 1);

            if (value < min || value > max)
            {
                return EncodeResult.OutOfRange(min.ToString(culture), max.ToString(culture));
            }

            return EncodeResult.Ok(ToWords((ulong)value, registerCount, order));
        }

        private static EncodeResult EncodeSigned(string text, int registerCount, WordOrder order, CultureInfo culture)
        {
            decimal value;
            if (!TryParseInteger(text, culture, out value))
            {
                return EncodeResult.Fail(EncodeError.NotAnInteger);
            }

            int bits = 16 * registerCount;
            decimal min = (bits == 64) ? (decimal)long.MinValue : -(decimal)(1L << (bits - 1));
            decimal max = (bits == 64) ? (decimal)long.MaxValue : (decimal)((1L << (bits - 1)) - 1);

            if (value < min || value > max)
            {
                return EncodeResult.OutOfRange(min.ToString(culture), max.ToString(culture));
            }

            // Complément à deux, limité au nombre de bits du point.
            ulong raw = unchecked((ulong)(long)value);
            if (bits < 64)
            {
                raw &= (1UL << bits) - 1;
            }

            return EncodeResult.Ok(ToWords(raw, registerCount, order));
        }

        private static EncodeResult EncodeFloat32(string text, WordOrder order, CultureInfo culture)
        {
            double value;
            EncodeResult problem = ParseFinite(text, culture, out value);
            if (problem != null)
            {
                return problem;
            }

            if (Math.Abs(value) > float.MaxValue)
            {
                return EncodeResult.OutOfRange((-float.MaxValue).ToString(culture), float.MaxValue.ToString(culture));
            }

            uint bits = BitConverter.ToUInt32(BitConverter.GetBytes((float)value), 0);
            return EncodeResult.Ok(ToWords(bits, 2, order));
        }

        private static EncodeResult EncodeFloat64(string text, WordOrder order, CultureInfo culture)
        {
            double value;
            EncodeResult problem = ParseFinite(text, culture, out value);
            if (problem != null)
            {
                return problem;
            }

            ulong bits = unchecked((ulong)BitConverter.DoubleToInt64Bits(value));
            return EncodeResult.Ok(ToWords(bits, 4, order));
        }

        // Un entier : un signe éventuel et des chiffres (séparateurs de milliers tolérés), rien d'autre.
        // On passe par decimal, qui contient sans perte tous les entiers de 64 bits.
        private static bool TryParseInteger(string text, CultureInfo culture, out decimal value)
        {
            return decimal.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowThousands,
                                    culture, out value);
        }

        // Un nombre fini. Retourne null s'il est bon, sinon le résultat de refus.
        private static EncodeResult ParseFinite(string text, CultureInfo culture, out double value)
        {
            if (!double.TryParse(text, NumberStyles.Float, culture, out value))
            {
                return EncodeResult.Fail(EncodeError.NotANumber);
            }
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return EncodeResult.Fail(EncodeError.NotFinite);
            }
            return null;
        }

        // Découpe une valeur en registres de 16 bits. Poids fort d'abord, puis on inverse
        // si l'appareil attend le poids faible d'abord (c'est l'inverse de ValueInterpreter.ToUnsigned).
        private static ushort[] ToWords(ulong value, int registerCount, WordOrder order)
        {
            ushort[] words = new ushort[registerCount];
            for (int i = 0; i < registerCount; i++)
            {
                int shift = 16 * (registerCount - 1 - i);
                words[i] = (ushort)((value >> shift) & 0xFFFF);
            }

            if (order == WordOrder.LowWordFirst)
            {
                Array.Reverse(words);
            }
            return words;
        }
    }
}
