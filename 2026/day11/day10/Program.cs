var input = File.ReadAllText("input.txt").Split("\r\n\r\n")
    .Select(grid => grid.Split("\r\n").SelectMany((line, r) => line.Select((ch, c) => ((r, c), ch)))
    .ToDictionary(tp => tp.Item1, tp => tp.ch)).ToArray();

long p1 = 1;
foreach (var grid in input)
{
    p1 *= grid.Where(kvp => kvp.Value == '@').Select(kvp => kvp.Key)
        .Sum(start => findNearest(grid, start));
}
Console.WriteLine($"P1: {p1}");

int findNearest(Dictionary<(int r, int c), char> grid, (int r, int c) start)
{
    Queue<((int r, int c), int moved)> queue = [];
    queue.Enqueue((start, 0));
    HashSet<(int r, int c)> visited = [];
    while (queue.Count > 0)
    {
        ((int r, int c) curr, int moved) = queue.Dequeue();
        visited.Add(curr);
        if (grid[curr] == 'S')
            return moved;

        foreach (var move in new (int dr, int dc)[] { (0, -1), (0, 1), (-1, 0), (1, 0)})
        {
            var next = (curr.r + move.dr, curr.c + move.dc);
            if (!visited.Contains(next) && grid[next] != '#')
                queue.Enqueue((next, moved + 1));
        }
    }
    throw new();
}