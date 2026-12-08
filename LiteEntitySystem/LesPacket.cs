using System.Runtime.InteropServices;
using LiteEntitySystem.Internal;

namespace LiteEntitySystem
{
    public static class LesPacket
    {
        public const byte DiffSync = 1;
        public const byte DiffSyncLast = 4;

        // Tick sits after three bytes, aligned to the ushort. Read with this, not a guessed 3.
        public static readonly int DiffTickOffset = Marshal.OffsetOf(typeof(DiffPartHeader), "Tick").ToInt32();
    }
}
