using System.Diagnostics;
using System.Drawing;
using System.Numerics;

namespace AdventTests
{
    public abstract class Day7
    {
        internal string[] ReadFile()
        {
            // read the file
            return FileHelpers.ReadFile($"Day7\\input.txt");
        }

        internal abstract Point GetPointFor(Dictionary<string, List<string>> coordValues, string key);

        protected Dictionary<string, List<string>> ParseInput(string[] input)
        {
            Dictionary<string, List<string>> coordValues = new Dictionary<string, List<string>>();

            foreach (var line in input)
            {
                var parts = line.Split("is");
                var key = parts[0].Trim();
                coordValues.TryAdd(key, new List<string>());
                coordValues[key].Add(parts[1].Trim());
            }

            return coordValues;
        }

        protected int ConvertMovement(string distance)
        {
            int intStr;
            if (distance.StartsWith('+'))
            {
                intStr = int.Parse(distance.Substring(1));
            }
            else
            {
                intStr = int.Parse(distance);
            }

            return intStr;
        }
    }

    //[TestClass]
    public class Day7Part1 : Day7
    {
        [TestMethod]
        public void Part1()
        {
            var fileInput = ReadFile();

            var coordStrings = ParseInput(fileInput);
            var actual = GetPointFor(coordStrings, "SHOVEL");

            Assert.AreEqual(new Point(18916, 12073), actual, $"Answer is: {actual}");
        }

        [TestMethod]
        public void CalculationTest()
        {
            var raw = @"A is at 10606,13707
B is +17,-161 from A
C is -91,+60 from D
E is at 10379,13888
G is +0,-0 from H
SHOVEL is between F and C
F is at 9960,13817
D is between E and B";

            var input = raw.Split(Environment.NewLine);

            var coordStrings = ParseInput(input);

            var actual = GetPointFor(coordStrings, "SHOVEL");

            Assert.AreEqual(new Point(10185, 13797), actual, $"Answer is: {actual}");
        }

        internal override Point GetPointFor(Dictionary<string, List<string>> coordValues, string key)
        {
            Point curPoint = Point.Empty;

            if (!coordValues.ContainsKey(key))
            {
                throw new InvalidOperationException($"{key} instructions do not exist.");
            }

            if (coordValues[key].Count > 1)
            {
                Debugger.Break();
            }

            var location = coordValues[key][0];

            if (location.StartsWith("at "))
            {
                // should have coordinates

                var coord = location.Substring(3).Split(',');
                return new Point(int.Parse(coord[0]), int.Parse(coord[1]));
            }
            else if (location.Contains("between"))
            {
                var points = location.Substring(8).Split("and");
                var pointA = GetPointFor(coordValues, points[0].Trim());
                var pointB = GetPointFor(coordValues, points[1].Trim());

                return new Point(((pointB.X - pointA.X) / 2) + pointA.X, ((pointB.Y - pointA.Y) / 2) + pointA.Y);
            }
            else if (location.Contains("from"))
            {
                var parts = location.Split("from");
                // distance is relative from another point.
                var otherPoint = GetPointFor(coordValues, parts[1].Trim());
                var distance = parts[0].Split(',');
                var x = ConvertMovement(distance[0].Trim());
                var y = ConvertMovement(distance[1].Trim());

                return new Point(otherPoint.X + x, otherPoint.Y + y);
            }
            else
            {
                throw new InvalidOperationException($"Location for {key} is not valid.");
            }
        }
    }

    //[TestClass]
    public class Day7Part2 : Day7
    {
        [TestMethod]
        public void Part2()
        {
            var fileInput = ReadFile();

            var coordStrings = ParseInput(fileInput);
            var actual = GetPointFor(coordStrings, "X");

            Assert.AreEqual(new Point(17483, 13992), actual, $"Answer is: {actual}");
        }

        [TestMethod]
        public void SolvesPart1TargetWithGaussianElimination()
        {
            var fileInput = ReadFile();

            var coordStrings = ParseInput(fileInput);
            var actual = GetPointFor(coordStrings, "SHOVEL");

            Assert.AreEqual(new Point(18916, 12073), actual, $"Answer is: {actual}");
        }

        [TestMethod]
        public void SolvesCoupledEquationsSimultaneously()
        {
            var input = new[] { "M is at 5,7", "M is between A and B", "B is +6,+6 from A" };
            var coordStrings = ParseInput(input);

            Assert.AreEqual(new Point(2, 4), GetPointFor(coordStrings, "A"));
            Assert.AreEqual(new Point(8, 10), GetPointFor(coordStrings, "B"));
        }

        [TestMethod]
        public void UnresolvablePointThrows()
        {
            var input = new[] { "A is +1,+0 from B" };

            Assert.ThrowsExactly<InvalidOperationException>(() => GetPointFor(ParseInput(input), "A"));
        }

        internal override Point GetPointFor(Dictionary<string, List<string>> coordValues, string key)
        {
            // X and Y share the same left-hand-side relationships, so one elimination solves both together.
            var columnByPoint = new Dictionary<string, int>(StringComparer.Ordinal);
            var anchorEquations = new List<LinearEquation>();
            var relativeEquations = new List<LinearEquation>();

            foreach (var entry in coordValues)
            {
                foreach (var location in entry.Value)
                {
                    var equation = BuildEquation(entry.Key, location, columnByPoint);
                    if (location.StartsWith("at ", StringComparison.Ordinal))
                    {
                        anchorEquations.Add(equation);
                    }
                    else
                    {
                        relativeEquations.Add(equation);
                    }
                }
            }

            if (!columnByPoint.TryGetValue(key, out var targetColumn))
            {
                throw new InvalidOperationException($"{key} instructions do not exist.");
            }

            // Insert single-variable anchor equations first to reduce fill-in during sparse elimination.
            var pivots = new Dictionary<int, LinearEquation>();
            foreach (var equation in anchorEquations)
            {
                EliminateAndInsert(pivots, equation);
            }

            foreach (var equation in relativeEquations)
            {
                EliminateAndInsert(pivots, equation);
            }

            ReduceToRowEchelonForm(pivots);

            // In RREF, a pivot row with only its own variable remaining is uniquely determined.
            if (pivots.TryGetValue(targetColumn, out var targetRow) && targetRow.Coefficients.Count == 1)
            {
                return new Point(targetRow.RhsX.ToInt32(), targetRow.RhsY.ToInt32());
            }

            throw new InvalidOperationException($"Could not uniquely resolve coordinates for {key}.");
        }

        private LinearEquation BuildEquation(string key, string location, Dictionary<string, int> columnByPoint)
        {
            var coefficients = new Dictionary<int, Rational>();

            if (location.StartsWith("at ", StringComparison.Ordinal))
            {
                // key = (x, y)
                var coord = location.Substring(3).Split(',');
                AddCoefficient(coefficients, GetOrAddColumn(columnByPoint, key), Rational.One);
                return new LinearEquation(coefficients, new Rational(int.Parse(coord[0])), new Rational(int.Parse(coord[1])));
            }
            else if (location.StartsWith("between ", StringComparison.Ordinal))
            {
                // Midpoint M = (A + B) / 2 rewritten as 2*M - A - B = (0, 0) to avoid division.
                var points = location.Substring(8).Split(" and ");
                AddCoefficient(coefficients, GetOrAddColumn(columnByPoint, key), new Rational(2));
                AddCoefficient(coefficients, GetOrAddColumn(columnByPoint, points[0].Trim()), new Rational(-1));
                AddCoefficient(coefficients, GetOrAddColumn(columnByPoint, points[1].Trim()), new Rational(-1));
                return new LinearEquation(coefficients, Rational.Zero, Rational.Zero);
            }
            else if (location.Contains(" from ", StringComparison.Ordinal))
            {
                // key - other = (dx, dy)
                var parts = location.Split(" from ");
                var distance = parts[0].Split(',');
                var x = ConvertMovement(distance[0].Trim());
                var y = ConvertMovement(distance[1].Trim());
                AddCoefficient(coefficients, GetOrAddColumn(columnByPoint, key), Rational.One);
                AddCoefficient(coefficients, GetOrAddColumn(columnByPoint, parts[1].Trim()), new Rational(-1));
                return new LinearEquation(coefficients, new Rational(x), new Rational(y));
            }
            else
            {
                throw new InvalidOperationException($"Location for {key} is not valid.");
            }
        }

        private static int GetOrAddColumn(Dictionary<string, int> columnByPoint, string pointName)
        {
            if (!columnByPoint.TryGetValue(pointName, out var column))
            {
                column = columnByPoint.Count;
                columnByPoint[pointName] = column;
            }

            return column;
        }

        // Drops zero entries so rows stay sparse and Coefficients.Count == 1 reliably indicates a solved variable.
        private static void AddCoefficient(Dictionary<int, Rational> coefficients, int column, Rational delta)
        {
            if (delta.IsZero)
            {
                return;
            }

            if (coefficients.TryGetValue(column, out var current))
            {
                var updated = current + delta;
                if (updated.IsZero)
                {
                    coefficients.Remove(column);
                }
                else
                {
                    coefficients[column] = updated;
                }
            }
            else
            {
                coefficients[column] = delta;
            }
        }

        // Forward elimination: cancels each leading variable against existing pivots until a new pivot column is found.
        private static void EliminateAndInsert(Dictionary<int, LinearEquation> pivots, LinearEquation row)
        {
            while (row.Coefficients.Count > 0)
            {
                var leadingColumn = row.GetLeadingColumn();
                if (!pivots.TryGetValue(leadingColumn, out var pivotRow))
                {
                    row.Normalize(leadingColumn);
                    pivots[leadingColumn] = row;
                    return;
                }

                var factor = row.Coefficients[leadingColumn];
                row.SubtractMultiple(pivotRow, factor);
            }

            // All left-hand terms cancelled (0 = rhs), so any non-zero RHS indicates contradictory equations.
            if (!row.RhsX.IsZero || !row.RhsY.IsZero)
            {
                throw new InvalidOperationException("Coordinate equations are inconsistent.");
            }
        }

        // Back-substitution in descending pivot order eliminates upper terms to reach reduced row-echelon form (RREF).
        private static void ReduceToRowEchelonForm(Dictionary<int, LinearEquation> pivots)
        {
            var pivotColumns = new List<int>(pivots.Keys);
            pivotColumns.Sort();

            for (int i = pivotColumns.Count - 1; i >= 0; i--)
            {
                var column = pivotColumns[i];
                var row = pivots[column];
                var columnsToEliminate = new List<int>();

                foreach (var otherColumn in row.Coefficients.Keys)
                {
                    if (otherColumn != column && pivots.ContainsKey(otherColumn))
                    {
                        columnsToEliminate.Add(otherColumn);
                    }
                }

                foreach (var otherColumn in columnsToEliminate)
                {
                    var factor = row.Coefficients[otherColumn];
                    row.SubtractMultiple(pivots[otherColumn], factor);
                }
            }
        }

        // Represents one sparse linear equation whose left-hand coefficients apply to both X and Y coordinates.
        private sealed class LinearEquation
        {
            public LinearEquation(Dictionary<int, Rational> coefficients, Rational rhsX, Rational rhsY)
            {
                Coefficients = coefficients;
                RhsX = rhsX;
                RhsY = rhsY;
            }

            public Dictionary<int, Rational> Coefficients { get; }

            public Rational RhsX { get; private set; }

            public Rational RhsY { get; private set; }

            public int GetLeadingColumn()
            {
                int minColumn = int.MaxValue;
                foreach (var column in Coefficients.Keys)
                {
                    if (column < minColumn)
                    {
                        minColumn = column;
                    }
                }

                return minColumn;
            }

            // Scales the row so the pivot column has coefficient 1.
            public void Normalize(int pivotColumn)
            {
                var divisor = Coefficients[pivotColumn];
                if (divisor.IsOne)
                {
                    return;
                }

                var columns = new List<int>(Coefficients.Keys);
                foreach (var column in columns)
                {
                    Coefficients[column] = Coefficients[column] / divisor;
                }

                RhsX = RhsX / divisor;
                RhsY = RhsY / divisor;
            }

            public void SubtractMultiple(LinearEquation pivotRow, Rational factor)
            {
                foreach (var entry in pivotRow.Coefficients)
                {
                    AddCoefficient(Coefficients, entry.Key, -(factor * entry.Value));
                }

                RhsX = RhsX - (factor * pivotRow.RhsX);
                RhsY = RhsY - (factor * pivotRow.RhsY);
            }
        }

        // Exact rational arithmetic prevents floating-point rounding drift across hundreds of elimination steps.
        private readonly struct Rational
        {
            public static readonly Rational Zero = new Rational(BigInteger.Zero, BigInteger.One);
            public static readonly Rational One = new Rational(BigInteger.One, BigInteger.One);

            public Rational(int value)
                : this(new BigInteger(value), BigInteger.One)
            {
            }

            public Rational(BigInteger numerator, BigInteger denominator)
            {
                if (denominator.IsZero)
                {
                    throw new DivideByZeroException();
                }

                if (numerator.IsZero)
                {
                    Numerator = BigInteger.Zero;
                    Denominator = BigInteger.One;
                    return;
                }

                // Keep the denominator positive and reduced by GCD so fractions stay canonical and bounded.
                if (denominator.Sign < 0)
                {
                    numerator = -numerator;
                    denominator = -denominator;
                }

                var gcd = BigInteger.GreatestCommonDivisor(BigInteger.Abs(numerator), denominator);
                Numerator = numerator / gcd;
                Denominator = denominator / gcd;
            }

            public BigInteger Numerator { get; }

            public BigInteger Denominator { get; }

            public bool IsZero => Numerator.IsZero;

            public bool IsOne => Numerator.IsOne && Denominator.IsOne;

            public int ToInt32()
            {
                if (!Denominator.IsOne)
                {
                    throw new InvalidOperationException($"Expected integer coordinate but got {Numerator}/{Denominator}.");
                }

                return (int)Numerator;
            }

            public static Rational operator -(Rational value) => new Rational(-value.Numerator, value.Denominator);

            public static Rational operator +(Rational left, Rational right)
            {
                return new Rational((left.Numerator * right.Denominator) + (right.Numerator * left.Denominator), left.Denominator * right.Denominator);
            }

            public static Rational operator -(Rational left, Rational right)
            {
                return new Rational((left.Numerator * right.Denominator) - (right.Numerator * left.Denominator), left.Denominator * right.Denominator);
            }

            public static Rational operator *(Rational left, Rational right)
            {
                return new Rational(left.Numerator * right.Numerator, left.Denominator * right.Denominator);
            }

            public static Rational operator /(Rational left, Rational right)
            {
                return new Rational(left.Numerator * right.Denominator, left.Denominator * right.Numerator);
            }
        }
    }
}
