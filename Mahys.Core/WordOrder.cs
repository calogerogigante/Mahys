namespace Mahys.Core
{
    /// <summary>
    /// Dans une valeur qui occupe plusieurs registres, quel registre contient les bits de poids fort.
    /// </summary>
    public enum WordOrder
    {
        /// <summary>Le premier registre lu contient le poids fort (le plus courant).</summary>
        HighWordFirst,

        /// <summary>Le premier registre lu contient le poids faible.</summary>
        LowWordFirst
    }
}
