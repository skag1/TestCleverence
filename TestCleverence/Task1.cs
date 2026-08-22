using System;
using System.Text;

namespace TestCleverence
{
    public static class Task1
    {
        public static string Compress(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            StringBuilder compressed = new StringBuilder();
            int count = 1;

            for (int i = 1; i <= input.Length; i++)
            {
                if (i == input.Length || input[i] != input[i - 1])
                {
                    compressed.Append(input[i - 1]);
                    if (count > 1) compressed.Append(count);
                    count = 1;
                }
                else count++;
            }

            return compressed.ToString();
        }

        public static string Decompress(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            StringBuilder decompressed = new StringBuilder();

            for (int i = 0; i < input.Length; i++)
            {
                char currentChar = input[i];

                if (i + 1 < input.Length && char.IsDigit(input[i + 1]))
                {
                    int count = 0;
                    while (i + 1 < input.Length && char.IsDigit(input[i + 1]))
                    {
                        count = count * 10 + (input[i + 1] - '0');
                        i++;
                    }

                    for (int j = 0; j < count; j++)
                    {
                        decompressed.Append(currentChar);
                    }
                }
                else
                {
                    decompressed.Append(currentChar);
                }
            }

            return decompressed.ToString();
        }
    }
}
