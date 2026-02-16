using System.Text;

namespace NetworkBitStream
{
    public class NetworkBitReader
    {
        private byte[] _buffer;
        private int _bitHead;

        private static readonly byte[] Masks = { 0x00, 0x01, 0x03, 0x07, 0x0f, 0x1f, 0x3f, 0x7f, 0xff };

        public NetworkBitReader(byte[] bytes)
        {
            _buffer = bytes;
            _bitHead = 0;
        }

        private byte ReadInternal(int bitCount)
        {
            if (_bitHead + bitCount > _buffer.Length << 3)
            {
                throw new IndexOutOfRangeException();
            }

            int byteIndex = _bitHead >> 3;
            int bitNum = _bitHead & 7;

            ushort chunk = _buffer[byteIndex];
            if (byteIndex + 1 < _buffer.Length)
            {
                chunk |= (ushort)(_buffer[byteIndex + 1] << 8);
            }
            _bitHead += bitCount;
            return (byte)((chunk >> bitNum) & Masks[bitCount]);

            //int rest = 8 - bitNum;
            //byte value = (byte)(_buffer[byteIndex] >> bitNum);

            //if (rest >= bitCount)
            //{
            //    value &= (byte)((1 << bitCount) - 1);
            //}
            //else
            //{
            //    byte nValue = _buffer[byteIndex + 1];
            //    nValue &= (byte)((1 << (bitCount - rest)) - 1);
            //    value |= (byte)(nValue << rest); 
            //}
            //_bitHead += bitCount;
            //return value;
        }

        public long ReadLong()
        {
            long value = 0;
            int count = 0;
            while (count < 8)
            {
                long b = this.ReadInternal(8);
                b <<= 8 * count;
                value |= b;
                count++;
            }
            return value;
        }

        public long ReadLong(int bitCount = 64)
        {
            if (bitCount <= 0)
            {
                return 0L;
            }
            if (bitCount >= 64)
            {
                return this.ReadLong();
            }
            long value = 0;
            int count = 0;
            while (bitCount >= 8)
            {
                long b = this.ReadInternal(8);
                b <<= 8 * count;
                value |= b;
                bitCount -= 8;
                count++;
            }
            if (bitCount > 0)
            {
                long b = this.ReadInternal(bitCount);
                b <<= 8 * count;
                value |= b;
            }
            return value;
        }

        public int ReadInt()
        {
            int value = 0;
            int count = 0;
            while (count < 4)
            {
                value |= this.ReadInternal(8) << (8 * count);
                count++;
            }
            return value;
        }

        public int ReadInt(int bitCount = 32)
        {
            if (bitCount <= 0)
            {
                return 0;
            }

            if (bitCount >= 32)
            {
                return this.ReadInt();
            }

            int value = 0;
            int count = 0;
            while (bitCount >= 8)
            {
                value |= this.ReadInternal(8) << (8 * count);
                bitCount -= 8;
                count++;
            }

            if (bitCount > 0)
            {
                value |= this.ReadInternal(bitCount) << (8 * count);
            }
            return value;
        }

        public short ReadShort()
        {
            short value = 0;
            int count = 0;
            while (count < 2)
            {
                short b = this.ReadInternal(8);
                b <<= 8 * count;
                value |= b;
                count++;
            }
            return value;
        }

        public short ReadShort(int bitCount = 16)
        {
            if (bitCount <= 0)
            {
                return 0;
            }
            if (bitCount >= 16)
            {
                return this.ReadShort();
            }
            short value = 0;
            int count = 0;
            while (bitCount >= 8)
            {
                short b = this.ReadInternal(8);
                b <<= 8 * count;
                value |= b;
                count++;
                bitCount -= 8;
            }
            if (bitCount > 0)
            {
                short b = this.ReadInternal(bitCount);
                b <<= 8 * count;
                value |= b;
            }
            return value;
        }

        public byte ReadByte()
            => this.ReadInternal(8);

        public byte ReadByte(int bitCount = 8)
        {
            if (bitCount <= 0)
            {
                return 0;
            }
            if (bitCount >= 8)
            {
                return this.ReadInternal(8);
            }
            return this.ReadInternal(bitCount);
        }

        public bool ReadBool()
            => this.ReadInternal(1) == 1;

        public uint ReadUIntPacked()
        {
            uint value = 0;
            int count = 0;
            bool cont = false;
            do
            {
                uint v = this.ReadInternal(8);
                cont = ((v >> 7) & 1) == 1;
                v &= 0x7f;
                value |= v << (7 * count);
                count++;
            } while (cont);
            return value;
        }

        public string ReadString()
        {
            this.AlignToByte();
            uint length = this.ReadUIntPacked();
            if (length == 0)
            {
                return string.Empty;
            }
            string result = UTF8Encoding.UTF8.GetString(_buffer, _bitHead >> 3, (int)length);
            _bitHead += (int)length * 8;
            return result;
        }

        private void AlignToByte()
        {
            _bitHead = (_bitHead + 7) & ~7;
        }
    }
}
