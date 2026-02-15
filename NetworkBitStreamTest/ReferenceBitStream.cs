

using System;

namespace NetworkBitStreamTest
{
    internal class ReferenceBitStream
    {
        private List<byte> _bytes;
        private int _bitHead;
        internal ReferenceBitStream()
        {
            _bytes = new List<byte>();
        }

        public byte[] ToArray()
            => _bytes.ToArray();

        private void WriteBit(bool value)
        {
            int byteIndex = _bitHead >> 3;
            if (byteIndex == _bytes.Count)
            {
                _bytes.Add(0);
            }
            if (value)
            {
                int bitIndex = _bitHead & 7;
                _bytes[byteIndex] |= (byte)(1 << bitIndex);
            }
            _bitHead++;
        }

        public void WriteInt(int value, int bitCount = 32)
        {
            if (bitCount <= 0)
            {
                return;
            }

            if (bitCount > 32)
            {
                bitCount = 32;
            }

            for (int i = 0; i < bitCount; i++)
            {
                this.WriteBit(((value >> i) & 1) == 1);
            }
        }

        public void WriteBool(bool value)
        {
            this.WriteBit(value);
        }

        public void WriteByte(byte value, int bitCount = 8)
        {
            if (bitCount <= 0)
            {
                return;
            }

            if (bitCount > 8)
            {
                bitCount = 8;
            }

            for (int i = 0; i < bitCount; i++)
            {
                this.WriteBit(((value >> i) & 1) == 1);
            }
        }

        public void WriteLong(long value, int bitCount = 64)
        {
            if (bitCount <= 0)
            {
                return;
            }
            if (bitCount > 64)
            {
                bitCount = 64;
            }
            for (int i = 0; i < bitCount; i++)
            {
                this.WriteBit(((value >> i) & 1) == 1);
            }
        }

        public void WriteShort(short value, int bitCount = 16)
        {
            if (bitCount <= 0)
            {
                return;
            }
            if (bitCount > 16)
            {
                bitCount = 16;
            }
            for (int i = 0; i < bitCount; i++)
            {
                this.WriteBit(((value >> i) & 1) == 1);
            }
        }

    }
}
