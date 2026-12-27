namespace Part2;

internal static class DefinitionHelpers
{
    public static List<IDefinition> ExpandDefinitionsToBothWays(List<IDefinition> definitions)
    {
        List<IDefinition> newDefinitions = [];
        foreach (var definition in definitions)
        {
            newDefinitions.Add(definition);
            newDefinitions.AddRange(definition.GetOtherWayDefinitions());
        }

        return newDefinitions.Distinct().ToList();
    }
    
    public static List<IDefinition> AnalyzeDefinitionsForMoreRelations(List<IDefinition> definitions)
    {
        List<IDefinition> newDefinitions = definitions.ToList();

        var betweenDefinitionsGroupings = definitions
            .OfType<BetweenDefinition>()
            .GroupBy(x => x.Identifier)
            .Where(x => x.Count() > 1)
            .Select(x => new { Identifier = x.Key, Definitions = x.ToList() })
            .ToList();

        foreach (var group in betweenDefinitionsGroupings)
        {
            for (int i = 0; i < group.Definitions.Count - 1; i++)
            {
                for (int j = i + 1; j < group.Definitions.Count; j++)
                {
                    var firstDefinition = group.Definitions[i];
                    var secondDefinition = group.Definitions[j];

                    List<string> allIdentifiers =
                    [
                        firstDefinition.BetweenFirstIdentifier,
                        firstDefinition.BetweenSecondIdentifier,
                        secondDefinition.BetweenFirstIdentifier,
                        secondDefinition.BetweenSecondIdentifier
                    ];

                    if (allIdentifiers.Distinct().Count() == 3)
                    {
                        if (firstDefinition.BetweenFirstIdentifier == secondDefinition.BetweenFirstIdentifier)
                        {
                            newDefinitions.Add(new EqualityDefinition(firstDefinition.BetweenSecondIdentifier, secondDefinition.BetweenSecondIdentifier));
                            newDefinitions.Add(new EqualityDefinition(secondDefinition.BetweenSecondIdentifier, firstDefinition.BetweenSecondIdentifier));
                        }
                        else if (firstDefinition.BetweenSecondIdentifier == secondDefinition.BetweenSecondIdentifier)
                        {
                            newDefinitions.Add(new EqualityDefinition(firstDefinition.BetweenFirstIdentifier, secondDefinition.BetweenFirstIdentifier));
                            newDefinitions.Add(new EqualityDefinition(secondDefinition.BetweenFirstIdentifier, firstDefinition.BetweenFirstIdentifier));
                        }
                        else if (firstDefinition.BetweenFirstIdentifier == secondDefinition.BetweenSecondIdentifier)
                        {
                            newDefinitions.Add(new EqualityDefinition(firstDefinition.BetweenSecondIdentifier, secondDefinition.BetweenFirstIdentifier));
                            newDefinitions.Add(new EqualityDefinition(secondDefinition.BetweenFirstIdentifier, firstDefinition.BetweenSecondIdentifier));
                        }
                        else if (firstDefinition.BetweenSecondIdentifier == secondDefinition.BetweenFirstIdentifier)
                        {
                            newDefinitions.Add(new EqualityDefinition(firstDefinition.BetweenFirstIdentifier, secondDefinition.BetweenSecondIdentifier));
                            newDefinitions.Add(new EqualityDefinition(secondDefinition.BetweenSecondIdentifier, firstDefinition.BetweenFirstIdentifier));
                        }
                        else
                        {
                            throw new Exception("One of these should match.");
                        }
                    }

                    if (allIdentifiers.Distinct().Count() == 4)
                    {
                        newDefinitions.Add(new RelativeFromDefinition(firstDefinition.BetweenFirstIdentifier, secondDefinition.BetweenFirstIdentifier, secondDefinition.BetweenSecondIdentifier, firstDefinition.BetweenSecondIdentifier));
                        newDefinitions.Add(new RelativeFromDefinition(firstDefinition.BetweenSecondIdentifier, secondDefinition.BetweenSecondIdentifier, secondDefinition.BetweenFirstIdentifier, firstDefinition.BetweenFirstIdentifier));
                        newDefinitions.Add(new RelativeFromDefinition(secondDefinition.BetweenFirstIdentifier, firstDefinition.BetweenFirstIdentifier, firstDefinition.BetweenSecondIdentifier, secondDefinition.BetweenSecondIdentifier));
                        newDefinitions.Add(new RelativeFromDefinition(secondDefinition.BetweenSecondIdentifier, firstDefinition.BetweenSecondIdentifier, firstDefinition.BetweenFirstIdentifier, secondDefinition.BetweenFirstIdentifier));
                    }
                }
            }
        }

        var allBetweenDefinitions = definitions.OfType<BetweenDefinition>().ToList();
        for (int i = 0; i < allBetweenDefinitions.Count - 1; i++)
        {
            for (int j = i + 1; j < allBetweenDefinitions.Count; j++)
            {
                var firstDefinition = allBetweenDefinitions[i];
                var secondDefinition = allBetweenDefinitions[j];

                HashSet<string> firstDefinitionBorders = [firstDefinition.BetweenFirstIdentifier, firstDefinition.BetweenSecondIdentifier];
                HashSet<string> secondDefinitionBorders = [secondDefinition.BetweenFirstIdentifier, secondDefinition.BetweenSecondIdentifier];

                if (firstDefinitionBorders.SetEquals(secondDefinitionBorders))
                {
                    newDefinitions.Add(new EqualityDefinition(firstDefinition.Identifier, secondDefinition.Identifier));
                    newDefinitions.Add(new EqualityDefinition(secondDefinition.Identifier, firstDefinition.Identifier));
                }
            }
        }
        
        return newDefinitions;
    }
}