using System;

namespace Mahys.Core
{
    /// <summary>
    /// Lit une suite de registres (mots de 16 bits) sous différentes formes :
    /// binaire, entier non signé, entier signé, float (2 mots) et double (4 mots).
    /// </summary>
    public static class ValueInterpreter
    {
        /// <summary>Les bits de chaque registre, 16 par groupe, dans l'ordre où ils ont été lus.</summary>
        public static string ToBinary(ushort[] words)
        {
            CheckWords(words, 1, int.MaxValue);

            string[] groups = new string[words.Length];
            for (int i = 0; i < words.Length; i++)
            {
                groups[i] = Convert.ToString(words[i], 2).PadLeft(16, '0');
            }
            return string.Join(" ", groups);
        }

        /// <summary>Entier non signé sur 1 à 4 registres (16 à 64 bits).</summary>
        public static ulong ToUnsigned(ushort[] words, WordOrder order)
        {
            CheckWords(words, 1, 4);

            ulong value = 0;
            for (int i = 0; i < words.Length; i++)
            {
                int index = order == WordOrder.HighWordFirst ? i : words.Length - 1 - i;
                value = (value << 16) | words[index];
            }
            return value;
        }

        /// <summary>Entier signé (complément à deux) sur 1 à 4 registres.</summary>
        public static long ToSigned(ushort[] words, WordOrder order)
        {
            ulong value = ToUnsigned(words, order);

            int bits = 16 * words.Length;
            if (bits < 64 && (value & (1UL << (bits - 1))) != 0)
            {
                // Le bit de signe est à 1 : on remplit les bits au-dessus avec des 1.
                value |= ulong.MaxValue << bits;
            }

            return unchecked((long)value);
        }

        /// <summary>Nombre à virgule flottante 32 bits (IEEE 754), sur exactement 2 registres.</summary>
        public static float ToFloat(ushort[] words, WordOrder order)
        {
            CheckWords(words, 2, 2);

            uint bits = (uint)ToUnsigned(words, order);
            return BitConverter.ToSingle(BitConverter.GetBytes(bits), 0);
        }

        /// <summary>Nombre à virgule flottante 64 bits (IEEE 754), sur exactement 4 registres.</summary>
        public static double ToDouble(ushort[] words, WordOrder order)
        {
            CheckWords(words, 4, 4);

            long bits = unchecked((long)ToUnsigned(words, order));
            return BitConverter.Int64BitsToDouble(bits);
        }

        private static void CheckWords(ushort[] words, int min, int max)
        {
            if (words == null)
            {
                throw new ArgumentNullException("words");
            }
            if (words.Length < min || words.Length > max)
            {
                throw new ArgumentException("Il faut entre " + min + " et " + max
                                            + " registre(s), pas " + words.Length + ".", "words");
            }
        }
    }
}
