//find the 4 corners
var input = File.ReadAllLines("input.txt");
var grid = new Dictionary<int, HashSet<int>>();
foreach (var line in input)
{
    var sp = line.Split('-');
    var tos = sp[1].Split(',').Select(int.Parse).ToArray();
    var from = int.Parse(sp[0]);
    if (!grid.ContainsKey(from))
        grid[from] = [];
    grid[from].UnionWith(tos);

    foreach (var to in tos)
    {
        if (!grid.ContainsKey(to))
            grid[to] = [];
        grid[to].Add(from);
    }
}

var corners = grid.Where(kvp => kvp.Value.Count == 2).Select(kvp => kvp.Key).ToArray();

var N = Math.Sqrt(grid.Count) - 1;
//centre is N away from all corners

var paths = corners.ToDictionary(corner => corner, _ => new Dictionary<int, int>());
foreach (var corner in corners)
{
    Queue<(int node, int dist)> next = [];
    foreach (var i in grid[corner])
        next.Enqueue((i,0));

    while (next.Any())
    {
        (var i, var d) = next.Dequeue();
        if (paths[corner].ContainsKey(i))
            continue;

        paths[corner][i] = d + 1;
        foreach (var n in grid[i])
            next.Enqueue((n, d + 1));
    }
}

var middle = 
    paths[corners[0]].Where(kvp => kvp.Value == N).Select(kvp => kvp.Key).Intersect(
        paths[corners[1]].Where(kvp => kvp.Value == N).Select(kvp => kvp.Key).Intersect(
            paths[corners[2]].Where(kvp => kvp.Value == N).Select(kvp => kvp.Key).Intersect(
                paths[corners[3]].Where(kvp => kvp.Value == N).Select(kvp => kvp.Key)))).ToArray();

Console.WriteLine(middle.Single());