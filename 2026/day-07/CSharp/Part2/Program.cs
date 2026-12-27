namespace Part2;

internal static class Program
{
    static void Main()
    {
        var definitions = Parsing.LoadDefinitionsFromInputFile("../../../../../input.txt");
        var res = Solve(definitions);
        Console.WriteLine($"X coordinates: {res.x},{res.y}");
    }

    static (int x, int y) Solve(List<IDefinition> definitions)
    {
        definitions = DefinitionHelpers.ExpandDefinitionsToBothWays(definitions);
        definitions = DefinitionHelpers.AnalyzeDefinitionsForMoreRelations(definitions);
        
        var definitionLookup = definitions.ToLookup(x => x.Identifier);
        var allIdentifiers = definitions.SelectMany(x => x.GetIdentifiers()).Distinct().ToList();
        
        HashSet<string> missingIdentifiers = new(allIdentifiers);
        Dictionary<string, (int x, int y)> results = new();

        outer: while (true)
        {
            if (missingIdentifiers.Count == 0)
            {
                Console.WriteLine($"Calculated coordinates for all identifiers({allIdentifiers.Count})");
                break;
            }

            foreach (var identifier in missingIdentifiers)
            {
                var identifierDefinitions = definitionLookup[identifier];
                var firstReadyDefinition = identifierDefinitions
                    .FirstOrDefault(x => !x.DependsOn().Except(results.Keys).Any());
                if (firstReadyDefinition is null) continue;
                
                var res = firstReadyDefinition.Calculate(results);
                results.Add(identifier, res);
                missingIdentifiers.Remove(identifier);
                continue outer;
            }
            
            Console.WriteLine($"Did not manage to calculate coordinates for all identifiers. Found: {results.Keys.Count}, Missing: {missingIdentifiers.Count}");
            break;
        }

        if (results.TryGetValue("X", out var xCoords))
        {
            return xCoords;
        }

        throw new Exception("X coordinates aren't calculated.");
    }
}
