using System;

namespace Mahys.Core
{
    /// <summary>
    /// Une « forme de lecture » : une fonction Modbus et le nombre de points lus
    /// à chaque demande. Exemples : FC03 x1, FC03 x2 (valeurs sur 32 bits), FC03 x4.
    /// Certains appareils refusent de lire 3001 seul mais acceptent 3001 et 3002
    /// ensemble : chaque forme se scanne donc séparément.
    /// </summary>
    public sealed class ReadForm : IEquatable<ReadForm>
    {
        public ModbusFunction Function { get; }

        /// <summary>Combien de points (registres ou bits) sont lus à chaque demande.</summary>
        public int Count { get; }

        public ReadForm(ModbusFunction function, int count = 1)
        {
            if (count < 1)
            {
                throw new ArgumentOutOfRangeException("count");
            }

            Function = function;
            Count = count;
        }

        public bool Equals(ReadForm other)
        {
            return other != null && Function == other.Function && Count == other.Count;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as ReadForm);
        }

        public override int GetHashCode()
        {
            return ((int)Function * 397) ^ Count;
        }

        public override string ToString()
        {
            return $"FC{(int)Function:D2} x{Count}";
        }
    }
}
