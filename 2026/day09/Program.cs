var lines = File.ReadAllLines("input.txt");
char[][] grid = 
    [[  .. Enumerable.Repeat('#', lines.First().Length + 2)], 
        .. lines.Select(str => $"#{str}#".ToArray()),
    [   .. Enumerable.Repeat('#', lines.First().Length + 2)]];

var right = "-LF";
var right1 = "-LF.";
var left = "-7J";
var left1 = "-7J.";
var up = "|JL";
var up1 = "|JL.";
var down = "|7F";
var down1 = "|7F.";

Dictionary<char, int> factors = new() {
    { '|', 2},
    { '-', 3},
    { 'F', 5},
    { '7', 7},
    { 'L', 11},
    { 'J', 13},
};

Dictionary<char, List<(int dr, int dc)>> offsets = new() {
    { '|' , [(-1, 0), (1, 0)] },
    { '-' , [(0, -1), (0, 1)] },
    { '7' , [(0, -1), (1, 0)] },
    { 'F' , [(0, 1), (1, 0)] },
    { 'L' , [(0, 1), (-1, 0)] },
    { 'J' , [(0, -1), (-1, 0)] },
    { '.' , [(0, -1), (0, 1), (-1, 0), (1, 0)] },
};


long solveP1(char[][] grid)
{
    bool any;
    do
    {
        any = false;
        for (int r = 1; r < grid.Length - 1; r++)
        {
            for (int c = 1; c < grid.First().Length - 1; c++)
            {
                if (grid[r][c] != '.')
                    continue;

                var valid = getValid(grid, r, c);
                if (valid.Count == 1)
                {
                    grid[r][c] = valid.First();
                    any = true;
                }
            }
        }
    }
    while (any);
    return score(grid);
}

Console.WriteLine($"P1: {solveP1(grid)}");

var initialGrid = grid.Select(arr => arr.ToArray()).ToArray();
int initialEmpty = grid.Sum(arr => arr.Count('.'));
print(grid, initialEmpty);

List<HashSet<(int r, int c)>> clusters = [];
var allEmpty = grid.SelectMany((arr, r) => arr.Select((ch, c) => (ch, r, c)))
    .Where(tp => tp.ch == '.')
    .Select(tp => (tp.r, tp.c))
    .ToHashSet();

while (allEmpty.Count > 0)
{
    var first = allEmpty.First();
    allEmpty.Remove(first);
    var cluster = findCluster(grid, first.r, first.c);
    clusters.Add(cluster);
}

Thread t = new(() =>
{
    int target = 0;
    for (int r = 0; r < grid.Length;r++)
        for (int c = 0; c < grid[0].Length; c++)
            if (grid[r][c] != '#')
                target++;

    print(grid, 0);
    var p2 = solveCluster(grid, clusters.ToArray(), 0, target);
    Console.WriteLine($"P2: {p2}");
}, 8 * 1024 * 1024);

t.Start();

long solveCluster(char[][] grid, HashSet<(int r, int c)>[] clusters, int depth, int target)
{
    if (clusters.Length == 0)
    {
        return score(grid);
    }

    var cluster = clusters.First();
    var results = new List<List<(int r, int c, char ch)>>();
    fillCluster(grid, cluster, [], results);

    foreach (var result in results)
    {
        foreach (var piece in result)
            if (isConnected([], (piece.r, piece.c), result.ToDictionary(tp => (tp.r, tp.c), tp => tp.ch), target))
                goto skip;

        foreach (var piece in result)
            grid[piece.r][piece.c] = piece.ch;

        var res = solveCluster(grid, clusters[1..], depth + 1, target);
        if (res >= 0)
            return res;
        skip:;
    }
    return -1;
}

void fillCluster(char[][] grid, HashSet<(int r, int c)> cluster,
    List<(int r, int c, char ch)> filled,
    List<List<(int r, int c, char ch)>> results)
{
    if (cluster.Count == 0)
    {
        results.Add(filled);
        return;
    }

    var curr = cluster.First();
    cluster.Remove(curr);
    foreach (var ch in getValid(grid, curr.r, curr.c))
    {
        grid[curr.r][curr.c] = ch;
        fillCluster(grid, cluster, [..filled, (curr.r, curr.c, ch)], results);
    }
    grid[curr.r][curr.c] = '.';
    cluster.Add(curr);
}

HashSet<(int r, int c)> findCluster(char[][] grid, int r, int c)
{
    HashSet<(int r, int c)> visited = [];
    Queue<(int r, int c)> queue = [];
    queue.Enqueue((r, c));
    while (queue.Count > 0)
    {
        var curr = queue.Dequeue();
        visited.Add(curr);
        foreach ((int r, int c) next in offsets['.'].Select(n => (curr.r + n.dr, curr.c + n.dc)))
            if (grid[next.r][next.c] == '.' && !visited.Contains(next))
                queue.Enqueue(next);
    }
    return visited;
}

bool isConnected(HashSet<(int r, int c)> visited, (int r, int c) curr, Dictionary<(int r, int c), char> placed, int target)
{
    var symbol = placed.ContainsKey(curr) ? placed[curr] : grid[curr.r][curr.c];
    if (symbol == '.')
        return false;

    visited.Add(curr);
    foreach (var n in offsets[symbol].Select(o => (curr.r + o.dr, curr.c + o.dc)))
        if (visited.Add(n))
            return isConnected(visited, n, placed, target);

    return visited.Count != target;
}

void print(char[][] grid, int empty)
{
    using (StreamWriter writer = new StreamWriter($"grid{empty}.txt"))
        for (int r = 1; r < grid.Length - 1; r++)
            writer.WriteLine(grid[r][1..^1]);
}

HashSet<char> getValid(char[][] grid, int r, int c)
{
    var poss = new HashSet<char>("-|LJF7");
    
    if (!right1.Contains(grid[r][c - 1]) || !left1.Contains(grid[r][c + 1]))
        poss.Remove('-');
    if (down.Contains(grid[r-1][c]) || up.Contains(grid[r+1][c]))
        poss.Remove('-');

    if (!down1.Contains(grid[r - 1][c]) || !up1.Contains(grid[r+1][c]))
        poss.Remove('|');
    if (right.Contains(grid[r][c - 1]) || left.Contains(grid[r][c + 1]))
        poss.Remove('|');

    if (!down1.Contains(grid[r - 1][c]) || !left1.Contains(grid[r][c + 1]))
        poss.Remove('L');
    if (right.Contains(grid[r][c - 1]) || up.Contains(grid[r + 1][c]))
        poss.Remove('L');

    if (!down1.Contains(grid[r - 1][c]) || !right1.Contains(grid[r][c - 1]))
        poss.Remove('J');
    if (left.Contains(grid[r][c + 1]) || up.Contains(grid[r + 1][c]))
        poss.Remove('J');

    if (!up1.Contains(grid[r + 1][c]) || !left1.Contains(grid[r][c + 1]))
        poss.Remove('F');
    if (right.Contains(grid[r][c - 1]) || down.Contains(grid[r - 1][c]))
        poss.Remove('F');

    if (!up1.Contains(grid[r + 1][c]) || !right1.Contains(grid[r][c - 1]))
        poss.Remove('7');
    if (left.Contains(grid[r][c + 1]) || down.Contains(grid[r - 1][c]))
        poss.Remove('7');

    return poss;
}


long score(char[][] grid)
{
    long res = 0;
    for (int r = 1; r < grid.Length - 1; r++)
        for (int c = 1; c < grid.First().Length - 1; c++)
            if (grid[r][c] != '.' && grid[r][c] != '#')
                res += factors[grid[r][c]] * (1 + (r - 1) + 1000 * (c - 1));
    return res;
}
