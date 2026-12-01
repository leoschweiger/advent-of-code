public static class Methods
{
    public static long GetPartOne(string[] lines)
    {
        long sum = 0;

        List<int> beams = new();
        for (int i = 0; i < lines[0].Length; i++)
            if (lines[0][i] == 'S')
                beams.Add(i);

        foreach (var line in lines)
        {
            List<int> newBeams = new();
            foreach (var beam in beams)
            {
                if (line[beam] == '^')
                {
                    if (!newBeams.Contains(beam - 1))
                        newBeams.Add(beam - 1);
                    if (!newBeams.Contains(beam + 1))
                        newBeams.Add(beam + 1);
                    sum++;
                }
                else
                {
                    if (!newBeams.Contains(beam))
                        newBeams.Add(beam);
                }
            }
            beams = newBeams;
        }

        return sum;
    }

    public static long GetPartTwo(string[] lines)
    {
        long sum = 0;

        foreach (var line in lines)
        {
            //
        }

        return sum;
    }
}
