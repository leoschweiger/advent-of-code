public static class Methods
{
    public static long GetPartOne(string[] lines)
    {
        long sum = 0;

        List<List<string>> list = new();

        foreach (var line in lines)
        {
            List<string> lineSpit = new();
            foreach (var item in line.Split(' '))
            {
                if (item != "")
                    lineSpit.Add(item);
            }
            list.Add(lineSpit);
        }

        for (int i = 0; i < list[0].Count; i++)
        {
            string op = list[list.Count - 1][i];
            List<long> values = new();

            for (int j = 0; j < list.Count - 1; j++)
            {
                values.Add(long.Parse(list[j][i]));
            }
            sum += Operate(values, op);
        }

        return sum;
    }

    public static long GetPartTwo(string[] lines)
    {
        long sum = 0;

        List<long> values = new();
        string operation = "";
        for (int i = 0; i < lines[0].Length; i++)
        {
            var val = ColumnToLong(lines, i, out bool end, out string op);
            if (op == "*" || op == "+")
                operation = op;
            if (!end)
                values.Add(val);
            else
            {
                System.Console.WriteLine(Operate(values, operation));
                sum += Operate(values, operation);
                values = new();
                operation = "";
            }
        }

        return sum;
    }

    private static long Operate(List<long> values, string op)
    {
        long result = op == "*" ? 1 : 0;

        foreach (var value in values)
        {
            if (op == "*")
                result *= value;
            if (op == "+")
                result += value;
        }
        return result;
    }

    private static long ColumnToLong(
        string[] lines,
        int column,
        out bool endOfOperation,
        out string operation
    )
    {
        string resultString = "";
        operation = lines[lines.Length - 1][column].ToString();

        endOfOperation = false;
        foreach (var line in lines)
        {
            if (line == lines[lines.Length - 1])
            {
                continue;
            }
            resultString += line[column];
        }
        if (resultString.Replace(" ", "") == "")
        {
            endOfOperation = true;
            return -1;
        }

        return long.Parse(resultString);
    }
}
