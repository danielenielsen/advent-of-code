namespace Part2;

internal static class Program
{
    static void Main()
    {
        var operations = LoadInput("../../../../../input.txt");

        var possibilities = new List<int> { 0 };

        while (true)
        {
            var newPossibilities = new List<int>();

            foreach (var possibility in possibilities)
            {
                foreach (var operation in operations)
                {
                    newPossibilities.Add(operation.Apply(possibility));
                }
            }

            newPossibilities = newPossibilities.Where(x => x < 10000).Except(possibilities).ToList();
            
            if (newPossibilities.Count == 0) break;

            possibilities = [..possibilities, ..newPossibilities];
        }

        var sum = possibilities.Sum();
        Console.WriteLine($"Sum: {sum}");
    }

    static List<IOperation> LoadInput(string path)
    {
        return File.ReadAllText(path).Trim().Split(' ').Select(ParseOperation).ToList();
    }

    static IOperation ParseOperation(string text)
    {
        if (text == "[oct]") return new OctalOperation();
        if (text == "[bksp]") return new BackOperation();

        var starIndex = text.IndexOf('*');
        if (starIndex != -1)
        {
            var num = int.Parse(text[(starIndex + 1)..^1]);
            return new MultiplyOperation(num);
        }
        
        var slashIndex = text.IndexOf('/');
        if (slashIndex != -1)
        {
            var num = int.Parse(text[(slashIndex + 1)..^1]);
            return new DivideOperation(num);
        }
        
        var dashIndex = text.IndexOf('-');
        if (dashIndex != -1)
        {
            var from = int.Parse(text[1..dashIndex]);
            var to = int.Parse(text[(dashIndex + 2)..^1]);
            return new ReplaceOperation(from, to);
        }

        return new AppendOperation(int.Parse(text[1..^1]));
    }

    interface IOperation
    {
        int Apply(int number);
    }

    class AppendOperation(int appendNumber) : IOperation
    {
        public int Apply(int number)
        {
            return number * 10 + appendNumber;
        }
    }
    
    class BackOperation : IOperation
    {
        public int Apply(int number)
        {
            if (number < 0) throw new ArgumentOutOfRangeException();
            if (number < 10) return 0;

            return int.Parse(number.ToString()[..^1]);
        }
    }
    
    class MultiplyOperation(int multiplyNumber) : IOperation
    {
        public int Apply(int number)
        {
            return number * multiplyNumber;
        }
    }
    
    class DivideOperation(int divideNumber) : IOperation
    {
        public int Apply(int number)
        {
            return number / divideNumber;
        }
    }
    
    class ReplaceOperation(int from, int to) : IOperation
    {
        public int Apply(int number)
        {
            char fromChar = from.ToString()[0];
            char toChar = to.ToString()[0];

            var resString = number.ToString().Select(x => x == fromChar ? toChar : x);
            return int.Parse(new string(resString.ToArray()));
        }
    }
    
    class OctalOperation : IOperation
    {
        public int Apply(int number)
        {
            return int.Parse(Convert.ToString(number, 8));
        }
    }
}
