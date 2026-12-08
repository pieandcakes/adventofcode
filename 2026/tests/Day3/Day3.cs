using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventTests.Day3
{
    public abstract class Day3
    {
        private const char Tree = '#';

        internal string[] ReadFile()
        {
            return FileHelpers.ReadFile("Day3\\input.txt");
        }

        internal abstract void CalcSquares(string[] map, int expectedAnswer);

        protected bool IsTree(string[] map, int x, int y)
        {
            if (y < 0 || x < 0 || y >= map.Length || x >= map[y].Length)
                return false;

            return (map[y])[x] == Tree;
        }

        protected bool IsRegSquare(string[] map, int x, int y, int distance)
        {
            try
            {
                if (IsTree(map, x, y) && IsTree(map, x + distance, y) && IsTree(map, x, y + distance) && IsTree(map, x + distance, y + distance))
                {
                    return true;
                }
            }
            catch
            {
            }

            return false;
        }
    }

    //[TestClass]
    public class Day3Part1 : Day3
    {
        [TestMethod]
        public void Test()
        {
            var map = ReadFile();
            CalcSquares(map, 267);
        }

        [TestMethod]
        public void OneSquareA()
        {
            string raw = @"#...#
.....
.....
.....
#...#";
            string[] map = raw.Split(Environment.NewLine);
            CalcSquares(map, 1);
        }

        [TestMethod]
        public void OneSquareD()
        {
            string raw = @"#.###
.##.#
##.##
.#.#.
.##.#";

            string[] map = raw.Split(Environment.NewLine);
            CalcSquares(map, 1);
        }

        [TestMethod]
        public void ThirtySquares()
        {
            string raw = @"#####
#####
#####
#####
#####";
            string[] map = raw.Split(Environment.NewLine);
            CalcSquares(map, 30);
        }

        [TestMethod]
        public void FiveSquares()
        {
            string raw = @"#.#.#
.....
#.#.#
.....
#.#.#";
            string[] map = raw.Split(Environment.NewLine);
            CalcSquares(map, 5);
        }

        internal override void CalcSquares(string[] map, int expectedAnswer)
        {
            int squares = 0;
            for (int i = 0; i < map.Length - 1; i++)
            {
                int rowLength = (map[i]).Length;
                for (int j = 0; j < rowLength - 1; j++)
                {
                    for (int distance = 1; distance + j < rowLength; distance++)
                    {
                        if (IsRegSquare(map, j, i, distance))
                        {
                            squares++;
                        }
                    }
                }
            }
            int actual = squares;
            Assert.AreEqual(expectedAnswer, actual, $"Answer is: {actual}");

        }
    }

    //[TestClass]
    public class Day3Part2 : Day3
    {
        [TestMethod]
        public void Test()
        {
            var map = ReadFile();
            CalcSquares(map, 893);
        }

        [TestMethod]
        public void OneSquareA()
        {
            var raw = @"#...#
.....
.....
.....
#...#";
            string[] map = raw.Split(Environment.NewLine);
            CalcSquares(map, 1);
        }

        [TestMethod]
        public void OneSquareB()
        {
            var raw = @".#...
....#
.....
#....
...#";

            string[] map = raw.Split(Environment.NewLine);
            CalcSquares(map, 1);
        }

        [TestMethod]
        public void OneSquareC()
        {
            var raw = @"..#..
.....
#...#
.....
..#..";
            string[] map = raw.Split(Environment.NewLine);
            CalcSquares(map, 1);
        }

        [TestMethod]
        public void OneSquareD()
        {
            var raw = @"....#..
.......
#......
.......
......#
.......
..#....";
            string[] map = raw.Split(Environment.NewLine);
            CalcSquares(map, 1);
        }

        [TestMethod]
        public void FiveSquares()
        {
            string raw = @"#.###
.##.#
##.##
.#.#.
.##.#";
            string[] map = raw.Split(Environment.NewLine);
            CalcSquares(map, 5);
        }


        [TestMethod]
        public void AllSquares()
        {
            string raw = @"#######
#######
#######
#######
#######
#######
#######";
            string[] map = raw.Split(Environment.NewLine);
            CalcSquares(map, 196);
        }

        internal override void CalcSquares(string[] map, int expectedAnswer)
        {
            int regSquares = 0;
            int rotSquares = 0;
            for (int y = 0; y < map.Length - 1; y++)
            {
                int rowLength = (map[y]).Length;
                for (int x = 0; x < rowLength - 1; x++)
                {
                    //traditional calculation
                    for (int distance = 1; distance + x < rowLength && distance + y < map.Length; distance++)
                    {
                        if (IsRegSquare(map, x, y, distance))
                        {
                            regSquares++;
                        }
                    }

                    // rotated calculation
                    for (int dx = 1; dx + x < rowLength; dx++)
                    {
                        for (int dy = 1; dy + y < map.Length; dy++)
                        {
                            if (IsRotatedSquare(map, x, y, dx, dy))
                            {
                                rotSquares++;
                            }
                        }
                    }
                }
            }

            Console.WriteLine ($"RegSquares: {regSquares}, RotSquares: {rotSquares}");
            int actual = regSquares + rotSquares;
            Assert.AreEqual(expectedAnswer, actual, $"Answer is: {actual}");
        }

        private bool IsRotatedSquare(string[] map, int x, int y, int dx, int dy)
        {
            try
            {
                if (IsTree(map, x, y) //UL
                    && IsTree(map, x - dy, y + dx) //LL
                    && IsTree(map, x + dx, y + dy)  //UR
                    && IsTree(map, x + (dx - dy), y + dy + dx)) //LR
                {
                    return true;
                }

            }
            catch
            {
            }

            return false;
        }
    }
}
