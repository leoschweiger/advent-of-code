public static class Methods
{
    public static long GetPartOne(string[] lines)
    {
        var occurances = GetOccurancesDictionaryFromInput(lines);
        var sorted = occurances.OrderBy(o => o.Value).Reverse().ToDictionary();
        return GetFactorOfFirstNElements(sorted, 3);
    }

    public static long GetPartTwo(string[] lines)
    {
        var occurances = GetOccurancesDictionaryFromInput(lines);
        var sorted = occurances.OrderBy(o => o.Value).ToDictionary();
        return GetFactorOfFirstNElements(sorted, 3);
    }

    private static long GetFactorOfFirstNElements(Dictionary<long, long> sorted, long counter)
    {
        long sum = 1;
        foreach (var item in sorted)
        {
            sum *= item.Key;
            counter--;
            if (counter == 0)
                break;
        }
        return sum;
    }

    private static Dictionary<long, long> GetOccurancesDictionaryFromInput(string[] lines)
    {
        Dictionary<long, long> occurances = new();
        foreach (var line in lines)
        {
            var value = long.Parse(line);
            if (occurances.TryGetValue(value, out var count))
                occurances[value] = count + 1;
            else
                occurances[value] = 1;
        }
        return occurances;
    }
}
