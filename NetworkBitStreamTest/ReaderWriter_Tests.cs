
using NetworkBitStream;
using System.Text;

namespace NetworkBitStreamTest
{
    [TestClass]
    public class ReaderWriter_Tests
    {
        [TestMethod]
        public void RandomTests()
        {
            var writer = new NetworkBitWriter();
            var test = this.GenerateTest();
            for (int i = 0; i < test.Count; i++)
            {
                var e = test[i];
                switch (e.type)
                {
                    case 0:
                        writer.WriteBool(e.value == 1);
                        break;
                    case 1:
                        writer.WriteByte((byte)e.value, e.bitCount);
                        break;
                    case 2:
                        writer.WriteShort((short)e.value, e.bitCount);
                        break;
                    case 3:
                        writer.WriteInt((int)e.value, e.bitCount);
                        break;
                    case 4:
                        writer.WriteLong(e.value, e.bitCount);
                        break;
                    case 5:
                        writer.WriteString(e.s);
                        break;
                }
            }
            var buffer = writer.ToArray();
            var reader = new NetworkBitReader(buffer);
            for (int i = 0; i < test.Count; i++)
            {
                var e = test[i];
                switch (e.type)
                {
                    case 0:
                        Assert.AreEqual(e.value == 1 ? true : false, reader.ReadBool());
                        break;
                    case 1:
                        Assert.AreEqual((byte)e.value, reader.ReadByte(e.bitCount));
                        break;
                    case 2:
                        Assert.AreEqual((short)e.value, reader.ReadShort(e.bitCount));
                        break;
                    case 3:
                        Assert.AreEqual((int)e.value, reader.ReadInt(e.bitCount));
                        break;
                    case 4:
                        Assert.AreEqual(e.value, reader.ReadLong(e.bitCount));
                        break;
                    case 5:
                        Assert.AreEqual(e.s, reader.ReadString());
                        break;
                }
            }

        }

        private List<Entry> GenerateTest()
        {
            var rnd = new Random();
            int count = rnd.Next(20000, 50000);
            var result = new List<Entry>(count);
            for (int i = 0; i < count; i++)
            {
                int type = rnd.Next(0, 6);
                Entry e = new Entry { type = type };
                switch (type)
                {
                    case 0:
                        bool boolValue = rnd.Next(0, 2) == 1;
                        e.value = boolValue ? 1 : 0;
                        e.bitCount = 1;
                        break;
                    case 1:
                        e.bitCount = rnd.Next(1, 9);
                        e.value = rnd.Next(0, 256);
                        e.value &= (1 << e.bitCount) - 1;
                        break;
                    case 2:
                        e.bitCount = rnd.Next(1, 17);
                        e.value = rnd.Next(0, short.MaxValue) & ((1 << e.bitCount) - 1);
                        break;
                    case 3:
                        e.bitCount = rnd.Next(1, 33);
                        e.value = rnd.Next(0, int.MaxValue) & ((1 << e.bitCount) - 1);
                        break;
                    case 4:
                        e.bitCount = rnd.Next(1, 65);
                        e.value = rnd.NextInt64(0, long.MaxValue) & ((1L << e.bitCount) - 1);
                        break;
                    case 5:
                        var bufferString = new byte[rnd.Next(1000)];
                        rnd.NextBytes(bufferString);
                        e.s = UTF8Encoding.UTF8.GetString(bufferString);
                        break;
                }
                result.Add(e);
            }
            return result;
        }

        private struct Entry
        {
            public int type;
            public long value;
            public int bitCount;
            public string s;
        }
    }
}
