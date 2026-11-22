namespace Mahys.Core
{
    /// <summary>
    /// Les 4 fonctions Modbus de lecture que Mahys sait scanner.
    /// La valeur numérique de chaque élément est le code de fonction (FC) Modbus.
    /// </summary>
    public enum ModbusFunction
    {
        ReadCoils = 1,   // FC01
        ReadDiscreteInputs = 2,   // FC02
        ReadHoldingRegisters = 3,   // FC03
        ReadInputRegisters = 4    // FC04
    }
}
