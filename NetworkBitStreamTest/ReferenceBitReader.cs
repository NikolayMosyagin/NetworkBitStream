namespace NetworkBitStreamTest
{
    internal class ReferenceBitReader
    {
        private byte[] _buffer;
        private int _bitHead;

        internal ReferenceBitReader(byte[] buffer)
        {
            _buffer = buffer;
            _bitHead = 0;
        }

        public long ReadLong(int bitCount = 64)
        {
            long value = 0;
            for (int i = 0; i < bitCount; i++)
            {
                int byteIndex = _bitHead / 8;
                int bitNum = _bitHead % 8;
                if (((_buffer[byteIndex] >> bitNum) & 1) == 1)
                {
                    value |= 1L << bitNum;
                }
                _bitHead++;
            }
            return value;
        }

        public int ReadInt(int bitCount = 32)
        {
            int value = 0;
            for (int i = 0; i < bitCount; i++)
            {
                int byteIndex = _bitHead / 8;
                int bitNum = _bitHead % 8;
                if (((_buffer[byteIndex] >> bitNum) & 1) == 1)
                {
                    value |= 1 << i;
                }
                _bitHead++;
            }
            return value;
        }

        public short ReadShort(int bitCount = 16)
        {
            short value = 0;
            for (int i = 0; i < bitCount; i++)
            {
                int byteIndex = _bitHead / 8;
                int bitNum = _bitHead % 8;
                if (((_buffer[byteIndex] >> bitNum) & 1) == 1)
                {
                    value |= (short)(1 << i);
                }
                _bitHead++;
            }
            return value;
        }

        public byte ReadByte(int bitCount = 8)
        {
            byte value = 0;
            for (int i = 0; i < bitCount; i++)
            {
                int byteIndex = _bitHead / 8;
                int bitNum = _bitHead % 8;
                if (((_buffer[byteIndex] >> bitNum) & 1) == 1)
                {
                    value |= (byte)(1 << i);
                }
                _bitHead++;
            }
            return value;
        }

        public bool ReadBool()
        {
            int byteIndex = _bitHead / 8;
            int bitNum = _bitHead % 8;
            _bitHead++;
            return ((_buffer[byteIndex] >> bitNum) & 1) == 1;
        }
    }
}
