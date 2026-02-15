using NetworkBitStream;

namespace NetworkBitStreamTest
{
    [TestClass]
    public sealed class Writer_RandomTests
    {
        [TestMethod]
        public void SimpleTest()
        {
            var writer = new ReferenceBitWriter();
            writer.WriteInt(-1);
            Wirter_SimpleTests.Print(writer.ToArray());
            CollectionAssert.AreEqual(new byte[4] { 0xFF, 0xFF, 0xFF, 0xFF }, writer.ToArray());
        }

        [TestMethod]
        public void RandomTest_OnlyInt()
        {
            var refWriter = new ReferenceBitWriter();
            var writer = new NetworkBitWriter();
            var random = new Random();
            int count = random.Next(100, 200);
            for (int i = 0; i < count; i++)
            {
                int value = random.Next(int.MinValue, int.MaxValue);
                int bitCount = random.Next(1, 33);
                refWriter.WriteInt(value, bitCount);
                if (bitCount == 32)
                {
                    writer.WriteInt(value);
                }
                else
                {
                    writer.WriteInt(value, bitCount);
                }
            }
            CollectionAssert.AreEqual(refWriter.ToArray(), writer.ToArray());
        }

        [TestMethod]
        public void RandomTest_MixInteger()
        {
            var refWriter = new ReferenceBitWriter();
            var writer = new NetworkBitWriter();
            var random = new Random();
            int count = random.Next(10000, 20000);
            for (int i = 0; i < count; i++)
            {
                int type = random.Next(0, 5);
                int bitCount;
                switch (type)
                {
                    case 0:
                        bool valueBool = random.Next(2) == 1;
                        refWriter.WriteBool(valueBool);
                        writer.WriteBool(valueBool);
                        break;
                    case 1:
                        byte valueByte = (byte)random.Next(256);
                        bitCount = random.Next(1, 9);
                        refWriter.WriteByte(valueByte, bitCount);
                        if (bitCount == 8)
                            writer.WriteByte(valueByte);
                        else
                            writer.WriteByte(valueByte, bitCount);
                        break;
                    case 2:
                        short valueShort = (short)random.Next(short.MinValue, short.MaxValue);
                        bitCount = random.Next(1, 17);
                        refWriter.WriteShort(valueShort, bitCount);
                        if (bitCount == 16)
                            writer.WriteShort(valueShort);
                        else
                            writer.WriteShort(valueShort, bitCount);
                        break;
                    case 3:
                        int valueInt = random.Next(int.MinValue, int.MaxValue);
                        bitCount = random.Next(1, 33);
                        refWriter.WriteInt(valueInt, bitCount);
                        if (bitCount == 32)
                            writer.WriteInt(valueInt);
                        else
                            writer.WriteInt(valueInt, bitCount);
                        break;
                    case 4:
                        long valueLong = random.NextInt64(long.MinValue, long.MaxValue);
                        bitCount = random.Next(1, 65);
                        refWriter.WriteLong(valueLong, bitCount);
                        if (bitCount == 64)
                            writer.WriteLong(valueLong);
                        else
                            writer.WriteLong(valueLong, bitCount);
                        break;
                }

            }
            CollectionAssert.AreEqual(refWriter.ToArray(), writer.ToArray());
        }


    }
}
