using NUnit.Framework;
using System.Threading.Tasks;

namespace TestCleverence.Tests
{
    [TestFixture]
    public class Task2Tests
    {
        [SetUp]
        public void Setup()
        {
            Task2.Reset();
        }

        [Test]
        public void GetCount_InitialValue_ReturnsZero()
        {
            int result = Task2.GetCount();
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void AddToCount_SingleThread_AddsCorrectly()
        {
            Task2.AddToCount(5);
            Task2.AddToCount(3);
            int result = Task2.GetCount();
            Assert.That(result, Is.EqualTo(8));
        }

        [Test]
        public void AddToCount_NegativeValue_DecreasesCount()
        {
            Task2.AddToCount(10);
            Task2.AddToCount(-3);
            int result = Task2.GetCount();
            Assert.That(result, Is.EqualTo(7));
        }

        [Test]
        public void ConcurrentWrites_AreSequential()
        {
            var tasks = new Task[5];
            int expectedSum = 0;

            for (int i = 0; i < 5; i++)
            {
                int value = i + 1;
                expectedSum += value;
                tasks[i] = Task.Run(() => Task2.AddToCount(value));
            }

            Task.WaitAll(tasks);
            int result = Task2.GetCount();

            Assert.That(result, Is.EqualTo(expectedSum));
        }
    }
}