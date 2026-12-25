using System.Runtime.InteropServices;

namespace Part1;

internal static class Program
{
    static void Main()
    {
        var barcodes = LoadInput("../../../../../input.txt");
        var instructions = barcodes.Select(x => x.CountMinimumInstructions()).Sum();
        Console.WriteLine($"Instructions: {instructions}");
    }

    static List<Barcode> LoadInput(string path)
    {
        return File
            .ReadAllText(path)
            .Trim()
            .ReplaceLineEndings()
            .Split(Environment.NewLine)
            .Select(x => x.Select(ParseColor).ToList())
            .Select(x => new Barcode(x))
            .ToList();
    }

    static Color ParseColor(char c)
    {
        return c switch
        {
            '?' => Color.Unknown,
            'r' => Color.Red,
            'o' => Color.Orange,
            'y' => Color.Yellow,
            'g' => Color.Green,
            'b' => Color.Blue,
            'v' => Color.Violet,
            _ => throw new InvalidOperationException($"Could not parse '{c}' as a color."),
        };
    }

    class Barcode(List<Color> colors)
    {
        public int CountMinimumInstructions()
        {
            if (colors.Count(x => x != Color.Unknown) < 2) return 1;
            
            var (firstColorIndex, lastColorIndex) = FindColorIndexes();
            ReadOnlySpan<Color> spanOfInterest = CollectionsMarshal
                .AsSpan(colors)
                .Slice(firstColorIndex, lastColorIndex - firstColorIndex + 1);

            var instructionLength = 1;
            while (instructionLength <= spanOfInterest.Length)
            {
                if (TestInstructionLength(instructionLength, spanOfInterest)) break;
                instructionLength++;
            }

            if (instructionLength > spanOfInterest.Length) throw new InvalidOperationException("Could not find a valid instructions");

            return instructionLength;
        }

        private bool TestInstructionLength(int instructionLength, ReadOnlySpan<Color> span)
        {
            for (int start = 0; start < instructionLength; start++)
            {
                Color? color = null;
                for (int i = start; i < span.Length; i += instructionLength)
                {
                    if (span[i] == Color.Unknown) continue;

                    if (color is not { } c)
                    {
                        color = span[i];
                        continue;
                    }

                    if (span[i] != c) return false;
                }
            }

            return true;
        }

        private (int firstColorIndex, int lastColorIndex) FindColorIndexes()
        {
            var firstColorIndex = -1;
            var lastColorIndex = -1;

            for (int i = 0; i < colors.Count; i++)
            {
                if (colors[i] == Color.Unknown) continue;
                if (firstColorIndex == -1) firstColorIndex = i;
                lastColorIndex = i;
            }
            
            if (firstColorIndex == -1) throw new InvalidOperationException("Failed to find index of first non-unknown color.");
            if (lastColorIndex == -1) throw new InvalidOperationException("Failed to find index of last non-unknown color.");
            if (firstColorIndex == lastColorIndex) throw new InvalidOperationException("Index of first and last non-unknown colors were the same.");

            return (firstColorIndex, lastColorIndex);
        }
    }

    enum Color
    {
        Unknown,
        Red,
        Orange,
        Yellow,
        Green,
        Blue,
        Violet,
    }
}
