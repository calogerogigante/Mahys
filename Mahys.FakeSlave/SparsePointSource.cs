using System;
using System.Collections.Generic;
using NModbus;

namespace Mahys.FakeSlave
{
    /// <summary>
    /// Une zone mémoire Modbus "à trous" : seules les adresses explicitement
    /// définies existent. Les autres répondent par l'exception Modbus 02
    /// (Illegal Data Address), comme un vrai appareil.
    /// Chaque lecture reçue est affichée dans la console.
    /// </summary>
    public sealed class SparsePointSource<T> : IPointSource<T>
    {
        private readonly string _nom;
        private readonly Dictionary<int, T> _points = new Dictionary<int, T>();

        public SparsePointSource(string nom)
        {
            _nom = nom;
        }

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
                    Journal("lecture @" + startAddress + " x" + numberOfPoints + " -> exception 02");
                    throw new InvalidModbusRequestException(SlaveExceptionCodes.IllegalDataAddress);
                }

                result[i] = value;
            }

            Journal("lecture @" + startAddress + " x" + numberOfPoints + " -> ok");
            return result;
        }

        public void WritePoints(ushort startAddress, T[] points)
        {
            for (int i = 0; i < points.Length; i++)
            {
                _points[startAddress + i] = points[i];
            }
        }

        private void Journal(string message)
        {
            Console.WriteLine(DateTime.Now.ToString("HH:mm:ss.fff") + "  [" + _nom + "] " + message);
        }
    }
}
