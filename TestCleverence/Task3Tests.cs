using NUnit.Framework;
using System.IO;

namespace TestCleverence.Tests
{
    [TestFixture]
    public class Task3Tests
    {
        private string _inputFile;
        private string _outputFile;
        private string _problemsFile;

        [SetUp]
        public void Setup()
        {
            _inputFile = Path.GetTempFileName();
            _outputFile = Path.GetTempFileName();
            _problemsFile = Path.GetTempFileName();
        }

        [TearDown]
        public void Teardown()
        {
            if (File.Exists(_inputFile)) File.Delete(_inputFile);
            if (File.Exists(_outputFile)) File.Delete(_outputFile);
            if (File.Exists(_problemsFile)) File.Delete(_problemsFile);
        }

        [Test]
        public void ProcessLogFile_Format1_ConvertsCorrectly()
        {
            string logLine = "10.03.2025 15:14:49.523 INFORMATION Версия программы: '3.4.0.48729'";
            File.WriteAllText(_inputFile, logLine);

            Task3.ProcessLogFile(_inputFile, _outputFile, _problemsFile);

            string output = File.ReadAllText(_outputFile).Trim();
            string expected = "10-03-2025\t15:14:49.523\tINFO\tDEFAULT\tВерсия программы: '3.4.0.48729'";

            Assert.That(output, Is.EqualTo(expected));
        }

        [Test]
        public void ProcessLogFile_Format2_ConvertsCorrectly()
        {
            string logLine = "2025-03-10 15:14:51.5882| INFO|11|MobileComputer.GetDeviceId| Код устройства: '@MINDEO-M40-D-410244015546'";
            File.WriteAllText(_inputFile, logLine);

            Task3.ProcessLogFile(_inputFile, _outputFile, _problemsFile);

            string output = File.ReadAllText(_outputFile).Trim();
            string expected = "10-03-2025\t15:14:51.5882\tINFO\tMobileComputer.GetDeviceId\tКод устройства: '@MINDEO-M40-D-410244015546'";

            Assert.That(output, Is.EqualTo(expected));
        }

        [Test]
        public void ProcessLogFile_InvalidLine_GoesToProblemsFile()
        {
            string logLine = "This is invalid log entry";
            File.WriteAllText(_inputFile, logLine);

            Task3.ProcessLogFile(_inputFile, _outputFile, _problemsFile);

            string output = File.ReadAllText(_outputFile).Trim();
            string problems = File.ReadAllText(_problemsFile).Trim();

            Assert.That(output, Is.Empty);
            Assert.That(problems, Is.EqualTo(logLine));
        }

        [Test]
        public void ProcessLogFile_WarningLevel_ConvertsToWARN()
        {
            string logLine = "2025-03-10 15:14:51.5882| WARNING|5|SomeMethod| Предупреждение";
            File.WriteAllText(_inputFile, logLine);

            Task3.ProcessLogFile(_inputFile, _outputFile, _problemsFile);

            string output = File.ReadAllText(_outputFile).Trim();

            Assert.That(output, Does.Contain("WARN"));
        }

        [Test]
        public void ProcessLogFile_EmptyLines_Skipped()
        {
            string[] lines = {
                "10.03.2025 15:14:49.523 INFORMATION Тест",
                "",
                "   ",
                "2025-03-10 15:14:51.5882| INFO|11|Method| Тест"
            };
            File.WriteAllLines(_inputFile, lines);

            Task3.ProcessLogFile(_inputFile, _outputFile, _problemsFile);

            string[] outputLines = File.ReadAllLines(_outputFile);

            Assert.That(outputLines.Length, Is.EqualTo(2));
        }
    }
}