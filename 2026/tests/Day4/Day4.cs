using System;
using System.Collections.Generic;
using System.Text;

namespace AdventTests.Day4
{
    //[TestClass]
    public class Day4
    {
        internal string[] ReadFile()
        {
            // read the file
            return FileHelpers.ReadFile("Day4\\input.txt");
        }

        [TestMethod]
        public void Part1()
        {
            var fileInput = ReadFile();
            int instructionCount = 0;
            foreach(var line in fileInput)
            {
                instructionCount += CalculateInstructions(line);
            }

            Assert.AreEqual(8144, instructionCount, "Answer is : " + instructionCount);
        }

        [TestMethod]
        public void Part2()
        {
            var fileInput = ReadFile();
            string instruction = string.Concat(fileInput);
            int instructionCount = CalculateInstructions(instruction);

            Assert.AreEqual(8144, instructionCount, "Answer is : " + instructionCount);
        }

        [TestMethod]
        [DataRow("rgbrgbrgbr", 3)]
        [DataRow("?rv", 2)]
        [DataRow("o??v???y", 5)]
        [DataRow("??bg?v??", 4)]
        [DataRow("??b?????", 1)]
        [DataRow("???", 1)]
        [DataRow("r?v", 3)]
        public void CalculateInstructions(string input, int expectedAnswer)
        {
            int actual = CalculateInstructions(input);
            Assert.AreEqual(expectedAnswer, actual, $"Answer is: {actual}");
        }

        private int CalculateInstructions(string input)
        {
            int length = input.Length;

            // Try each candidate instrLength from shortest to longest; the first valid instrLength is minimal.
            for (int instrLength = 1; instrLength < length; instrLength++)
            {
                bool isValid = true;

                // Every index sharing the same remainder (mod instrLength) is printed by the same instruction,
                // so all known (non-'?') colors in a residue class must match.
                for (int offset = 0; offset < instrLength; offset++)
                {
                    char expectedColor = '?';

                    for (int index = offset; index < length; index += instrLength)
                    {
                        char currentColor = input[index];
                        if (currentColor == '?')
                        {
                            continue;
                        }

                        if (expectedColor == '?')
                        {
                            expectedColor = currentColor;
                        }
                        else if (currentColor != expectedColor)
                        {
                            // Conflicting known colors in this residue class rule out this instrLength.
                            isValid = false;
                            break;
                        }
                    }

                    if (!isValid)
                    {
                        break;
                    }
                }

                if (isValid)
                {
                    return instrLength;
                }
            }

            // A instrLength equal to the barcode length always works since each position gets its own instruction.
            return length;
        }
    }
}
