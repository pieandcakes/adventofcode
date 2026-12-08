using System.Text.RegularExpressions;

namespace AdventTests.Day5
{
    //[TestClass]
    public class Day5
    {
        internal string[] ReadFile()
        {
            // read the file
            return FileHelpers.ReadFile("Day5\\input.txt");
        }

        [TestMethod]
        public void Part1()
        {
            var fileInput = ReadFile();

            CalculateSum(fileInput[0], 19096);
        }

        [TestMethod]
        public void Part2()
        {
            var fileInput = ReadFile();
            CalculateSum2(fileInput[0], 40829482);
        }

        [TestMethod]
        [DataRow("[9] [*9] [/2] [1->9] [oct] [bksp]", 35332647)]
        [DataRow("[9] [bksp]", 11106)]
        [DataRow("[9] [/11]", 2065987)]
        public void CalculateSum2(string input, int expectedAnswer)
        {
            var buttons = input.Split(" ");
            Dictionary<int, string> answers = new Dictionary<int, string>();
            Queue<string> sequences = new Queue<string>();
            sequences.Enqueue("");

            while (sequences.Count > 0)
            {
                var sequence = sequences.Dequeue();
                foreach (var button in buttons)
                {
                    var nextSequence = sequence + button;
                    var result = OutputValue(nextSequence);
                    if (LengthTestFunc(result) && !answers.ContainsKey(result))
                    {
                        answers.Add(result, nextSequence);
                        sequences.Enqueue(nextSequence);
                    }
                }
            }

            foreach (var key in answers.Keys.OrderBy(x => x))
            {
                Console.WriteLine($"{key}: {answers[key]}");
            }

            int answer = answers.Keys.ToArray().Sum();

            Assert.AreEqual(expectedAnswer, answer, $"Answer is: {answer}");
        }

        [TestMethod]
        public void AddButtonSequencesStopsAtFourDigits()
        {
            string[] buttons = { "[9]", "[/11]" };
            Dictionary<int, string> answers = new Dictionary<int, string>();

            AddButtonSequences(buttons, answers, LengthTestFunc, "", 6);

            Assert.IsTrue(answers.ContainsKey(9999));
            Assert.IsFalse(answers.ContainsKey(9090));
        }

        private bool LengthTestFunc(int result)
        {
            return result.ToString().Length <= 4;
        }

        [TestMethod]
        [DataRow("[9] [*9] [/2] [1->9] [oct] [bksp]", 4268)]
        public void CalculateSum(string input, int expectedAnswer)
        {
            var buttons = input.Split(" ");
            Dictionary<int,string> answers = new Dictionary<int,string>();

            for (int i = 1; i <= 3; i++)
            {
                AddButtonSequences(buttons, answers, NoOpFunc, "", i);
            }

            foreach (var key in answers.Keys.OrderBy(x => x))
            {
                Console.WriteLine($"{key}: {answers[key]}");
            }

            int answer = answers.Keys.ToArray().Sum();

            Assert.AreEqual(expectedAnswer, answer, $"Answer is: {answer}");
        }

        private bool NoOpFunc(int _)
        {
            return true;
        }

        private void AddButtonSequences(string[] buttons, Dictionary<int, string> answers, Func<int, bool> testFunc, string sequence, int remaining)
        {
            if (remaining == 0)
            {
                return;
            }

            foreach (var button in buttons)
            {
                var nextSequence = sequence + button;
                var result = OutputValue(nextSequence);

                if (!testFunc(result))
                {
                    continue;
                }

                if (!answers.ContainsKey(result))
                {
                    answers.Add(result, nextSequence);
                }

                AddButtonSequences(buttons, answers, testFunc, nextSequence, remaining - 1);
            }
        }

        private int OutputValue(string buttons)
        {
            var lineAnswer = CalculateInput(buttons);
            return lineAnswer;
        }

        [TestMethod]
        [DataRow("[9] [oct] [bksp]", 1)]
        [DataRow("[9][/2][/2]", 2)]
        [DataRow("[9][*9][/2]", 40)]
        [DataRow("[9][9][9]", 999)]
        public void TestCalculateInput(string input, int expectedAnswer)
        {
            var actual = CalculateInput(input);
            Assert.AreEqual(expectedAnswer, actual, $"Answer is: {actual}");
        }

        private int CalculateInput(string input)
        {
            var inputTokens = input.Split(new string[] { "] [", "][" }, StringSplitOptions.None);
            string current = "0";
            foreach (var token in inputTokens)
            {
                var trimmedToken = token.Trim('[', ']');
                if (trimmedToken == "bksp")
                {
                    current = Backspace(current);
                }
                else if (trimmedToken == "oct")
                {
                    current = ToOctal(current);
                }
                else if (trimmedToken.Contains("->"))
                {
                    current = Replace(current, trimmedToken);
                }
                else if (trimmedToken[0] == '*')
                {
                    current = Multiply(current, trimmedToken.Substring(1));
                }
                else if (trimmedToken[0] == '/')
                {
                    current = Divide(current, trimmedToken.Substring(1));
                }
                else if (Regex.Match(trimmedToken, @"^\d+$").Success)
                {
                    current += trimmedToken;
                    current = int.Parse(current).ToString();
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }

            return int.Parse(current);
        }

        private string Backspace(string value)
        {
            // last number is removed, we return 0
            if (value.Length == 1)
            {
                return "0";
            }

            return value.Substring(0, value.Length - 1);
        }

        private string Replace(string value, string token)
        {
            var tokenParts = token.Split("->");
            if (tokenParts.Length != 2)
            {
                throw new InvalidOperationException();
            }

            var lhs = tokenParts[0];
            var rhs = tokenParts[1];

            value = value.Replace(lhs.ToString(), rhs.ToString());
            return value;
        }

        private string Multiply(string value, string amount)
        {
            var valueInt = int.Parse(value);
            var amountInt = int.Parse(amount);
            return (valueInt * amountInt).ToString();
        }

        private string Divide(string value, string amount)
        {
            var valueInt = int.Parse(value);
            var amountInt = int.Parse(amount);

            //round down
            return (valueInt / amountInt).ToString();
        }

        private string ToOctal(string value)
        {
            var valueInt = int.Parse(value);
            return Convert.ToString(valueInt, 8);
        }
    }
}
