public static class Methods
{
    public static long GetPartOne(string[] lines)
    {
        long sum = 0;

        for (int x = 0; x < lines.Length; x++)
        for (int y = 0; y < lines[0].Length; y++)
            if (IsTreeAt(lines, x, y))
                sum += GetSquaresCountOf(lines, x, y);

        return sum;
    }

    public static long GetPartTwo(string[] lines)
    {
        long sum = 0;

        for (int x = 0; x < lines.Length; x++)
        for (int y = 0; y < lines[0].Length; y++)
            if (IsTreeAt(lines, x, y))
                sum += GetRotatedSquaresCountOf(lines, x, y);

        return sum;
    }

    private static long GetSquaresCountOf(string[] lines, int x, int y)
    {
        var height = lines.Length;
        var width = lines[0].Length;

        long sum = 0;
        for (int l = 1; l < Math.Min(width - x, height - y); l++)
        {
            if (!IsTreeAt(lines, x, y + l))
                continue;
            if (!IsTreeAt(lines, x + l, y))
                continue;
            if (!IsTreeAt(lines, x + l, y + l))
                continue;
            sum++;
        }
        return sum;
    }

    private static long GetRotatedSquaresCountOf(string[] lines, int x, int y)
    {
        var height = lines.Length;
        var width = lines[0].Length;

        long sum = 0;

        for (int yOffset = 1; yOffset < height - y; yOffset++)
        {
            for (int xOffset = 0; xOffset < width - x; xOffset++)
            {
                if (!IsTreeAt(lines, x + xOffset, y + yOffset))
                    continue;
                if (!IsTreeAt(lines, x - yOffset, y + xOffset))
                    continue;
                if (!IsTreeAt(lines, x + xOffset - yOffset, y + yOffset + xOffset))
                    continue;
                sum++;
            }
        }

        return sum;
    }

    private static bool IsTreeAt(string[] lines, int x, int y)
    {
        if (y >= lines.Length || y < 0)
            return false;
        if (x >= lines[0].Length || x < 0)
            return false;
        return lines[y][x] == '#';
    }
}
