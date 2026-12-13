using System.Collections.Concurrent;

Dictionary<char, (string[] zoom, string[] map)> input =
    File.ReadAllText("input.txt").Split("\r\n\r\n")
        .Index().GroupBy(tp => tp.Index / 3, tp => tp.Item).ToDictionary(
            arr => arr.First()[6],
            arr => (arr.Skip(1).First().Split("\r\n").ToArray(),
                    arr.Skip(2).First().Split("\r\n").ToArray()));

//cache returns the shortest distance from an outer door on a given level to any other outer door
ConcurrentDictionary<(char room, int depth, Point door), List<(Point p, long d)>> cache = [];

var watch = System.Diagnostics.Stopwatch.StartNew();
var startDepth = 0;
var C = (long) Math.Pow(input.First().Value.zoom.Length, 10 - startDepth);

//exploit the fact the input has a clear pattern by only conisdering the middle as a starting door
//the general case we solved first you just have to retrieve the possible doors
//in each step by recursively looking at depth d+1
var p2 = solve('T', startDepth, new(C / 2, 0));
Console.WriteLine($"{p2 .Where(r => r.end.c == C - 1).MinBy(r => r.dist)} in {watch.ElapsedMilliseconds}ms");

List<(Point end,long dist)> solve(char room, int depth, Point door)
{
    if (!cache.TryAdd((room, depth, door), []))
        return cache[(room, depth, door)];

    int S = input[room].map.Length;
    long G = (long)Math.Pow(S, 10 - depth);

    PriorityQueue<Point, long> queue = new([(door, 0)]);
    HashSet<Point> visited = [];
    while (queue.TryDequeue(out Point curr, out long distance))
    {
        if (!visited.Add(curr))
            continue;

        if (door != curr && isEdge(curr, G))
            cache[(room, depth, door)].Add((curr, distance));
        else
            queue.EnqueueRange(depth switch { 
                9 =>    moves(curr).Where(move => input[room].map[move.r][(int)move.c] switch { var map =>
                            inBound(move, S) && map == '.' })
                        .Select(p => (p, distance + 1)),
                _ =>    div(curr, G / S) switch { var id => 
                        input[room].zoom[id.r][(int)id.c] switch { var zoom =>
                            solve(zoom, depth + 1, mod(curr, G / S)).Select(i =>
                                (add(i.end, mult(id, G / S)), distance + i.dist))
                        .Concat(
                            adjacent(curr, S) switch { var adj
                                when inBound(adj, G) => [(adj, distance + 1)],
                                _ => []
                    })}}});
    }

    Console.WriteLine($"Solved for depth {depth}, room {room}, found {cache[(room, depth, door)].Count} entries and exits in {watch.ElapsedMilliseconds}ms");
    return cache[(room, depth, door)];
}

Point adjacent(Point door, long S) {
if (door.r % S == (S / 2))
    if (door.c % S == 0)
        return new(door.r, door.c - 1);
    else
        return new(door.r, door.c + 1);
else
    if (door.r % S == 0)
        return new(door.r - 1, door.c);
    else
        return new(door.r + 1, door.c);
}

bool isEdge(Point p, long G) => p.r == 0 || p.r == G - 1 || p.c == 0 || p.c == G - 1;
bool inBound(Point p, long B) => p.r >= 0 && p.r < B && p.c >= 0 && p.c < B;
IEnumerable<Point> moves(Point c) => new Point[] { new(0, -1), new(0, 1), new(-1, 0), new(1, 0) }.Select(o => add(c, o));
Point mod(Point p, long o) => new(p.r % o, p.c % o);
Point div(Point p, long o) => new(p.r / o, p.c / o);
Point mult(Point p, long o) => new(o * p.r, o * p.c);
Point add(Point p1, Point p2) => new(p1.r + p2.r, p1.c + p2.c);
record struct Point(long r, long c);