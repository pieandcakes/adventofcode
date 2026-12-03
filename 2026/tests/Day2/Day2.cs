using System.Text;

namespace AdventTests.Day2
{
    //[TestClass]
    public class Day2
    {
        private static string ReadFile()
        {
            return FileHelpers.ReadFile("Day2\\input.txt")[0];
        }

        private const string path = "roygbv";

        [TestMethod]
        public void Part1()
        {
            var input = ReadFile();
            var totalSteps = CalcSteps(input);
            Assert.AreEqual(0, totalSteps, $"Actual steps is {totalSteps}");
        }

        [TestMethod]
        public void Part2()
        {
            var input = ReadFile();
            var totalSteps = CaculateDistanceSteps(input);
            Assert.AreEqual(0, totalSteps, $"Actual steps is {totalSteps}");
        }

        [TestMethod]
        [DataRow("obbvb", 16)]
        [DataRow("roygbv", 11)]
        [DataRow("vbgyor", 30)]
        [DataRow("vvvvvv", 35)]
        public void CaculateSteps(string path, int expectedSteps)
        {
            var totalSteps = CalcSteps(path);

            Assert.AreEqual(expectedSteps, totalSteps, $"Actual steps is {totalSteps}");
        }

        private static int CalcSteps(string walk)
        {
            int iterationCounter = 0;
            int pos = 1;
            int length = path.Length;
            foreach (char c in walk)
            {
                bool found = false;
                while (!found)
                {
                    char x = path[pos];
                    found = x == c;
                    pos++;
                    if (pos >= length)
                    {
                        pos = 0;
                        iterationCounter++;
                    }
                }
            }

            return pos - 1 + (iterationCounter * 6);
        }

        [TestMethod]
        [DataRow("rybryb", 32)]
        [DataRow("vrvbvg", 33)]
        [DataRow("groovyyoyo", 55)]
        [DataRow("roygbvroygbvroygbv", 103)]
        public void CalculateDistanceSteps(string path, int expectedSteps)
        {
            var actualSteps = CaculateDistanceSteps(path);

            Assert.AreEqual(expectedSteps, actualSteps, $"Actual steps are {actualSteps}");
        }

        private static int CaculateDistanceSteps(string path)
        {
            int pos = 0;
            int steps = 0;

            // Console.WriteLine("PATH: " + path);

            Dictionary<char, int> letterCounter = new Dictionary<char, int>(6);
            foreach (char c in path)
            {
                letterCounter[c] = letterCounter.GetValueOrDefault(c, 0) + 1;
            }

            int furthestPos = pos;

            while (letterCounter.Values.OrderByDescending(x => x).First() != 0)
            {
                if (letterCounter.ContainsKey(Day2.path[furthestPos]) && (letterCounter[Day2.path[furthestPos]] > 0))
                {
                    // Console.WriteLine($"LETTER: {Day2.path[furthestPos]}");
                    if(furthestPos > pos)
                    {
                        steps += (furthestPos - pos);
                    }
                    else
                    {
                        steps += Day2.path.Length - (pos - furthestPos);
                    }

                    // now iterate on as many of the current ones as we can at max steps.
                    steps += ((letterCounter[Day2.path[furthestPos]] - 1) * Day2.path.Length);

                    // zero out the tracker
                    letterCounter[Day2.path[furthestPos]] = 0;

                    // reset the the current pos
                    pos = furthestPos;
                }
                else
                {
                    // check the next furthest pos.
                    furthestPos = furthestPos.ReducePos();
                }
            }

            return steps;
        }
    }

    public static class Helpers
    {
        public static int ReducePos(this int curPos)
        {
            var movePos = curPos - 1;
            if (movePos < 0)
            {
                movePos = 5;
            }

            return movePos;
        }
    }
}
