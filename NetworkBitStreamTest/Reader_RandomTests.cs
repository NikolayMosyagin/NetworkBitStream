using NetworkBitStream;
using System;
using System.Collections.Generic;
namespace NetworkBitStreamTest
{
    [TestClass]
    public class Reader_RandomTests
    {
        [TestMethod]
        public void Reader_TestReferenceReader()
        {
            var buffer = new byte[4] { 0xf0, 0xff, 0xff, 0x0f };
            var reader = new ReferenceBitReader(buffer);
            Assert.AreEqual(268_435_440, reader.ReadInt());
        }
        [TestMethod]
        public void Reader_OnlyFullInt()
        {
            var rnd = new Random();
            int count = rnd.Next(10000, 20000);
            var buffer = new byte[count];
            for (int i = 0; i < count; i++)
            {
                buffer[i] = (byte)rnd.Next(0, 256);
            }
            var rReader = new ReferenceBitReader(buffer);
            var reader = new NetworkBitReader(buffer);
            int iCount = count / 4;
            var expected = new int[iCount];
            var actual = new int[iCount];
            for (int i = 0; i < iCount; i++)
            {
                expected[i] = rReader.ReadInt();
            }
            for (int i = 0; i < iCount; i++)
            {
                actual[i] = reader.ReadInt();
            }
            CollectionAssert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Reader_FullRandom()
        {
            var rnd = new Random();
            int count = rnd.Next(100000, 200000);
            var buffer = new byte[count];
            for (int i = 0; i < count; i++)
            {
                buffer[i] = (byte)rnd.Next(0, 256);
            }
            var rReader = new ReferenceBitReader(buffer);
            var reader = new NetworkBitReader(buffer);
            int totalBitCount = count * 8;
            int curBitCount = 0;
            while (curBitCount < totalBitCount)
            {
                int type = rnd.Next(0, 5);
                int bitCount = 0;
                switch (type)
                {
                    case 0:
                        bitCount = 1;
                        if (curBitCount + bitCount > totalBitCount)
                        {
                            break;
                        }
                        bool boolV1 = rReader.ReadBool();
                        bool boolV2 = reader.ReadBool();;
                        Assert.AreEqual(boolV1, boolV2);
                        break;
                    case 1:
                        bitCount = rnd.Next(1, 9);
                        if (curBitCount + bitCount > totalBitCount)
                        {
                            break;
                        }

                        byte byteV1 = rReader.ReadByte(bitCount);
                        byte byteV2 = reader.ReadByte(bitCount);
                        Assert.AreEqual(byteV1, byteV2);
                        break;
                    case 2:
                        bitCount = rnd.Next(1, 17);
                        if (curBitCount + bitCount > totalBitCount)
                        {
                            break;
                        }
                        short shortV1 = rReader.ReadShort(bitCount);
                        short shortV2 = reader.ReadShort(bitCount);
                        Assert.AreEqual(shortV1, shortV2);
                        break;
                    case 3:
                        bitCount = rnd.Next(1, 33);
                        if (curBitCount + bitCount > totalBitCount)
                        {
                            break;
                        }
                        int intV1 = rReader.ReadInt(bitCount);
                        int intV2 = reader.ReadInt(bitCount);
                        Assert.AreEqual(intV1, intV2);
                        break;
                    case 4:
                        bitCount = rnd.Next(1, 65);
                        if (curBitCount + bitCount > totalBitCount)
                        {
                            break;
                        }
                        long longV1 = rReader.ReadLong(bitCount);
                        long longV2 = reader.ReadLong(bitCount);
                        Assert.AreEqual(longV1, longV2);
                        break;
                }
                curBitCount += bitCount;
            }
        }
    }
}
