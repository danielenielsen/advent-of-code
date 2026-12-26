using Sprache;

namespace Part2;

internal static class Program
{
    static void Main()
    {
        var lightDefinitions = LoadInput("../../../../../input.txt");
        var nodes = MakeNodesFromDefinitions(lightDefinitions);
        var grid = new Grid(nodes);
        var (x, y) = grid.FindCoordsOf2026();
        Console.WriteLine($"Coords: {x},{y}");
    }

    static IEnumerable<List<int>> EnumerateShells(List<Node> nodes)
    {
        var newNodes = new List<Node>(nodes.Count);
        foreach (var node in nodes)
        {
            newNodes.Add(new Node(node.Id));
        }
        var newNodesLookup = newNodes.ToDictionary(x => x.Id);

        foreach (var node in nodes)
        {
            var newNode = newNodesLookup[node.Id];
            foreach (var connection in node.ConnectedTo)
            {
                newNode.ConnectedTo.Add(newNodesLookup[connection.Id]);
            }
        }

        while (newNodes.Count > 1)
        {
            var edgeNodes = FindEdgeNodes(newNodes);
            yield return edgeNodes.Select(x => x.Id).ToList();
            foreach (var edgeNode in edgeNodes) RemoveNode(newNodes, edgeNode);
        }

        if (nodes.Count == 0) throw new InvalidOperationException("All nodes were removed.");
        
        yield return newNodes.Select(x => x.Id).ToList();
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

    class Grid
    {
        private readonly int _gridSideLength;
        private int?[,] _gridCells;

        private Dictionary<int, (int x, int y)> _gridCellCoordsLookup;
        
        public Grid(List<Node> nodes)
        {
            var nodesLookup = nodes.ToDictionary(x => x.Id);
            
            _gridSideLength = (int)Math.Sqrt(nodes.Count);
            _gridCells = new int?[_gridSideLength, _gridSideLength];

            using var shellEnumerator = EnumerateShells(nodes).GetEnumerator();
            shellEnumerator.MoveNext();
            var outermostShell = shellEnumerator.Current.Select(x => nodesLookup[x]).ToList();
            var firstToPlace = outermostShell.First(x => x.ConnectedTo.Count == 2);
            outermostShell.Remove(firstToPlace);

            Dictionary<int, (int x, int y)> gridCellCoordsLookup = new();
            HashSet<Node> alreadyPlaced = new();
            _gridCells[0, 0] = firstToPlace.Id;
            gridCellCoordsLookup[firstToPlace.Id] = (0, 0);
            alreadyPlaced.Add(firstToPlace);

            while (outermostShell.Any())
            {
                var toPlace = outermostShell.First(x => x.ConnectedTo.Intersect(alreadyPlaced).Any());
                outermostShell.Remove(toPlace);

                var neighbor = toPlace.ConnectedTo.Intersect(alreadyPlaced).First();
                var neighborCoords = gridCellCoordsLookup[neighbor.Id];

                List<(int x, int y)> potentialPositions = [
                    (neighborCoords.x - 1, neighborCoords.y),
                    (neighborCoords.x + 1, neighborCoords.y),
                    (neighborCoords.x, neighborCoords.y - 1),
                    (neighborCoords.x, neighborCoords.y + 1),
                ];
                
                var toPlaceCoords = potentialPositions
                    .Where(coord => coord.x >= 0 && coord.x < _gridSideLength && coord.y >= 0 && coord.y < _gridSideLength)
                    .Where(coord => coord.x == 0 || coord.y == 0 || coord.x == _gridSideLength - 1 || coord.y == _gridSideLength - 1)
                    .Where(coord => _gridCells[coord.x, coord.y] == null)
                    .First();

                _gridCells[toPlaceCoords.x, toPlaceCoords.y] = toPlace.Id;
                gridCellCoordsLookup[toPlace.Id] = (toPlaceCoords.x, toPlaceCoords.y);
                alreadyPlaced.Add(toPlace);
            }

            
            while (shellEnumerator.MoveNext())
            {
                var shellNodes = shellEnumerator.Current.Select(x => nodesLookup[x]).ToList();

                while (shellNodes.Any())
                {
                    Node toPlace = shellNodes.First(x => x.ConnectedTo.Intersect(alreadyPlaced).Count() > 1);
                    shellNodes.Remove(toPlace);
                    
                    var placedNeighbors = toPlace.ConnectedTo.Intersect(alreadyPlaced).ToList();
                    var toPlaceCoords = placedNeighbors
                        .Select(n => gridCellCoordsLookup[n.Id])
                        .SelectMany(coord => new List<(int x, int y)>
                        {
                            (coord.x - 1, coord.y),
                            (coord.x + 1, coord.y),
                            (coord.x, coord.y - 1),
                            (coord.x, coord.y + 1),
                        })
                        .Where(coord => coord.x >= 0 && coord.x < _gridSideLength && coord.y >= 0 && coord.y < _gridSideLength)
                        .Where(coord => _gridCells[coord.x, coord.y] == null)
                        .GroupBy(x => x)
                        .OrderByDescending(x => x.Count())
                        .Select(x => x.Key)
                        .First();
                    
                    _gridCells[toPlaceCoords.x, toPlaceCoords.y] = toPlace.Id;
                    gridCellCoordsLookup[toPlace.Id] = (toPlaceCoords.x, toPlaceCoords.y);
                    alreadyPlaced.Add(toPlace);
                }
            }

            _gridCellCoordsLookup = gridCellCoordsLookup;
            
            for (int x = 0; x < _gridSideLength; x++)
            {
                for (int y = 0; y < _gridSideLength; y++)
                {
                    if (_gridCells[x, y] == null) throw new Exception("Grid was not fully filled out");
                    var node = nodesLookup[_gridCells[x, y]!.Value];

                    List<(int x, int y)> neighborPositions = [
                        (x - 1, y),
                        (x + 1, y),
                        (x, y - 1),
                        (x, y + 1),
                    ];

                    var anyBadNeighbors = neighborPositions
                        .Where(coord => coord.x >= 0 && coord.y >= 0 && coord.x < _gridSideLength && coord.y < _gridSideLength)
                        .Select(coord => nodesLookup[_gridCells[coord.x, coord.y]!.Value])
                        .Where(x => !node.ConnectedTo.Contains(x))
                        .Any();

                    if (anyBadNeighbors) throw new Exception("Bad neighbors.");
                }
            }
        }

        public (int x, int y) FindCoordsOf2026()
        {
            FindCorrectOrientation();

            var oneCoords = _gridCellCoordsLookup[1];
            var xDiff = 47 - oneCoords.x;
            var yDiff = 30 - oneCoords.y;

            var coords2026 = _gridCellCoordsLookup[2026];
            return (coords2026.x + xDiff, coords2026.y + yDiff);
        }
        
        private void FindCorrectOrientation()
        {
            if (IsOrientedCorrectly()) return;
            
            for (int i = 0; i < 3; i++)
            {
                RotateGridClockWise();
                if (IsOrientedCorrectly()) return;
            }
            
            FlipGrid();
            if (IsOrientedCorrectly()) return;
            
            for (int i = 0; i < 3; i++)
            {
                RotateGridClockWise();
                if (IsOrientedCorrectly()) return;
            }

            throw new Exception("Could not find correct orientation");
        }

        private bool IsOrientedCorrectly()
        {
            var oneCoords = _gridCellCoordsLookup[1];
            var twoCoords = _gridCellCoordsLookup[2];
            var threeCoords = _gridCellCoordsLookup[3];

            if (oneCoords.x - twoCoords.x != 18) return false;
            if (twoCoords.x - threeCoords.x != -27) return false;
            
            if (oneCoords.y - twoCoords.y != -29) return false;
            if (twoCoords.y - threeCoords.y != 24) return false;

            return true;
        }
        
        private void RotateGridClockWise()
        {
            var newGrid = new int?[_gridSideLength, _gridSideLength];
            _gridCellCoordsLookup = new();
            
            for (int x = 0; x < _gridSideLength; x++)
            {
                for (int y = 0; y < _gridSideLength; y++)
                {
                    newGrid[y, _gridSideLength - x - 1] = _gridCells[x, y];
                    _gridCellCoordsLookup[_gridCells[x, y]!.Value] = (y, _gridSideLength - x - 1);
                }
            }
            
            _gridCells = newGrid;
        }
        
        private void FlipGrid()
        {
            var newGrid = new int?[_gridSideLength, _gridSideLength];
            _gridCellCoordsLookup = new();
            
            for (int x = 0; x < _gridSideLength; x++)
            {
                for (int y = 0; y < _gridSideLength; y++)
                {
                    newGrid[_gridSideLength - x - 1, y] = _gridCells[x, y];
                    _gridCellCoordsLookup[_gridCells[x, y]!.Value] = (_gridSideLength - x - 1, y);
                }
            }
            
            _gridCells = newGrid;
        }
    }

    class LightDefinition(int from, List<int> to)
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
        public readonly List<Node> ConnectedTo = new();
    }
    
    static List<LightDefinition> LoadInput(string path)
    {
        var text = File.ReadAllText(path).Trim().ReplaceLineEndings();
        return Parser.Parse(text);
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
