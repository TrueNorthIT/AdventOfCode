//find the 4 corners
bool example = false;
var input = File.ReadAllLines(example ? "example.txt" : "input.txt");
var graph = new Dictionary<int, HashSet<int>>();
foreach (var line in input)
{
    var sp = line.Split('-');
    var tos = sp[1].Split(',').Select(int.Parse).ToArray();
    var from = int.Parse(sp[0]);
    if (!graph.ContainsKey(from))
        graph[from] = [];
    graph[from].UnionWith(tos);

    foreach (var to in tos)
    {
        if (!graph.ContainsKey(to))
            graph[to] = [];
        graph[to].Add(from);
    }
}

var corners = graph.Where(kvp => kvp.Value.Count == 2).Select(kvp => kvp.Key).ToArray();

var N = (int) Math.Sqrt(graph.Count) - 1;
//centre is N away from all corners

//floyd-warshall would be a lot faster for finding all pairs shortest paths
//but BFS starting from every node is simpler and quick enough
var paths = graph.Keys.ToDictionary(i => i, i => new Dictionary<int, int>() {{ i, 0 } });
foreach (var node in paths.Keys)
{
    Queue<(int node, int dist)> next = [];
    foreach (var i in graph[node])
        next.Enqueue((i,0));

    while (next.Any())
    {
        (var i, var d) = next.Dequeue();
        if (paths[node].ContainsKey(i))
            continue;

        paths[node][i] = d + 1;
        foreach (var n in graph[i])
            next.Enqueue((n, d + 1));
    }
}

var middle = 
    paths[corners[0]].Where(kvp => kvp.Value == N).Select(kvp => kvp.Key).Intersect(
        paths[corners[1]].Where(kvp => kvp.Value == N).Select(kvp => kvp.Key).Intersect(
            paths[corners[2]].Where(kvp => kvp.Value == N).Select(kvp => kvp.Key).Intersect(
                paths[corners[3]].Where(kvp => kvp.Value == N).Select(kvp => kvp.Key)))).ToArray();

Console.WriteLine(middle.Single());

//part 2
//choose one corner as top left and find its opposite
//the orientation is arbitrary
//once we have those fill in each light by finding its manhattan distance from the corners
var corner1 = corners[0];
var corner4 = paths[corners[0]].MaxBy(kvp => kvp.Value).Key;
var others = corners.Skip(1).Where(c => c != corner4).ToArray();
var corner2 = others[0];
var corner3 = others[1];

var grid = new Dictionary<int, (int r, int c)> {
    [corner1] = (0, 0),
    [corner2] = (0, N),
    [corner3] = (N, 0),
    [corner4] = (N, N)
};

//we have our corners on the grid
//we can place the others by finding the points with the correct distance from each corner
for (int r = 0; r <= N; r++)
{
    for (int c = 0; c <= N; c++)
    {
        var dc1 = (r - 0) + (c - 0);
        var dc2 = (r - 0) + (N - c);
        var dc3 = (N - r) + (c - 0);
        var dc4 = (N - r) + (N - c);

        grid[paths[corner1].Where(kvp => kvp.Value == dc1).Select(kvp => kvp.Key).Intersect(
                paths[corner2].Where(kvp => kvp.Value == dc2).Select(kvp => kvp.Key).Intersect(
                    paths[corner3].Where(kvp => kvp.Value == dc3).Select(kvp => kvp.Key).Intersect(
                        paths[corner4].Where(kvp => kvp.Value == dc4).Select(kvp => kvp.Key)))).Single()]
            = (r, c);
    }
}

//we only have to consider two options, transposed or not
//only one option will be consistent with the points given
//find which it is, then work out the deltas between points and calculate where our target point
var pinned = example
    ? new Dictionary<int, (int r, int c)>() { { 1, (11, 20) }, { 2, (10, 22) }, { 3, (12, 20) } }
    : new Dictionary<int, (int r, int c)>() { { 1, (47, 30) }, { 2, (29, 59) }, { 3, (56, 35) } };

List<int> rc_r = [];
List<int> cr_r = [];
List<int> rc_c = [];
List<int> cr_c = [];

foreach (var pin1 in pinned)
    foreach (var pin2 in pinned)
    {
        if (pin1.Key == pin2.Key)
            continue;

        var (r1, c1) = grid[pin1.Key];
        var (r2, c2) = grid[pin2.Key];
        if (r1 != r2)
        {
            var dr_rc = (pin1.Value.r - pin2.Value.r) / (r1 - r2);
            rc_r.Add(dr_rc);
            var dr_cr = (pin1.Value.c - pin2.Value.c) / (r1 - r2);
            cr_r.Add(dr_cr);
        }
        if (c1 != c2)
        {
            var dc_rc = (pin1.Value.c - pin2.Value.c) / (c1 - c2);
            rc_c.Add(dc_rc);
            var dc_cr = (pin1.Value.r - pin2.Value.r) / (c1 - c2);
            cr_c.Add(dc_cr);
        }
    }

//check which orientation is valid, if it is cr then transpose the grid
int dr, dc;
if (cr_r.Distinct().Count() == 1)
{
    grid = grid.ToDictionary(kvp => kvp.Key, kvp => (kvp.Value.c, kvp.Value.r));
    dr = cr_r[0];
    dc = cr_c[0];
}
else
{
    dr = rc_r[0];
    dc = rc_c[0];
}

(int r, int c) target = grid[example ? 7 : 2026];
int pr = pinned.First().Value.r + (target.r - grid[pinned.First().Key].r) * dr;
int pc = pinned.First().Value.c + (target.c - grid[pinned.First().Key].c) * dc;

Console.WriteLine((pr,pc));