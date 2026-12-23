namespace Part1;

internal static class Program
{
    static void Main(string[] args)
    {
        var grid = LoadInput("../../../../../input.txt");
        var count = grid.CountSquares();
        
        Console.WriteLine($"Count: {count}");
    }

    class Grid(TileType[,] types)
    {
        private readonly TileType[,] _types = types;
        
        public TileType this[int row, int col] =>  _types[row, col];

        private IEnumerable<(int row, int col)> EnumeratePossibleTopLeftCoords()
        {
            for (int h = 0; h < _types.GetLength(0) - 1; h++)
            {
                for (int w = 0; w < _types.GetLength(1) - 1; w++)
                {
                    if (_types[h, w] == TileType.Tree)
                    {
                        yield return (h, w);
                    }
                }
            }
        }
        
        public int CountSquares()
        {
            int count = 0;
            
            foreach (var (tlh, tlw) in EnumeratePossibleTopLeftCoords())
            {
                for (int w = tlw + 1; w < _types.GetLength(1); w++)
                {
                    var offset = w - tlw;
                    
                    if (_types[tlh, tlw + offset] == TileType.Ground) continue;
                    if (tlh + offset >= _types.GetLength(0)) continue;
                    if (_types[tlh + offset, tlw] == TileType.Ground) continue;
                    if (_types[tlh + offset, tlw + offset] == TileType.Tree) count++;
                }
            }
            
            return count;
        }
    }

    enum TileType
    {
        Ground,
        Tree,
    }
    
    static Grid LoadInput(string path)
    {
        var lines = File.ReadAllText(path).Trim().ReplaceLineEndings().Split(Environment.NewLine);
        
        int width = lines[0].Length;
        int height = lines.Length;
        
        var tiles = new TileType[height, width];

        for (int h = 0; h < height; h++)
        {
            for (int w = 0; w < width; w++)
            {
                var c = lines[h][w];
                var tileType = c switch
                {
                    '.' => TileType.Ground,
                    '#' => TileType.Tree,
                    _ => throw new InvalidOperationException($"Could not parse '{c}'"),
                };
                
                tiles[h, w] = tileType;
            }
        }
        
        return new Grid(tiles);
    }
}