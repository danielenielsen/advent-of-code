namespace Part2;

internal static class Program
{
    static void Main()
    {
        var grid = LoadInput("../../../../../input.txt");
        var count = grid.CountSquares();
        
        Console.WriteLine($"Count: {count}");
    }

    class Grid(TileType[,] types)
    {
        private IEnumerable<(int row, int col)> EnumeratePossibleTopLeftCoords()
        {
            for (int h = 0; h < types.GetLength(0) - 1; h++)
            {
                for (int w = 0; w < types.GetLength(1) - 1; w++)
                {
                    if (types[h, w] == TileType.Tree)
                    {
                        yield return (h, w);
                    }
                }
            }
        }

        private IEnumerable<(int offsetH, int offsetW)> EnumerateAllSides(int row, int col)
        {
            for (int h = 1; h < types.GetLength(0) - row; h++)
            {
                for (int w = 0; w <= col; w++)
                {
                    if (row + h + w >= types.GetLength(0)) continue;
                    if (col + h >= types.GetLength(1)) continue;
                    
                    yield return (h, w);
                }
            }
        }
        
        public int CountSquares()
        {
            int count = 0;
            
            foreach (var (tlh, tlw) in EnumeratePossibleTopLeftCoords())
            {
                foreach (var (sideOffsetH, offsetSideW) in EnumerateAllSides(tlh, tlw))
                {
                    try
                    {
                        if (types[tlh + sideOffsetH, tlw - offsetSideW] == TileType.Ground) continue;
                        if (types[tlh + sideOffsetH + offsetSideW, tlw - offsetSideW + sideOffsetH] == TileType.Ground) continue;
                        if (types[tlh + sideOffsetH + offsetSideW - sideOffsetH, tlw - offsetSideW + sideOffsetH + offsetSideW] == TileType.Ground) continue;
                    }
                    catch
                    {
                        
                    }

                    count++;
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
