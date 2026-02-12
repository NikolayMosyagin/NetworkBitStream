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

        public byte[] GetBytes()
        {
            int size = (_bitHead + 0x7) >> 0x3;
            var result = new byte[size];
            Array.Copy(_buffer, result, size);
            return result;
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

        public void WriteInt(int value)
        {
            int count = 4;
            do
            {
                this.Write((byte)value, 8);
                value >>= 0x8;
            } while (--count > 0);
        }

        public void Write(byte value, int bitCount)
        {
            if (bitCount < 8)
            {
                value &= (byte)((1 << bitCount) - 1);
            }
            this.WriteInternal(value, (byte)Math.Min(8, bitCount));
        }

        private void Rebuild(int nBitCapacity)
        {
            int nSize = (nBitCapacity + 0x7) >> 0x3;
            var nBuffer = new byte[nSize];
            Array.Copy(_buffer, nBuffer, (_bitHead + 0x7) >> 0x3);
        }

    }
}
