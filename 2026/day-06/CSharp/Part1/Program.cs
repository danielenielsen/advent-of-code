using Sprache;

namespace Part1;

internal static class Program
{
    static void Main()
    {
        var lightDefinitions = LoadInput("../../../../../input.txt");
        var nodes = MakeNodesFromDefinitions(lightDefinitions);

        while (nodes.Count > 1)
        {
            var edgeNodes = FindEdgeNodes(nodes);
            foreach (var edgeNode in edgeNodes) RemoveNode(nodes, edgeNode);
        }

        if (nodes.Count == 0) throw new InvalidOperationException("All nodes were removed.");
        
        var centerId = nodes.Single().Id;
        Console.WriteLine($"Center ID: {centerId}");
    }

    static List<Node> FindEdgeNodes(List<Node> nodes)
    {
        return nodes.Where(x => x.ConnectedTo.Count < 4).ToList();
    }

    static void RemoveNode(List<Node> nodes, Node node)
    {
        nodes.Remove(node);

        foreach (var connectedTo in node.ConnectedTo)
        {
            connectedTo.ConnectedTo.Remove(node);
        }
        
        node.ConnectedTo.Clear();
    }

    static void PrintNodeConnectionCounts(List<Node> nodes)
    {
        var counts = nodes
            .GroupBy(x => x.ConnectedTo.Count)
            .Select(x => new { Connections = x.Key, Count = x.Count() })
            .OrderBy(x => x.Count)
            .ToList();

        foreach (var count in counts)
        {
            Console.WriteLine($"Connections={count.Connections},Count={count.Count}");
        }
    }

    static List<Node> MakeNodesFromDefinitions(List<LightDefinition> lightDefinitions)
    {
        var nodesIDs = new List<int>();
        foreach (var lightDefinition in lightDefinitions)
        {
            nodesIDs.Add(lightDefinition.From);
            foreach (var to in lightDefinition.To)
            {
                nodesIDs.Add(to);
            }
        }
        var nodes = nodesIDs.Distinct().Select(x => new Node(x)).ToDictionary(x => x.Id);
        
        foreach (var lightDefinition in lightDefinitions)
        {
            var from = nodes[lightDefinition.From];
            foreach (var toId in lightDefinition.To)
            {
                var to = nodes[toId];
                from.ConnectedTo.Add(to);
                to.ConnectedTo.Add(from);
            }
        }

        return nodes.Values.ToList();
    } 

    static List<LightDefinition> LoadInput(string path)
    {
        var text = File.ReadAllText(path).Trim().ReplaceLineEndings();
        return Parser.Parse(text);
    }

    readonly struct LightDefinition(int from, List<int> to)
    {
        public readonly int From = from;
        public readonly List<int> To = to;
        
        public override string ToString()
        {
            var res = From.ToString();
            res += "-";
            res += string.Join(",", To.Select(x => x.ToString()));
            return res;
        }
    }

    class Node(int id)
    {
        public int Id = id;
        public List<Node> ConnectedTo = new();
    }

    static readonly Parser<LightDefinition> LightDefinitionParser =
        from id in Parse.Number
        from _ in Parse.Char('-')
        from ids in Parse.Number.DelimitedBy(Parse.Char(','))
        select new LightDefinition(int.Parse(id), ids.Select(int.Parse).ToList());

    static readonly Parser<List<LightDefinition>> Parser =
        from defs in LightDefinitionParser.DelimitedBy(Parse.LineEnd).End()
        select defs.ToList();
}
