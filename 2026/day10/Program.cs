using System.Diagnostics;

var input = File.ReadAllText("input.txt").Split("\r\n\r\n")
    .Select(grid => grid.Split("\r\n").SelectMany((line, r) => line.Select((ch, c) => ((r, c), ch)))
    .ToDictionary(tp => tp.Item1, tp => tp.ch)).ToArray();

(int r, int c)[] find(Dictionary<(int r, int c), char> grid, char find) =>
    grid.Where(kvp => kvp.Value == find).Select(kvp => kvp.Key).ToArray();

var moves = new (int dr, int dc)[] { (0, -1), (0, 1), (-1, 0), (1, 0) };

Stopwatch watch = Stopwatch.StartNew();
long p1 = input.Aggregate(1, (s, grid) => 
        s * find(grid, 'S').Zip(find(grid, '@')).Sum(tp => distances(grid, tp.First)[tp.Second]));

Console.WriteLine($"P1: {p1} in {watch.ElapsedMilliseconds}ms");

long p2 = input.Aggregate(1, (s, grid) => 
        s * findNearest(grid, find(grid, 'S').Select(tp => distances(grid, tp)).ToArray(), find(grid, '@')));

Console.WriteLine($"P2: {p2} in {watch.ElapsedMilliseconds}ms");

Dictionary<(int r, int c), int> distances(Dictionary<(int r, int c), char> grid, (int r, int c) end)
{
    Dictionary<(int r, int c), int> distances = [];
    Queue <((int r, int c), int moved)> queue = [];
    queue.Enqueue((end, 0));
    distances[end] = 0;

    while (queue.Count > 0)
    {
        ((int r, int c) curr, int moved) = queue.Dequeue();
        distances[curr] = moved;

        foreach (var move in moves)
        {
            var next = (curr.r + move.dr, curr.c + move.dc);
            if (grid[next] != '#' && !distances.ContainsKey(next))
                queue.Enqueue((next, moved + 1));
        }
    }
    return distances;
}

int findNearest(Dictionary<(int r, int c), char> grid, Dictionary<(int r, int c), int>[] distances, (int r, int c)[] starts)
{
    //we prioritise by the min. distance any of our items can reach the shelter by
    //the global min is the max of all movers
    int min((int r, int c)[] key)
    {
        int max = int.MinValue;
        for (int i = 0; i < distances.Length; i++)
            max = Math.Max(max, distances[i][key[i]]);
        return max;
    }

    PriorityQueue<((int r, int c)[] key, int moved), int > queue = new([((starts, 0), min(starts))]);
    HashSet<(int r, int c)[]> visited = new(new Compare());
    while (queue.TryDequeue(out ((int r, int c)[] pos, int moved) curr, out int minDistance))
    {
        visited.Add(curr.pos);
        if (curr.pos.All(c => grid[c] == 'S'))
            return curr.moved;

        foreach (var move in moves)
        {
            var next = curr.pos.Select( 
                c => (c.r + move.dr, c.c + move.dc) switch { 
                var n => grid[n] != '#' ? n : c }).ToArray();

            if (!visited.Contains(next))
                queue.Enqueue((next, curr.moved + 1), curr.moved + min(next));
        }
    }
    throw new();
}

public class Compare : IEqualityComparer<(int r, int c)[]>
{
    public bool Equals((int r, int c)[] x, (int r, int c)[] y) => x.SequenceEqual(y);
    public int GetHashCode((int r, int c)[] obj) => obj.Aggregate(0, (i1, i2) => i1 ^= i2.GetHashCode());
}