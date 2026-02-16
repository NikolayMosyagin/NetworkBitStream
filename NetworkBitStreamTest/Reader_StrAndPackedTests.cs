

using NetworkBitStream;
using System.Text;

namespace NetworkBitStreamTest
{
    [TestClass]
    public class Reader_StrAndPackedTests
    {
        [TestMethod]
        public void ReaderPackedUInt()
        {
            var buffer = new byte[2] { 0xfa, 0x01 };
            var reader = new NetworkBitReader(buffer);
            Assert.AreEqual(250u, reader.ReadUIntPacked());
        }

        [TestMethod]
        public void ReaderPackedUInt2()
        {
            var buffer = new byte[6] { 0x81, 0x7c, 0xd2, 0xe0, 0x91, 0x03};
            var reader = new NetworkBitReader(buffer);
            Assert.AreEqual(15873u, reader.ReadUIntPacked());
            Assert.AreEqual(6_582_354u, reader.ReadUIntPacked());
        }

        [TestMethod]
        public void ReaderString1()
        {
            string x = "asjfbnjfdcskdcmsfjsiogjskcmvn";
            Console.WriteLine(UTF8Encoding.UTF8.GetByteCount(x));
            var buffer = new byte[1] { 0x1d };
            Wirter_SimpleTests.Print(UTF8Encoding.UTF8.GetBytes(x));
            buffer = new byte[30];
            buffer[0] = 0x1d;
            UTF8Encoding.UTF8.GetBytes(x, 0, x.Length, buffer, 1);
            var reader = new NetworkBitReader(buffer);
            Assert.AreEqual(x, reader.ReadString());
            //var buffer = new byte[]
        }
    }
}
