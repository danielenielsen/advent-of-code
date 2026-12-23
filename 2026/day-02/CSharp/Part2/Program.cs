namespace Part2;

internal static class Program
{
    static void Main()
    {
        var robotProgram = LoadInput("../../../../../input.txt");
        robotProgram.RearrangeColors();
        var stateMachine = new WaypointStateMachine();
        
        int distance = 0;
        foreach (var programColor in robotProgram.EnumerateColors())
        {
            while (true)
            {
                var nextWaypoint = stateMachine.GetNextWaypoint();
                distance++;
                if (nextWaypoint == programColor) break;
            }
        }
        
        Console.WriteLine($"Distance: {distance}");
    }

    class WaypointStateMachine
    {
        private static readonly Color[] Waypoints = [
            Color.Red,
            Color.Orange,
            Color.Yellow,
            Color.Green,
            Color.Blue,
            Color.Violet
        ];
        
        private int _state = 1;

        public Color GetNextWaypoint()
        {
            var color = Waypoints[_state];
            
            _state++;
            if (_state == Waypoints.Length) _state = 0;
            
            return color;
        }
    }
    
    static RobotProgram LoadInput(string path)
    {
        var input = File.ReadAllText(path).Trim();
        var colors = input.Select(ParseColor).ToList();
        return new RobotProgram(colors);
    }

    static Color ParseColor(char color)
    {
        return color switch
        {
            'r' => Color.Red,
            'o' => Color.Orange,
            'y' => Color.Yellow,
            'g' => Color.Green,
            'b' => Color.Blue,
            'v' => Color.Violet,
            _ => throw new Exception($"Could not parse color '{color}'"),
        };
    }

    class RobotProgram(List<Color> colors)
    {
        private List<Color> _colors = colors;

        public IEnumerable<Color> EnumerateColors()
        {
            foreach (var color in _colors)
            {
                yield return color;
            }
        }

        public void RearrangeColors()
        {
            var dict = _colors
                .GroupBy(x => x, (col, group) => new { Color = col, Count = group.Count() })
                .ToDictionary(x => x.Color, x => x.Count);
            
            var newColors = new List<Color>();

            newColors.AddRange(Enumerable.Repeat(Color.Red, dict.GetValueOrDefault(Color.Red, 0)));
            newColors.AddRange(Enumerable.Repeat(Color.Violet, dict.GetValueOrDefault(Color.Violet, 0)));
            newColors.AddRange(Enumerable.Repeat(Color.Blue, dict.GetValueOrDefault(Color.Blue, 0)));
            newColors.AddRange(Enumerable.Repeat(Color.Green, dict.GetValueOrDefault(Color.Green, 0)));
            newColors.AddRange(Enumerable.Repeat(Color.Yellow, dict.GetValueOrDefault(Color.Yellow, 0)));
            newColors.AddRange(Enumerable.Repeat(Color.Orange, dict.GetValueOrDefault(Color.Orange, 0)));
            
            _colors = newColors;
        }
    }
    
    enum Color
    {
        Red,
        Orange,
        Yellow,
        Green,
        Blue,
        Violet,
    }
}
