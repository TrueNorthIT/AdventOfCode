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


long solve(char[][] grid)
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

Console.WriteLine($"P1: {solve(grid)}");

Dictionary<char, List<(int dr, int dc)>> offsets = new() {
    { '|' , [(-1, 0), (1, 0)] },
    { '-' , [(0, -1), (0, 1)] },
    { '7' , [(0, -1), (1, 0)] },
    { 'F' , [(0, 1), (1, 0)] },
    { 'L' , [(0, 1), (-1, 0)] },
    { 'J' , [(0, -1), (-1, 0)] },
    { '.' , [(0, -1), (0, 1), (-1, 0), (1, 0)] },
};

void print(char[][] grid, char[][] initial, int empty)
{
    using (StreamWriter writer = new StreamWriter($"grid{empty}.txt"))
    {
        for (int r = 1; r < grid.Length; r++)
        {
            for (int c = 1; c < grid[0].Length; c++)
            {
                if (initial[r][c] == '.' && grid[r][c] != '.')
                {
                    writer.Write('O');
                }
                else
                {
                    writer.Write(grid[r][c]);
                }
            }
            writer.WriteLine();
        }
    }
}

var initialGrid = grid.Select(arr => arr.ToArray()).ToArray();
int initialEmpty = grid.Sum(arr => arr.Count('.'));
print(grid, initialGrid, initialEmpty);

int count = 0;
HashSet<(int r, int c)> visited = [];
int best = int.MaxValue;
Thread t = new (() => {
    //var start = (1, 1);
    var start = (3, 11);
    visited.Add(start);
    var p2 = solve2(start, initialEmpty);
    //var p2 = solve2(start, initialEmpty);
    Console.WriteLine($"P2: {p2}");
}, 8 * 1024 * 1024);

t.Start();

long solve2((int r, int c) curr, int emptyCount)
{
    count++;
    if (emptyCount < best)
    {
        print(grid, initialGrid, emptyCount);
        best = emptyCount;
        Console.WriteLine(best);
    }
    print(grid, initialGrid, 9999999);
    visited.Add(curr);
    if (emptyCount == 0)
    {
        return score(grid);
    }

    bool currIsEmpty = grid[curr.r][curr.c] == '.';
    if (currIsEmpty)
    {
        //try all symbols that are valid
        var poss = getValid(grid, curr.r, curr.c);
        foreach (var ch in poss)
        {
            grid[curr.r][curr.c] = ch;
            foreach (var d in offsets[ch])
            {
                (int r, int c) next = (curr.r + d.dr, curr.c + d.dc);
                if (visited.Contains(next))
                    continue;

                  var res = solve2(next, emptyCount - 1);
                if (res >= 0)
                    return res;
            }
            grid[curr.r][curr.c] = '.';
        }
    }
    else
    {
        //follow the current symbol
        foreach (var d in offsets[grid[curr.r][curr.c]])
        {
            var next = (curr.r + d.dr, curr.c + d.dc);
            if (visited.Contains(next))
                continue;

            var res = solve2(next, emptyCount);
            if (res >= 0)
                return res;
        }
    }

    //we've exhausted this path completely we have tried every valid symbol while we were here
    visited.Remove(curr);
    return -1;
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
    {
        for (int c = 1; c < grid.First().Length - 1; c++)
        {
            if (grid[r][c] != '.' && grid[r][c] != '#')
            {
                res += factors[grid[r][c]] * (1 + (r - 1) + 1000 * (c - 1));
            }
        }
    }
    return res;
}