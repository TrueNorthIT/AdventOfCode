var lines = File.ReadAllLines("example.txt");
char[][] grid = [Enumerable.Repeat('#', lines.First().Length + 2).ToArray(), .. lines.Select(str => $"X{str}X".ToArray()), Enumerable.Repeat('#', lines.First().Length + 2).ToArray()];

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

using (StreamWriter writer = new StreamWriter("grid.txt"))
{
    foreach (var arr in grid)
    {
        writer.WriteLine(String.Join("", arr));
    }
}

Dictionary<char, List<(int dr, int dc)>> neighbours = new() {
    { '|' , [(-1, 0), (1, 0)] },
    { '-' , [(0, -1), (0, 1)] },
    { '7' , [(0, -1), (1, 0)] },
    { 'F' , [(0, 1), (1, 0)] },
    { 'L' , [(0, 1), (-1, 0)] },
    { 'J' , [(0, -1), (-1, 0)] },
};

//F-7#F7
//L.....
//F..JF.
//L..7..
//F.....
//L-J#LJ

//(4,6), (4,7)
//..........
//.|.F..|...
//..|....-..
//...L.F-..J
//L...#...-.
//.....-...|
//..7#L..|..
//|.........
//..||..-.-.
//..........

//real
//(2,1) (2,2)


int initialEmpty = grid.Sum(arr => arr.Count('.'));
HashSet<(int r, int c)> visited = [];
int best = int.MaxValue;
Thread t = new Thread(() => {

    var p2 = solve2((1, 2), (1, 1), initialEmpty);
    //var p2 = solve2((2, 1), (2, 2), initialEmpty);
    Console.WriteLine($"P2: {p2}");
}, 8 * 1024 * 1024);

t.Start();

long solve2((int r, int c) curr, (int r, int c) last, int emptyCount)
{
    if (emptyCount < best)
    {
        best = emptyCount;
        Console.WriteLine(best);
    }
    visited.Add(curr);
    var was = grid[curr.r][curr.c];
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
            //and keep moving away from where we have just come from
            //List<((int r, int c), char ch)> nexts = [];
            foreach (var d in neighbours[ch])
            {
                (int r, int c) next = (curr.r + d.dr, curr.c + d.dc);
                if (next == last)
                    continue;
                if (visited.Contains(next))
                    continue;

                //nexts.Add((next, ch));
                grid[curr.r][curr.c] = ch;

                //check if placing this has made any adjacent .'s impossible to fill
                //if (grid[next.r - 1][next.c] == '.' && getValid(grid, next.r - 1, next.c).Count == 0)
                //    continue;
                //if (grid[next.r + 1][next.c] == '.' && getValid(grid, next.r + 1, next.c).Count == 0)
                //    continue;
                //if (grid[next.r][next.c - 1] == '.' && getValid(grid, next.r, next.c - 1).Count == 0)
                //    continue;
                //if (grid[next.r][next.c + 1] == '.' && getValid(grid, next.r, next.c + 1).Count == 0)
                //    continue;

                var res = solve2(next, curr, emptyCount - 1);
                if (res != -1)
                    return res;
            }
        }
    }
    else
    {
        //follow the current symbol
        foreach (var d in neighbours[grid[curr.r][curr.c]])
        {
            var next = (curr.r + d.dr, curr.c + d.dc);
            if (next == last)
                continue;

            if (visited.Contains(next))
                continue;

            var res = solve2(next, curr, emptyCount);
            if (res != -1)
                return res;
        }
    }
    //this path is invalid
    //reset our grid
    //mark this node as not visited
    //and bubble back up
    grid[curr.r][curr.c] = was;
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