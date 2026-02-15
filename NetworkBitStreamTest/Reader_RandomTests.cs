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
    }
}
