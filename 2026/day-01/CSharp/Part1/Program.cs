namespace Part1;

internal static class Program
{
    static void Main()
    {
        var numbers = LoadInput(@"../../../../../input.txt");
        var res = numbers
            .GroupBy(x => x)
            .Select(x => new { Number = x.Key, Count = x.Count() })
            .OrderByDescending(x => x.Count)
            .Take(3)
            .Select(x => x.Number)
            .Aggregate(1, (a, b) => a * b);
        
        Console.WriteLine(res);
    }

    static List<int> LoadInput(string path)
    {
        var lines = File.ReadAllLines(path);
        var numbers = lines.Select(int.Parse).ToList();
        return numbers;
    }
}
