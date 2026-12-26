using Sprache;

namespace Part1;

internal static class Program
{
    static void Main()
    {
        var definitions = LoadInput("../../../../../input.txt");
        var result = Solve(definitions);
        
        Console.WriteLine($"Coords: {result.x},{result.y}");
    }

    static (int x, int y) Solve(List<IDefinition> definitions)
    {
        var definitionLookup = definitions.ToLookup(x => x.Identifier);
        Dictionary<string, (int x, int y)> results = new();
        return SolveRecursive(definitionLookup, results, "SHOVEL")!.Value;
    }
    
    static (int x, int y)? SolveRecursive(ILookup<string, IDefinition> definitionLookup, Dictionary<string, (int x, int y)> results, string identifier)
    {
        if (!definitionLookup.Contains(identifier)) return null;
        if (results.TryGetValue(identifier, out var result)) return result;
        var definitions = definitionLookup[identifier];
    
        outer: foreach (var definition in definitions)
        {
            foreach (var dependency in definition.DependsOn())
            {
                if (SolveRecursive(definitionLookup, results, dependency) == null) continue outer;
            }
    
            result = definition.Calculate(results);
            results[identifier] = result;
            return result;
        }
    
        throw new Exception($"Did not manage to find a result for '{identifier}'.");
    }

    static List<IDefinition> LoadInput(string path)
    {
        return Parser.Parse(File.ReadAllText(path).Trim());
    }

    interface IDefinition
    {
        string Identifier { get; }
        List<string> DependsOn();
        (int x, int y) Calculate(Dictionary<string, (int x, int y)> results);
    }

    class AtDefinition(string identifier, int x, int y) : IDefinition
    {
        public string Identifier { get; } = identifier;
        public int X = x;
        public int Y = y;
        
        public List<string> DependsOn()
        {
            return [];
        }

        public (int x, int y) Calculate(Dictionary<string, (int x, int y)> results)
        {
            return (X, Y);
        }
    }

    class FromDefinition(string identifier, string comparedToIdentifier, int x, int y) : IDefinition
    {
        public string Identifier { get; } = identifier;
        public readonly string ComparedToIdentifier = comparedToIdentifier;
        public int X = x;
        public int Y = y;
        
        public List<string> DependsOn()
        {
            return [ComparedToIdentifier];
        }
        
        public (int x, int y) Calculate(Dictionary<string, (int x, int y)> results)
        {
            var comparedToCoords = results[ComparedToIdentifier];
            return (comparedToCoords.x + X, comparedToCoords.y + Y);
        }
    }

    class BetweenDefinition(string identifier, string betweenFirstIdentifier, string betweenSecondIdentifier) : IDefinition
    {
        public string Identifier { get; } = identifier;
        public readonly string BetweenFirstIdentifier = betweenFirstIdentifier;
        public readonly string BetweenSecondIdentifier = betweenSecondIdentifier;
        
        public List<string> DependsOn()
        {
            return [BetweenFirstIdentifier, BetweenSecondIdentifier];
        }
        
        public (int x, int y) Calculate(Dictionary<string, (int x, int y)> results)
        {
            var betweenFirstCoords = results[BetweenFirstIdentifier];
            var betweenSecondCoords = results[BetweenSecondIdentifier];

            var xDiff = betweenFirstCoords.x - betweenSecondCoords.x;
            var yDiff = betweenFirstCoords.y - betweenSecondCoords.y;

            return (betweenFirstCoords.x - xDiff / 2, betweenFirstCoords.y - yDiff / 2);
        }
    }


    private static Parser<string> IdentifierParser => Parse.Letter.AtLeastOnce().Text();
    
    private static readonly Parser<int> NumberParser =
        from sign in Parse.Char('-').Or(Parse.Char('+')).Optional()
        from number in Parse.Number
        select int.Parse(number) * (sign.IsDefined && sign.Get() == '-' ? -1 : 1);
    
    private static readonly Parser<IDefinition> AtDefinitionParser =
        from identifier in IdentifierParser
        from _1 in Parse.String(" is at ")
        from x in NumberParser
        from _2 in Parse.Char(',')
        from y in NumberParser
        select new AtDefinition(identifier, x, y);

    private static readonly Parser<IDefinition> FromDefinitionParser =
        from identifier in IdentifierParser
        from _1 in Parse.String(" is ")
        from x in NumberParser
        from _2 in Parse.Char(',')
        from y in NumberParser
        from _3 in Parse.String(" from ")
        from fromIdentifier in IdentifierParser
        select new FromDefinition(identifier, fromIdentifier, x, y);

    private static readonly Parser<IDefinition> BetweenDefinitionParser =
        from identifier in IdentifierParser
        from _0 in Parse.String(" is between ")
        from betweenFirstIdentifier in IdentifierParser
        from _1 in Parse.String(" and ")
        from betweenSecondIdentifier in IdentifierParser
        select new BetweenDefinition(identifier, betweenFirstIdentifier, betweenSecondIdentifier);

    private static readonly Parser<List<IDefinition>> Parser =
        from definitions in AtDefinitionParser.Or(FromDefinitionParser).Or(BetweenDefinitionParser).DelimitedBy(Parse.LineEnd).End()
        select definitions.ToList();
}
