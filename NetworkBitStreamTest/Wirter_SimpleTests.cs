using NetworkBitStream;
using System.Text;

namespace NetworkBitStreamTest
{
    [TestClass]
    public sealed class Wirter_SimpleTests
    {
        [TestMethod]
        public void WriteBool_TrueFalse()
        {
            var writer = new NetworkBitWriter();
            writer.WriteBool(true);
            writer.WriteBool(false);
            CollectionAssert.AreEqual(writer.ToArray(), new byte[] { 0b00000001 });
        }

        [TestMethod]
        public void WriteByte_FullByte()
        {
            var writer = new NetworkBitWriter();
            writer.WriteByte(0xAB);
            CollectionAssert.AreEqual(writer.ToArray(), new byte[] { 0xAB });
        }

        [TestMethod]
        public void WriteInt_FullInt()
        {
            var writer = new NetworkBitWriter();
            writer.WriteInt(0x12345678);
            CollectionAssert.AreEqual(writer.ToArray(), new byte[4] { 0x78, 0x56, 0x34, 0x12 });
        }

        [TestMethod]
        public void WriteShort_FullShort()
        {
            var writer = new NetworkBitWriter();
            writer.WriteShort(0x73B8);
            CollectionAssert.AreEqual(writer.ToArray(), new byte[2] { 0xB8, 0x73 });
        }

        [TestMethod]
        public void WriteInt_WithBitCount()
        {
            var writer = new NetworkBitWriter();
            writer.WriteInt(0b0000001000110010, 6);
            CollectionAssert.AreEqual(writer.ToArray(), new byte[1] { 0b00110010 });
        }

        [TestMethod]
        public void WriteInt_9Bits()
        {
            var writer = new NetworkBitWriter();
            writer.WriteInt(0b1_10101010, 9);
            CollectionAssert.AreEqual(writer.ToArray(), new byte[2] { 0b10101010, 0b00000001 });
        }

        [TestMethod]
        public void WriteMix()
        {
            var writer = new NetworkBitWriter();
            writer.WriteBool(true);
            writer.WriteInt(0b11000011, 2);
            writer.WriteBool(false);
            writer.WriteByte(0b10101010);
            CollectionAssert.AreEqual(writer.ToArray(), new byte[2] { 0b10100111, 0b00001010 });
        }

        [TestMethod]
        public void WriteLong_FullLong()
        {
            var writer = new NetworkBitWriter();
            writer.WriteLong(0x1122334455667788);
            CollectionAssert.AreEqual(writer.ToArray(), new byte[8] { 0x88, 0x77, 0x66, 0x55, 0x44, 0x33, 0x22, 0x11 });
        }

        [TestMethod]
        public void WriteBytes()
        {
            var writer = new NetworkBitWriter();
            writer.WriteByte(25);
            writer.WriteByte(40);
            writer.WriteByte(156);
            CollectionAssert.AreEqual(writer.ToArray(), new byte[3] { 25, 40, 156 });
        }

        [TestMethod]
        public void WriteInt_PartBit()
        {
            var writer = new NetworkBitWriter();
            writer.WriteInt(0xFFFFF, 20);
            CollectionAssert.AreEqual(writer.ToArray(), new byte[3] { 0xFF, 0xFF, 0x0F });
        }

        [TestMethod]
        public void WriteInt_NegativeOne()
        {
            var writer = new NetworkBitWriter();
            writer.WriteInt(-1);
            CollectionAssert.AreEqual(writer.ToArray(), new byte[4] { 0xFF, 0xFF, 0xFF, 0xFF });
        }

        [TestMethod]
        public void WriteInt_MinValue()
        {
            var writer = new NetworkBitWriter();
            writer.WriteInt(int.MinValue);
            Print(writer.ToArray());
            CollectionAssert.AreEqual(writer.ToArray(), new byte[4] { 0x00, 0x00, 0x00, 0x80 });
        }

        [TestMethod]
        public void WriteInt_NegativeNumber()
        {
            var writer = new NetworkBitWriter();
            int value = -123456789;
            writer.WriteInt(value);
            CollectionAssert.AreEqual(writer.ToArray(), BitConverter.GetBytes(value));
        }

        [TestMethod]
        public void WriteInt_NegativeWithBitCount()
        {
            var writer = new NetworkBitWriter();
            int value = -1;
            writer.WriteInt(value, 5);
            CollectionAssert.AreEqual(writer.ToArray(), new byte[1] { 0b00011111 });
        }

        [TestMethod]
        public void WriteInt_NegativeWith31Bits()
        {
            var writer = new NetworkBitWriter();
            int value = -1;
            writer.WriteInt(value, 31);
            CollectionAssert.AreEqual(writer.ToArray(), new byte[4] { 0xFF, 0xFF, 0xFF, 0x7F });
        }

        [TestMethod]
        public void TestMethod1()
        {
            var writer = new NetworkBitWriter();
            writer.WriteByte(94, 3);
            writer.WriteByte(58, 4);
            var result = new byte[1] { 86 };
            CollectionAssert.AreEqual(writer.ToArray(), result);
        }

        [TestMethod]
        public void TestMethod2()
        {
            var writer = new NetworkBitWriter();
            writer.WriteByte(145, 5);
            writer.WriteByte(247, 6);
            var result = new byte[2] { 241, 6 };
            CollectionAssert.AreEqual(writer.ToArray(), result);
        }

        [TestMethod]
        public void TestMethod3()
        {
            var writer = new NetworkBitWriter();
            writer.WriteInt(4_512_354);
            var result = new byte[4] { 98, 218, 68, 0 };
            Print(writer.ToArray());
            CollectionAssert.AreEqual(writer.ToArray(), result);
        }

        [TestMethod]
        public void WriteUInt_Packed1()
        {
            var writer = new NetworkBitWriter();
            writer.WritePackedUInt(345);
            CollectionAssert.AreEqual(new byte[2] { 0b11011001, 0b00000010 }, writer.ToArray());
        }

        [TestMethod]
        public void WriteUInt_Packed2()
        {
            var writer = new NetworkBitWriter();
            writer.WritePackedUInt(89);
            CollectionAssert.AreEqual(new byte[1] { 0b01011001 }, writer.ToArray());
        }

        [TestMethod]
        public void WriteString_SmallString()
        {
            var writer = new NetworkBitWriter();
            string value = "rqwsdkjkjbifofcdskf";
            writer.WriteString(value);
            var expected = new byte[20];
            expected[0] = 0x13;
            UTF8Encoding.UTF8.GetBytes(value, 0, value.Length, expected, 1);
            CollectionAssert.AreEqual(expected, writer.ToArray());
        }

        [TestMethod]
        public void WriteString_BigString()
        {
            const int size = 500;
            var chars = new char[size];
            var random = new Random();
            for (int i = 0; i < size; i++)
            {
                chars[i] = (char)random.Next((int)char.MaxValue);
            }
            var writer = new NetworkBitWriter();
            var value = new string(chars);
            writer.WriteString(value);
            int byteCount = UTF8Encoding.UTF8.GetByteCount(value);
            var l = new List<byte>();
            WritePackedUInt((uint)byteCount, l);
            var expected = new byte[l.Count + byteCount];
            l.CopyTo(expected, 0);
            UTF8Encoding.UTF8.GetBytes(value, 0, value.Length, expected, l.Count);
            CollectionAssert.AreEqual(expected, writer.ToArray());
        }
        

        public static void Print(byte[] data)
        {
            Console.Write($"{data.Length} {{ ");
            for (int i = 0; i < data.Length; i++)
            {
                Console.Write(data[i]);
                Console.Write(' ');
            }
            Console.Write('}');
        }

        internal static void WritePackedUInt(uint value, List<byte> buffer)
        {
            while (value >= 0x80)
            {
                buffer.Add((byte)(value | 0x80));
                value >>= 7;
            }
            buffer.Add((byte)value);
        }
    }
}
