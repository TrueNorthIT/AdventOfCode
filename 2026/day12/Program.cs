Dictionary<char, (string[] zoom, string[] map)> input =
    File.ReadAllText("input.txt").Split("\r\n\r\n")
            .Index().GroupBy(tp => tp.Index / 3, tp => tp.Item).ToDictionary(
                arr => arr.First()[6],
                arr => (arr.Skip(1).First().Split("\r\n").ToArray(),
                        arr.Skip(2).First().Split("\r\n").ToArray()));

//cache returns the shortest distance between all boundary points
Dictionary<(char room, int depth), Dictionary<Point, Dictionary<Point, long>>> cache = [];

var startDepth = 0;
var C = Math.Pow(input.First().Value.zoom.Length, 10 - startDepth);
var results = solve('T', startDepth);

var p2 = results.Where(kvp => kvp.Key.c == 0).SelectMany(
        kvp => kvp.Value.Where(tp => tp.Key.c == C - 1)
            .Select(tp => (from: kvp.Key, to: tp.Key, distance: tp.Value))).MinBy(tp => tp.distance);

Console.WriteLine($"From {p2.Item1} to {p2.Item2} in {p2.distance}");

Dictionary<Point, Dictionary<Point,long>> solve(char room, int depth)
{
    if (!cache.TryAdd((room, depth), []))
        return cache[(room, depth)];

    long S = input[room].map.Length;
    var G = (long)Math.Pow(S, 10 - depth);

    if (depth == 9)
    {
        //doors are fixed at this depth
        Point[] doors = [   new(S / 2, 0), new(S / 2, S - 1),
                            new(0, S / 2), new(S - 1, S / 2) ];

        //start a dfs each of the doors
        //add the distance between all reachable pairs
        foreach (var door in doors)
        {
            Queue<(Point point, int distance)> queue = new([(door, 0)]);
            HashSet<Point> visited = [];
            while (queue.Count > 0)
            {
                var curr = queue.Dequeue();
                visited.Add(curr.point);
                if (door != curr.point && doors.Contains(curr.point))
                {
                    if (!cache[(room, depth)].ContainsKey(door))
                        cache[(room, depth)][door] = [];

                    cache[(room, depth)][door].Add(curr.point, curr.distance);

                }

                foreach (var os in new Point[] { new(0, -1), new(0, 1), new(-1, 0), new(1, 0)})
                {
                    var n = add(curr.point, os);
                    if (    n.r >= 0 && n.r < S
                            &&  n.c >= 0 && n.c < S
                            &&  input[room].map[n.r][(int)n.c] == '.'
                            &&  !visited.Contains(n))
                        queue.Enqueue((n, curr.distance + 1));
                }
            }
        }
    }
    else
    {
        HashSet<Point> doors =
            Enumerable.Range(0, (int) S).SelectMany( n => new Point[] { new (n, 0), new (n, S - 1), new (0, n), new (S - 1, n) })
            .Where(p => p.r == 0 || (p.r == S - 1) || p.c == 0 || (p.c == S - 1)).ToArray()
            .SelectMany(p => solve(input[room].zoom[p.r][(int)p.c], depth + 1)
                .Select(k => add(k.Key,mult(p, G / S)))
                .Where(k => k.r == 0 || k.r == G - 1 || k.c == 0 || k.c == G - 1))
            .ToHashSet();

        //start a dfs each of the doors
        //add the distance between all reachable pairs
        foreach (var door in doors)
        {
            //door is already scaled
            //queue up a move to that point
            PriorityQueue<Point, long> queue = new([(door, 0)]);
            Dictionary<Point, long> visited = [];
            while (queue.TryDequeue(out Point curr, out long distance))
            {
                visited[curr] = distance;
                if (door != curr && doors.Contains(curr))
                {
                    //we have an edge to edge location to keep
                    if (!cache[(room, depth)].ContainsKey(door))
                        cache[(room, depth)][door] = [];

                    if (!cache[(room, depth)][door].ContainsKey(curr))
                        cache[(room, depth)][door].Add(curr, distance);

                    continue;
                }

                var id = div(curr, G / S);
                var id1 = mod(curr, G / S);
                if (solve(input[room].zoom[id.r][(int)id.c], depth + 1).ContainsKey(id1))
                {
                    foreach (var i in solve(input[room].zoom[id.r][(int)id.c], depth + 1)[id1])
                    {
                        var toScaled = add(i.Key, mult(new(id.r, id.c), G / S));
                        if (!visited.ContainsKey(toScaled))
                            queue.Enqueue(toScaled, distance + i.Value);
                    }
                }
                //and try moving to any doors on the next grid over
                var adj = adjacent(curr,S);
                //can never go out of the bounds of our current grid
                if (adj.r >= 0 && adj.c >= 0 && adj.r < G && adj.c < G
                    && !visited.ContainsKey(adj))
                    queue.Enqueue(adj, distance + 1);
            }
        }
    }
    return cache[(room, depth)];
}

Point adjacent(Point door, long S) {
    Point ext;
    if (door.r % S == (S / 2))
        if (door.c % S == 0)
            ext = new(door.r, door.c - 1);
        else if (door.c % S == S - 1)
            ext = new(door.r, door.c + 1);
        else throw new();
    else if (door.c % S == (S / 2))
        if (door.r % S == 0)
            ext = new(door.r - 1, door.c);
        else if (door.r % S == S - 1)
            ext = new(door.r + 1, door.c);
        else throw new();
    else throw new();
    return ext;
}

Point mod(Point p, long o) => new Point(p.r % o, p.c % o);
Point div(Point p, long o) => new Point(p.r / o, p.c / o);
Point mult(Point p, long o) => new Point(o * p.r, o * p.c);
Point add(Point p1, Point p2) => new Point(p1.r + p2.r, p1.c + p2.c); 
record struct Point(long r, long c);