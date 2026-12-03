using System;
using System.Collections.Generic;
using System.Text;

namespace AdventTests
{
    [TestClass]
    public class DayTemplate
    {
        internal string[] ReadFile()
        {
            // read the file
            return FileHelpers.ReadFile("DayTemplate\\input.txt");
        }

        [TestMethod]
        public void Part1()
        {
            var fileInput = ReadFile();
        }

        [TestMethod]
        public void Part2()
        {
            var fileInput = ReadFile();
        }

        [TestMethod]
        [DataRow("input", 0)]
        public void CalculateSomething(string input, int expectedAnswer)
        {

            int actual = 0;
            Assert.AreEqual(expectedAnswer, actual, $"Answer is: {actual}");

        }
    }
}
