using NModbus;

namespace Mahys.FakeSlave
{
    /// <summary>
    /// Les 4 zones mémoire d'un esclave Modbus, chacune "à trous".
    /// </summary>
    public sealed class SparseSlaveDataStore : ISlaveDataStore
    {
        public SparsePointSource<bool> Coils { get; } = new SparsePointSource<bool>("FC01");
        public SparsePointSource<bool> DiscreteInputs { get; } = new SparsePointSource<bool>("FC02");
        public SparsePointSource<ushort> HoldingRegisters { get; } = new SparsePointSource<ushort>("FC03");
        public SparsePointSource<ushort> InputRegisters { get; } = new SparsePointSource<ushort>("FC04");

        // NModbus appelle ses zones d'une façon un peu différente :
        // on fait la correspondance ici.
        IPointSource<bool> ISlaveDataStore.CoilDiscretes { get { return Coils; } }
        IPointSource<bool> ISlaveDataStore.CoilInputs { get { return DiscreteInputs; } }
        IPointSource<ushort> ISlaveDataStore.HoldingRegisters { get { return HoldingRegisters; } }
        IPointSource<ushort> ISlaveDataStore.InputRegisters { get { return InputRegisters; } }
    }
}
