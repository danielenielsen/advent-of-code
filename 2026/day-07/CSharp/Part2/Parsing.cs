using Sprache;

namespace Part2;

internal static class Parsing
{
    public static List<IDefinition> LoadDefinitionsFromInputFile(string path)
    {
        var inputText = File.ReadAllText(path).Trim();
        var definitions = Parser.Parse(inputText);
        return definitions;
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
        select (IDefinition)new AtDefinition(identifier, x, y);

    private static readonly Parser<IDefinition> FromDefinitionParser =
        from identifier in IdentifierParser
        from _1 in Parse.String(" is ")
        from x in NumberParser
        from _2 in Parse.Char(',')
        from y in NumberParser
        from _3 in Parse.String(" from ")
        from fromIdentifier in IdentifierParser
        select (IDefinition)new FromDefinition(identifier, fromIdentifier, x, y);

    private static readonly Parser<IDefinition> BetweenDefinitionParser =
        from identifier in IdentifierParser
        from _0 in Parse.String(" is between ")
        from betweenFirstIdentifier in IdentifierParser
        from _1 in Parse.String(" and ")
        from betweenSecondIdentifier in IdentifierParser
        select (IDefinition)new BetweenDefinition(identifier, betweenFirstIdentifier, betweenSecondIdentifier);

    private static readonly Parser<List<IDefinition>> Parser =
        from definitions in AtDefinitionParser.Or(FromDefinitionParser).Or(BetweenDefinitionParser).DelimitedBy(Parse.LineEnd).End()
        select definitions.ToList();
}