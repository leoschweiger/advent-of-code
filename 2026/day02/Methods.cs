public static class Methods
{
    const string ORDER = "roygbv";

    public static long GetPartOne(string[] lines)
    {
        var waypoints = ParseInput(lines);
        var queue = PrepareQueue();

        long sum = 0;
        while (waypoints.Count > 0)
        {
            if (queue.Count < ORDER.Length)
                AppendOrder(queue);

            if (queue.Dequeue() == waypoints.First())
                waypoints.RemoveAt(0);

            sum++;
        }
        return sum;
    }

    public static long GetPartTwo(string[] lines)
    {
        var waypoints = ParseInput(lines);
        var queue = PrepareQueue();

        char current = 'r';
        long sum = 0;
        while (waypoints.Count > 0)
        {
            if (queue.Count < ORDER.Length)
                AppendOrder(queue);

            waypoints = waypoints.OrderBy(instruction => Distance(current, instruction)).ToList();

            if (queue.Dequeue() == waypoints.First())
                waypoints.RemoveAt(0);

            sum++;
        }
        return sum;
    }

    private static List<char> ParseInput(string[] lines)
    {
        var waypoints = new List<char>();
        foreach (var c in lines[0])
            waypoints.Add(c);
        return waypoints;
    }

    private static Queue<char> PrepareQueue()
    {
        var queue = new Queue<char>();
        AppendOrder(queue);
        queue.Dequeue();
        return queue;
    }

    private static void AppendOrder(Queue<char> queue)
    {
        for (int i = 0; i < ORDER.Length; i++)
            queue.Enqueue(ORDER[i]);
    }

    public static int Distance(char current, char compare)
    {
        var currentIndex = ORDER.IndexOf(current);
        var compareIndex = ORDER.IndexOf(compare);
        var distance = compareIndex - currentIndex;
        if (distance <= 0)
            distance += ORDER.Length;
        return -distance;
    }
}
