using NetworkBitStream;

namespace NetworkBitStreamTest
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            var streamWriter = new NetworkBitWriter();
            streamWriter.Write(94, 3);
            streamWriter.Write(58, 4);
            var result = new byte[1] { 86 };
            CollectionAssert.AreEqual(streamWriter.GetBytes(), result);
        }

        [TestMethod]
        public void TestMethod2()
        {
            var streamWriter = new NetworkBitWriter();
            streamWriter.Write(145, 5);
            streamWriter.Write(247, 6);
            var result = new byte[2] { 241, 6 };
            //Print(streamWriter.GetBytes());
            CollectionAssert.AreEqual(streamWriter.GetBytes(), result);
        }

        [TestMethod]
        public void TestMethod3()
        {
            var streamWriter = new NetworkBitWriter();
            streamWriter.WriteInt(4_512_354);
            var result = new byte[4] { 98, 218, 68, 0 };
            Print(streamWriter.GetBytes());
            CollectionAssert.AreEqual(streamWriter.GetBytes(), result);
        }

        private void Print(byte[] data)
        {
            Console.Write($"{data.Length} {{ ");
            for (int i = 0; i < data.Length; i++)
            {
                Console.Write(data[i]);
                Console.Write(' ');
            }
            Console.Write('}');
        }
    }
}
