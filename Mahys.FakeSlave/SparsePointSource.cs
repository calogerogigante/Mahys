using System.Collections.Generic;
using NModbus;

namespace Mahys.FakeSlave
{
    /// <summary>
    /// Une zone mémoire Modbus "à trous" : seules les adresses explicitement
    /// définies existent. Les autres répondent par l'exception Modbus 02
    /// (Illegal Data Address), comme un vrai appareil.
    /// </summary>
    public sealed class SparsePointSource<T> : IPointSource<T>
    {
        private readonly Dictionary<int, T> _points = new Dictionary<int, T>();

        /// <summary>Définit (ou modifie) la valeur d'une adresse.</summary>
        public void Set(ushort address, T value)
        {
            _points[address] = value;
        }

        public T[] ReadPoints(ushort startAddress, ushort numberOfPoints)
        {
            T[] result = new T[numberOfPoints];

            for (int i = 0; i < numberOfPoints; i++)
            {
                int address = startAddress + i;

                T value;
                if (!_points.TryGetValue(address, out value))
                {
                    // Une seule adresse inexistante dans la plage demandée
                    // suffit à refuser toute la lecture.
                    throw new InvalidModbusRequestException(SlaveExceptionCodes.IllegalDataAddress);
                }

                result[i] = value;
            }

            return result;
        }

        public void WritePoints(ushort startAddress, T[] points)
        {
            for (int i = 0; i < points.Length; i++)
            {
                _points[startAddress + i] = points[i];
            }
        }
    }
}
