using System;
using System.Collections.Generic;
using NModbus;

namespace Mahys.FakeSlave
{
    /// <summary>
    /// Une zone mémoire Modbus "à trous" : seules les adresses explicitement
    /// définies existent. Les autres répondent par l'exception Modbus 02
    /// (Illegal Data Address), comme un vrai appareil.
    /// Certaines adresses peuvent former un "groupe" : elles ne répondent alors
    /// que si la lecture reçue correspond exactement au groupe (même départ,
    /// même nombre de points), comme certains vrais appareils.
    /// Chaque lecture reçue est affichée dans la console.
    /// </summary>
    public sealed class SparsePointSource<T> : IPointSource<T>
    {
        private sealed class Groupe
        {
            public int Debut;
            public int Longueur;
        }

        private readonly string _nom;
        private readonly Dictionary<int, T> _points = new Dictionary<int, T>();
        private readonly Dictionary<int, Groupe> _groupes = new Dictionary<int, Groupe>();

        // Comportements « capricieux » : un plafond à l'écriture, ou une écriture ignorée.
        private readonly Dictionary<int, T> _plafonds = new Dictionary<int, T>();
        private readonly HashSet<int> _ecrituresIgnorees = new HashSet<int>();

        public SparsePointSource(string nom)
        {
            _nom = nom;
        }

        /// <summary>Définit (ou modifie) la valeur d'une adresse.</summary>
        public void Set(ushort address, T value)
        {
            _points[address] = value;
        }

        /// <summary>
        /// Définit un groupe d'adresses consécutives, lisible seulement d'un seul bloc :
        /// une lecture qui touche une adresse du groupe doit commencer au début du groupe
        /// et porter exactement sur toute sa longueur.
        /// </summary>
        public void SetGroup(ushort start, T[] values)
        {
            Groupe groupe = new Groupe();
            groupe.Debut = start;
            groupe.Longueur = values.Length;

            for (int i = 0; i < values.Length; i++)
            {
                _points[start + i] = values[i];
                _groupes[start + i] = groupe;
            }
        }

        /// <summary>
        /// L'appareil accepte l'écriture mais plafonne la valeur : une valeur plus grande
        /// que le maximum est remplacée par le maximum.
        /// </summary>
        public void SetCeiling(ushort address, T maximum)
        {
            _plafonds[address] = maximum;
        }

        /// <summary>L'appareil répond « OK » à l'écriture mais ne change pas la valeur.</summary>
        public void SetWriteIgnored(ushort address)
        {
            _ecrituresIgnorees.Add(address);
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

                Groupe groupe;
                if (_groupes.TryGetValue(address, out groupe)
                    && (startAddress != groupe.Debut || numberOfPoints != groupe.Longueur))
                {
                    Journal("lecture @" + startAddress + " x" + numberOfPoints
                            + " -> exception 02 (groupe @" + groupe.Debut + " x" + groupe.Longueur + " lisible d'un bloc seulement)");
                    throw new InvalidModbusRequestException(SlaveExceptionCodes.IllegalDataAddress);
                }

                result[i] = value;
            }

            Journal("lecture @" + startAddress + " x" + numberOfPoints + " -> ok");
            return result;
        }

        public void WritePoints(ushort startAddress, T[] points)
        {
            // Tout ou rien : on vérifie d'abord que toutes les adresses existent
            // et respectent leur groupe, avant de modifier quoi que ce soit.
            for (int i = 0; i < points.Length; i++)
            {
                int address = startAddress + i;

                if (!_points.ContainsKey(address))
                {
                    Journal("écriture @" + startAddress + " x" + points.Length + " -> exception 02");
                    throw new InvalidModbusRequestException(SlaveExceptionCodes.IllegalDataAddress);
                }

                Groupe groupe;
                if (_groupes.TryGetValue(address, out groupe)
                    && (startAddress != groupe.Debut || points.Length != groupe.Longueur))
                {
                    Journal("écriture @" + startAddress + " x" + points.Length
                            + " -> exception 02 (groupe @" + groupe.Debut + " x" + groupe.Longueur + " écrit d'un bloc seulement)");
                    throw new InvalidModbusRequestException(SlaveExceptionCodes.IllegalDataAddress);
                }
            }

            string remarque = "";
            for (int i = 0; i < points.Length; i++)
            {
                int address = startAddress + i;

                if (_ecrituresIgnorees.Contains(address))
                {
                    remarque += " [@" + address + " : écriture ignorée]";
                    continue;
                }

                T value = points[i];
                T plafond;
                if (_plafonds.TryGetValue(address, out plafond)
                    && Comparer<T>.Default.Compare(value, plafond) > 0)
                {
                    remarque += " [@" + address + " : borné à " + plafond + "]";
                    value = plafond;
                }

                _points[address] = value;
            }

            Journal("écriture @" + startAddress + " x" + points.Length + " -> ok" + remarque);
        }

        private void Journal(string message)
        {
            Console.WriteLine(DateTime.Now.ToString("HH:mm:ss.fff") + "  [" + _nom + "] " + message);
        }
    }
}
