using System;
using System.Collections.Generic;
using System.Text;

namespace AdventTests
{
    [TestClass]
    public class Day8
    {

        protected struct PasswordSettings
        {
            public string Seed;
            public long Start;
            public int Length;
        }

        internal string[] ReadFile()
        {
            // read the file
            return FileHelpers.ReadFile("Day8\\input.txt");
        }

        [TestMethod]
        public void Part1()
        {
            var fileInput = ReadFile();
            var settings = ParseInput(fileInput);

            string actual = CalculatePassword(settings);
            Assert.AreEqual("ftqkwftssqccqspt", actual, $"Answer is: {actual}");
        }

        [TestMethod]
        public void Part2()
        {
            var fileInput = ReadFile();
            var settings = ParseInput(fileInput);

            settings.Start += 100000000000000L;

            string actual = CalculatePassword2(settings);
            Assert.AreEqual("qspfwkfcqspkwtfc", actual, $"Answer is: {actual}");
        }

        [TestMethod]
        public void CalculateSomething()
        {
            var raw = @"Seed: abcde
Password start: 60
Password length: 8";

            var input = raw.Split(Environment.NewLine);
            var settings = ParseInput(input);

            string actual = CalculatePassword(settings);
            Assert.AreEqual("dceacbed", actual, $"Answer is: {actual}");

        }

        private string CalculatePassword(PasswordSettings settings)
        {
            var passwordString = new StringBuilder((int)settings.Start + settings.Length);
            passwordString.Append(settings.Seed);

            for (int i = 1; passwordString.Length < settings.Start + settings.Length; i++)
            {
                var nextValue = GetReverseValues(passwordString.ToString(), i);
                passwordString.Append(nextValue);
            }

            return passwordString.ToString().Substring((int)settings.Start - 1, settings.Length);
        }

        private string GetReverseValues(string input, int count)
        {
            var value = new StringBuilder(count);
            var index = count - 1;

            if (input.Length < index + count)
            {
                throw new InvalidOperationException();
            }

            for (int i = 0; i < count; i++)
            {
                value.Append(input[index + (count - 1) - i]);
            }

            return value.ToString();
        }

        private string CalculatePassword2(PasswordSettings settings)
        {
            var output = new StringBuilder(settings.Length);

            for (int i = 0; i < settings.Length; i++)
            {
                // calculate the index for the position it would be in the final seed
                long index = (settings.Start - 1) + i;

                // need to run down the index so we can get the right character from the starting Seed
                while (index >= settings.Seed.Length)
                {
                    // Starting position after the seed length
                    var indexAfterSeed = (ulong)(index - settings.Seed.Length);

                    // if the position = (n * (n - 1) / 2), then 
                    // given for a number n = 4, then we know 4 * (4-1) / 2 = 6. This means that for n of 4 we have started appending at character 6 after Seed
                    // and will be appending n characters (6/7/8/9) after Seed. Then if n=5, we know we start with the 10th position.
                    // To find the given n block for a position, we reverse the formula which becomes the below formula.
                    // 2p = n^2 - n, which means n = 1 + sqrt(1+8p)/2 where p is the index after the seed.
                    var n = (ulong)((1 + Math.Sqrt(1 + 8.0 * indexAfterSeed)) / 2);

                    // Because the above formula is a float, we need to get the actual n integer value to calculate where the position actually is as it could be a fractional
                    // n and we need the final integer n to calculate the position.
                    // now get the start of the block position for a given n
                    ulong startIndex = (ulong)n * (n - 1) / 2;

                    // work backwards to find the lowest starting index
                    while (startIndex > indexAfterSeed)
                    {
                        n--;
                        startIndex -= n;
                    }

                    // in case we're at a fractional n boundary and need to get the following block to complete our length check.
                    while (startIndex + n <= indexAfterSeed)
                    {
                        startIndex += n;
                        n++;
                    }

                    ulong offset = indexAfterSeed - (ulong)startIndex;
                    index = (long)(2 * n - 2 - offset);
                }

                output.Append(settings.Seed[(int)index]);
            }

            return output.ToString();
        }

        private PasswordSettings ParseInput(string[] input)
        {
            var settings = new PasswordSettings();
            // Seed: abcde
            // Password start: 60
            // Password length: 8
            foreach (var line in input)
            {
                var split = line.Split(':');
                if (split[0].Equals("Seed", StringComparison.OrdinalIgnoreCase))
                {
                    settings.Seed = split[1].Trim();
                }
                else if (split[0].Equals("Password start", StringComparison.OrdinalIgnoreCase))
                {
                    settings.Start = int.Parse(split[1].Trim());
                }
                else if (split[0].Equals("Password length", StringComparison.OrdinalIgnoreCase))
                {
                    settings.Length = int.Parse(split[1].Trim());
                }
                else
                {
                    throw new Exception($"Unknown input line: {line}");
                }
            }

            return settings;
        }
    }
}
