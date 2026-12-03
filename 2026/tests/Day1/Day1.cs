using System.Collections;

namespace AdventTests.Day1;

//[TestClass]
public sealed class Day1
{
    private Dictionary<double, double> PopulateDictionary()
    {
        double[] inputNumbers = FileHelpers.ReadFile("Day1\\input.txt").Select(double.Parse).ToArray();

        Dictionary<double, double> numCounts = new Dictionary<double, double>();
        foreach (var value in inputNumbers)
        {
            if (numCounts.Keys.Contains(value))
                numCounts[value] = ++numCounts[value];
            else
                numCounts[value] = 1;
        }

        return numCounts;
    }

    [TestMethod]
    public void FindMost3()
    {
        var numCounts = PopulateDictionary();
        var temp = numCounts.OrderByDescending(x => x.Value).Take(3).Select(x => x.Key).ToArray();
        var answer = temp[0] * temp[1] * temp[2];

        Console.WriteLine(answer);
        Assert.AreEqual(answer, 0, $"Answer is {answer}");
    }

    [TestMethod]
    public void FindLeast3()
    {
        var numCounts = PopulateDictionary();
        var temp = numCounts.OrderBy(x => x.Value).Take(3).Select(x => x.Key).ToArray();
        var answer = temp[0] * temp[1] * temp[2];

        Console.WriteLine(answer);
        Assert.AreEqual(answer, 0, $"Answer is {answer}");
    }

}
