using System;
using System.Collections.Generic;
using System.Text;

namespace AdventTests
{
    //[TestClass]
    public class Day6
    {
        internal string[] ReadFile()
        {
            // read the file
            return FileHelpers.ReadFile("Day6\\input.txt");
        }

        [TestMethod]
        public void Part1()
        {
            var fileInput = ReadFile();

            var graph = ParseInput(fileInput);
            var middle = GetMiddle(graph);

            Assert.AreEqual(1245, middle, $"Answer is: {middle}");
        }

        [TestMethod]
        public void Part2()
        {
            var fileInput = ReadFile();

            var graph = ParseInput(fileInput);
            var one = GetGridLocation(graph, 1);
            var two = GetGridLocation(graph, 2);
            var three = GetGridLocation(graph, 3);

            // 49, 17 = (-2, +13)
            // Assert.AreEqual(new Tuple<int, int>(47, 30), one, $"Answer is: {one}");
            // 38, 64 = (+9, +17)
            // Assert.AreEqual(new Tuple<int, int>(29, 59), two, $"Answer is: {one}");
            // 35, 13 = (+21, +4)
            // Assert.AreEqual(new Tuple<int, int>(56, 35), three, $"Answer is: {one}");


        }

        [TestMethod]
        public void TestSquare()
        {
            var raw = @"7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3";
            var fileInput = raw.Split(Environment.NewLine);

            var graph = ParseInput(fileInput);

            int actual = GetMiddle(graph);
            Assert.AreEqual(6, actual, $"Answer is: {actual}");

        }

        [TestMethod]
        public void TestGridLocation()
        {
            var fileInput = ReadFile();
            var graph = ParseInput(fileInput);

            Assert.AreEqual(new Tuple<int, int>(47, 30), GetGridLocation(graph, 1));
            Assert.AreEqual(new Tuple<int, int>(29, 59), GetGridLocation(graph, 2));
            Assert.AreEqual(new Tuple<int, int>(56, 35), GetGridLocation(graph, 3));

            // Non-anchor points: middle light (1245) and a direct neighbor of light 1 (95)
            Assert.AreEqual(new Tuple<int, int>(40, 46), GetGridLocation(graph, 1245));
            Assert.AreEqual(new Tuple<int, int>(46, 30), GetGridLocation(graph, 95));
            Assert.AreEqual(new Tuple<int, int>(46, 30), GetGridLocation(graph, 2026));
        }

        private readonly record struct GridPoint(int X, int Y);

        private readonly record struct KnownLocation(int Id, GridPoint ActualLocation);

        private static readonly KnownLocation[] Part2KnownLocations =
        [
            new KnownLocation(1, new GridPoint(47, 30)),
            new KnownLocation(2, new GridPoint(29, 59)),
            new KnownLocation(3, new GridPoint(56, 35)),
        ];

        private Tuple<int, int> GetGridLocation(Dictionary<int, HashSet<int>> graph, int id)
        {
            var corners = graph.Where(item => item.Value.Count == 2).Select(item => item.Key).ToList();

            int firstCorner = corners[0];
            var distFromFirst = CalculateDistances(graph, firstCorner);

            int oppositeCorner = corners.OrderByDescending(c => distFromFirst[c]).First();
            int secondCorner = corners.First(c => c != firstCorner && c != oppositeCorner);
            var distFromSecond = CalculateDistances(graph, secondCorner);

            int widthMinusOne = distFromFirst[secondCorner];

            GridPoint GetLocalPoint(int nodeId)
            {
                int row = (distFromFirst[nodeId] + distFromSecond[nodeId] - widthMinusOne) / 2;
                int col = (distFromFirst[nodeId] - distFromSecond[nodeId] + widthMinusOne) / 2;
                return new GridPoint(row, col);
            }

            int matchedOrientation = -1;
            int offsetX = 0;
            int offsetY = 0;

            for (int orientation = 0; orientation < 8; orientation++)
            {
                GridPoint firstTransformed = TransformPoint(GetLocalPoint(Part2KnownLocations[0].Id), orientation);
                int dx = Part2KnownLocations[0].ActualLocation.X - firstTransformed.X;
                int dy = Part2KnownLocations[0].ActualLocation.Y - firstTransformed.Y;

                bool allMatch = true;
                for (int i = 1; i < Part2KnownLocations.Length; i++)
                {
                    GridPoint transformed = TransformPoint(GetLocalPoint(Part2KnownLocations[i].Id), orientation);
                    if (transformed.X + dx != Part2KnownLocations[i].ActualLocation.X ||
                        transformed.Y + dy != Part2KnownLocations[i].ActualLocation.Y)
                    {
                        allMatch = false;
                        break;
                    }
                }

                if (allMatch)
                {
                    matchedOrientation = orientation;
                    offsetX = dx;
                    offsetY = dy;
                    break;
                }
            }

            if (matchedOrientation < 0)
            {
                throw new InvalidOperationException("Unable to align grid with the known locations.");
            }

            GridPoint targetTransformed = TransformPoint(GetLocalPoint(id), matchedOrientation);
            return new Tuple<int, int>(targetTransformed.X + offsetX, targetTransformed.Y + offsetY);
        }

        private static GridPoint TransformPoint(GridPoint point, int orientation) => orientation switch
        {
            0 => new GridPoint(point.X, point.Y),
            1 => new GridPoint(point.X, -point.Y),
            2 => new GridPoint(-point.X, point.Y),
            3 => new GridPoint(-point.X, -point.Y),
            4 => new GridPoint(point.Y, point.X),
            5 => new GridPoint(point.Y, -point.X),
            6 => new GridPoint(-point.Y, point.X),
            7 => new GridPoint(-point.Y, -point.X),
            _ => throw new ArgumentOutOfRangeException(nameof(orientation))
        };

        private int GetMiddle(Dictionary<int, HashSet<int>> graph)
        {
            var distances = CalculateDistances(graph, graph.Keys.OrderBy(k => k).First());
            var corners = graph.Where(item => item.Value.Count == 2).Select(item => item.Key).ToList();

            int firstCorner = corners[0];
            var distFromFirst = CalculateDistances(graph, firstCorner);

            var oppFirstCorner = corners.OrderByDescending(c => distFromFirst[c]).First();
            int centerDistance = distFromFirst[oppFirstCorner] / 2;

            int secondCorner = corners.First(c => c != firstCorner && c != oppFirstCorner);
            var distFromSecond = CalculateDistances(graph, secondCorner);

            int middle = graph.Keys.Single(id => distFromFirst[id] == centerDistance && distFromSecond[id] == centerDistance);

            return middle;
        }

        private Dictionary<int, int> CalculateDistances(Dictionary<int, HashSet<int>> graph, int start)
        {
            var distances = new Dictionary<int, int>(graph.Count)
            {
                [start] = 0
            };

            var queue = new Queue<int>();
            queue.Enqueue(start);

            while(queue.Count > 0)
            {
                int current = queue.Dequeue();
                int nextDist = distances[current] + 1;

                foreach(int neighbor in graph[current])
                {
                    if (distances.TryAdd(neighbor, nextDist))
                    {
                        queue.Enqueue(neighbor);
                    }
                }
            }

            return distances;           
        }

        private Dictionary<int, HashSet<int>> ParseInput(string[] fileInput)
        {
            var result = new Dictionary<int, HashSet<int>>();
            foreach ( var line in fileInput)
            {
                var data = line.Split('-');
                var key = int.Parse(data[0]);

                result.TryAdd(key, new HashSet<int>());

                var values = data[1].Split(',');

                foreach (var value in values)
                {
                    var valueAsInt = int.Parse(value);
                    result[key].Add(valueAsInt);

                    result.TryAdd(valueAsInt, new HashSet<int>());
                    result[valueAsInt].Add(key);
                }
            }

            return result;
        }
    }
}
