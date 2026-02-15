namespace NetworkBitStream
{
    public class NetworkBitWriter
    {
        private const int InitialBufferSize = 128;
        private byte[] _buffer;
        private int _bitHead;
        private int _bitCapacity;

        public NetworkBitWriter()
        {
            _bitCapacity = InitialBufferSize;
            _buffer = new byte[InitialBufferSize];
            _bitHead = 0;
        }

        public byte[] ToArray()
        {
            int size = (_bitHead + 0x7) >> 0x3;
            var result = new byte[size];
            Array.Copy(_buffer, result, size);
            return result;
        }

        public void WriteLong(long value)
        {
            int count = 8;
            do
            {
                this.WriteInternal((byte)value, 8);
                value >>= 0x8;
            } while (--count > 0);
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
            while (bitCount >= 8)
            {
                this.WriteInternal((byte)value, 8);
                bitCount -= 8;
                value >>= 0x8;
            }

            if (bitCount > 0)
            {
                this.WritePartByte((byte)value, bitCount);
            }
        }

        public void WriteInt(int value)
        {
            int count = 4;
            do
            {
                this.WriteInternal((byte)value, 8);
                value >>= 0x8;
            } while (--count > 0);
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

            while (bitCount >= 8)
            {
                this.WriteInternal((byte)value, 8);
                bitCount -= 8;
                value >>= 0x8;
            }

            if (bitCount > 0)
            {
                this.WritePartByte((byte)value, bitCount);
            }
        }
        public void WriteShort(short value)
        {
            int count = 2;
            do
            {
                this.WriteInternal((byte)value, 8);
                value >>= 0x8;
            } while (--count > 0);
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

            while (bitCount >= 8)
            {
                this.WriteInternal((byte)value, 8);
                bitCount -= 8;
                value >>= 0x8;
            }

            if (bitCount > 0)
            {
                this.WritePartByte((byte)value, bitCount);
            }
        }

        public void WriteBool(bool value)
        {
            this.WriteInternal((byte)(value ? 1 : 0), 1);
        }


        public void WriteByte(byte value, int bitCount = 8)
        {
            if (bitCount <= 0)
            {
                return;
            }
            if (bitCount >= 8)
            {
                this.WriteInternal(value, 8);
                return;
            }

            value &= (byte)((1 << bitCount) - 1);
            this.WriteInternal(value, (byte)bitCount);
        }

        public void WriteByte(byte value)
        {
            this.WriteInternal(value, 8);
        }

        private void WritePartByte(byte value, int bitCount)
        {
            value &= (byte)((1 << bitCount) - 1);
            this.WriteInternal(value, (byte)bitCount);
        }
        private void WriteInternal(byte b, byte bitCount)
        {
            int nextBitHead = _bitHead + bitCount;
            if (nextBitHead > _bitCapacity)
            {
                this.Rebuild(2 * _bitCapacity);
            }

            int byteIndex = _bitHead >> 0x3;
            int bitNum = _bitHead & 0x7;

            byte rest = (byte)(8 - bitNum);
            _buffer[byteIndex] |= (byte)(b << bitNum);
            if (rest < bitCount)
            {
                _buffer[byteIndex + 1] = (byte)(b >> rest);
            }
            _bitHead = nextBitHead;
        }

        private void Rebuild(int nBitCapacity)
        {
            int nSize = (nBitCapacity + 0x7) >> 0x3;
            var nBuffer = new byte[nSize];
            Array.Copy(_buffer, nBuffer, (_bitHead + 0x7) >> 0x3);
            _buffer = nBuffer;
            _bitCapacity = nBitCapacity;
        }
    }
}
