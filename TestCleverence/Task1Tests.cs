using NUnit.Framework;

namespace TestCleverence.Tests
{
    [TestFixture]
    public class Task1Tests
    {
        [Test]
        public void Compress_BasicString_ReturnsCompressed()
        {
            string input = "aaabbcccdde";
            string expected = "a3b2c3d2e";
            string result = Task1.Compress(input);
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void Decompress_BasicString_ReturnsOriginal()
        {
            string input = "a3b2c3d2e";
            string expected = "aaabbcccdde";
            string result = Task1.Decompress(input);

            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase("aaabb", "a3b2")]
        [TestCase("zzzzzz", "z6")]
        [TestCase("abc", "abc")]
        [TestCase("aabbcc", "a2b2c2")]
        public void Compress_MultipleCases(string input, string expected)
        {
            string result = Task1.Compress(input);
            Assert.That(result, Is.EqualTo(expected));
        }
    }
}