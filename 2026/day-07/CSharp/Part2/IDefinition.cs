namespace Part2;

internal interface IDefinition
{
    string Identifier { get; }
    List<string> GetIdentifiers();
    List<string> DependsOn();
    (int x, int y) Calculate(Dictionary<string, (int x, int y)> results);
    List<IDefinition> GetOtherWayDefinitions();
}

internal struct AtDefinition(string identifier, int x, int y) : IDefinition
{
    public string Identifier { get; } = identifier;
    public int X = x;
    public int Y = y;

    public List<string> GetIdentifiers()
    {
        return [Identifier];
    }

    public List<string> DependsOn()
    {
        return [];
    }

    public (int x, int y) Calculate(Dictionary<string, (int x, int y)> results)
    {
        return (X, Y);
    }

    public List<IDefinition> GetOtherWayDefinitions()
    {
        return [];
    }
}

internal struct FromDefinition(string identifier, string comparedToIdentifier, int x, int y) : IDefinition
{
    public string Identifier { get; } = identifier;
    public readonly string ComparedToIdentifier = comparedToIdentifier;
    public int X = x;
    public int Y = y;

    public List<string> GetIdentifiers()
    {
        return [Identifier, ComparedToIdentifier];
    }

    public List<string> DependsOn()
    {
        return [ComparedToIdentifier];
    }
    
    public (int x, int y) Calculate(Dictionary<string, (int x, int y)> results)
    {
        var comparedToCoords = results[ComparedToIdentifier];
        return (comparedToCoords.x + X, comparedToCoords.y + Y);
    }
    
    public List<IDefinition> GetOtherWayDefinitions()
    {
        return [new FromDefinition(ComparedToIdentifier, Identifier, -X, -Y)];
    }
}

internal struct BetweenDefinition(string identifier, string betweenFirstIdentifier, string betweenSecondIdentifier) : IDefinition
{
    public string Identifier { get; } = identifier;
    public readonly string BetweenFirstIdentifier = betweenFirstIdentifier;
    public readonly string BetweenSecondIdentifier = betweenSecondIdentifier;

    public List<string> GetIdentifiers()
    {
        return [Identifier, BetweenFirstIdentifier, BetweenSecondIdentifier];
    }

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
    
    public List<IDefinition> GetOtherWayDefinitions()
    {
        return [
            new ExpandDefinition(BetweenFirstIdentifier, BetweenSecondIdentifier, Identifier),
            new ExpandDefinition(BetweenSecondIdentifier, BetweenFirstIdentifier, Identifier),
        ];
    }
}

internal struct ExpandDefinition(string identifier, string expandFromIdentifier, string expandToIdentifier) : IDefinition
{
    public string Identifier { get; } = identifier;
    public readonly string ExpandFromIdentifier = expandFromIdentifier;
    public readonly string ExpandToIdentifier = expandToIdentifier;

    public List<string> GetIdentifiers()
    {
        return [Identifier, ExpandFromIdentifier, ExpandToIdentifier];
    }

    public List<string> DependsOn()
    {
        return [ExpandFromIdentifier, ExpandToIdentifier];
    }

    public (int x, int y) Calculate(Dictionary<string, (int x, int y)> results)
    {
        var expandFromCoords = results[ExpandFromIdentifier];
        var expandToCoords = results[ExpandToIdentifier];

        var xDiff = expandToCoords.x - expandFromCoords.x;
        var yDiff = expandToCoords.y - expandFromCoords.y;

        return (expandToCoords.x + xDiff, expandToCoords.y + yDiff);
    }

    public List<IDefinition> GetOtherWayDefinitions()
    {
        throw new Exception("ExpandDefinition should not be expanded.");
    }
}

internal struct EqualityDefinition(string identifier, string equalToIdentifier) : IDefinition
{
    public string Identifier { get; } = identifier;
    public readonly string EqualToIdentifier = equalToIdentifier;
    
    public List<string> GetIdentifiers()
    {
        return [Identifier, EqualToIdentifier];
    }

    public List<string> DependsOn()
    {
        return [EqualToIdentifier];
    }

    public (int x, int y) Calculate(Dictionary<string, (int x, int y)> results)
    {
        return results[EqualToIdentifier];
    }

    public List<IDefinition> GetOtherWayDefinitions()
    {
        throw new Exception("EqualityDefinition should not be expanded.");
    }
}

internal struct RelativeFromDefinition(string identifier, string fromIdentifier, string firstDiffIdentifier, string secondDiffIdentifier) : IDefinition
{
    public string Identifier { get; } = identifier;
    public readonly string FromIdentifier = fromIdentifier;
    public readonly string FirstDiffIdentifier = firstDiffIdentifier;
    public readonly string SecondDiffIdentifier = secondDiffIdentifier;
    
    public List<string> GetIdentifiers()
    {
        return [Identifier, FromIdentifier, FirstDiffIdentifier, SecondDiffIdentifier];
    }

    public List<string> DependsOn()
    {
        return [FromIdentifier, FirstDiffIdentifier, SecondDiffIdentifier];
    }

    public (int x, int y) Calculate(Dictionary<string, (int x, int y)> results)
    {
        var fromCoords = results[FromIdentifier];
        var firstDiffCoords = results[FirstDiffIdentifier];
        var secondDiffCoords = results[SecondDiffIdentifier];

        var xDiff = firstDiffCoords.x - secondDiffCoords.x;
        var yDiff = firstDiffCoords.y - secondDiffCoords.y;

        return (fromCoords.x + xDiff, fromCoords.y + yDiff);
    }

    public List<IDefinition> GetOtherWayDefinitions()
    {
        throw new Exception("RelativeFromDefinition should not be expanded.");
    }
}