using System;
using System.IO;
using System.Text.RegularExpressions;

namespace TestCleverence
{
    internal class Task3
    {
        public static void ProcessLogFile(string inputFile, string outputFile, string problemsFile)
        {
            string[] lines = File.ReadAllLines(inputFile);

            using (StreamWriter outputWriter = new StreamWriter(outputFile))
            using (StreamWriter problemsWriter = new StreamWriter(problemsFile))
            {
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    LogEntry entry = ParseLogLine(line);

                    if (entry != null)
                    {
                        string formatted = entry.ToStandardFormat();
                        outputWriter.WriteLine(formatted);
                    }
                    else
                    {
                        problemsWriter.WriteLine(line);
                    }
                }
            }
        }

        private static LogEntry ParseLogLine(string line)
        {
            // Формат 1: 10.03.2025 15:14:49.523 INFORMATION Версия программы: '3.4.0.48729'
            var match1 = Regex.Match(line,
                @"^(\d{2})\.(\d{2})\.(\d{4})\s+(\d{2}:\d{2}:\d{2}\.\d+)\s+(\w+)\s+(.*)$");

            if (match1.Success)
            {
                return new LogEntry
                {
                    Date = $"{match1.Groups[1].Value}-{match1.Groups[2].Value}-{match1.Groups[3].Value}",
                    Time = match1.Groups[4].Value,
                    Level = NormalizeLevel(match1.Groups[5].Value),
                    Method = "DEFAULT",
                    Message = match1.Groups[6].Value.Trim()
                };
            }

            // Формат 2: 2025-03-10 15:14:51.5882| INFO|11|MobileComputer.GetDeviceId| Код устройства: '@MINDEO-M40-D-410244015546'
            var match2 = Regex.Match(line,
                @"^(\d{4})-(\d{2})-(\d{2})\s+(\d{2}:\d{2}:\d{2}\.\d+)\|\s*(\w+)\|\d+\|(.+?)\|\s*(.*)$");

            if (match2.Success)
            {
                return new LogEntry
                {
                    Date = $"{match2.Groups[3].Value}-{match2.Groups[2].Value}-{match2.Groups[1].Value}",
                    Time = match2.Groups[4].Value,
                    Level = NormalizeLevel(match2.Groups[5].Value),
                    Method = match2.Groups[6].Value.Trim(),
                    Message = match2.Groups[7].Value.Trim()
                };
            }

            return null;
        }

        private static string NormalizeLevel(string level)
        {
            return level.ToUpper() switch
            {
                "INFORMATION" => "INFO",
                "WARNING" => "WARN",
                "ERROR" => "ERROR",
                "DEBUG" => "DEBUG",
                _ => level
            };
        }

        private class LogEntry
        {
            public string Date { get; set; }
            public string Time { get; set; }
            public string Level { get; set; }
            public string Method { get; set; }
            public string Message { get; set; }

            public string ToStandardFormat()
            {
                return $"{Date}\t{Time}\t{Level}\t{Method}\t{Message}";
            }
        }
    }
}
