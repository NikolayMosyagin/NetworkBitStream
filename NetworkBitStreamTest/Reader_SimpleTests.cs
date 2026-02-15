using NetworkBitStream;

namespace NetworkBitStreamTest
{
    [TestClass]
    public class Reader_SimpleTests
    {
        [TestMethod]
        public void ReaderInt_FullInt()
        {
            // 456723
            var bytes = new byte[4] { 0x13, 0xf8, 0x06, 0x00 };
            var reader = new NetworkBitReader(bytes);
            Assert.AreEqual(456723, reader.ReadInt());
        }

        [TestMethod]
        public void ReaderInt_NegativeInt()
        {
            var bytes = new byte[4] { 0xb8, 0xfd, 0xff, 0xff };
            var reader = new NetworkBitReader(bytes);
            Assert.AreEqual(-584, reader.ReadInt());
        }

        [TestMethod]
        public void ReaderInt_PartInt()
        {
            var bytes = new byte[2] { 0xfb, 0x51 };
            var reader = new NetworkBitReader(bytes);
            Assert.AreEqual(507, reader.ReadInt(10));
            Assert.AreEqual(20, reader.ReadInt(6));
        }
    }
}
