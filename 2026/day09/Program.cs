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

int initialEmpty = grid.Sum(arr => arr.Count('.'));
//(int r, int c) = (0,0);
//for (r = 1; r < grid.Length - 1; r++)
//    for (c = 1; c < grid.First().Length - 1; c++)
//        if (grid[r][c] != '.' && grid[r][c] != '#')
//            goto foundFirstEmpty;
//foundFirstEmpty:;

////find a non empty neighbour to start from so we can follow a particular direction
//var firstNonEmpty = neighbours(grid[r][c]).First(n => !"#.".Contains(grid[n.r][n.c]));
//var direction = (r - firstNonEmpty.r, c - firstNonEmpty.c);



//F-7#F7
//L.....
//F..JF.
//L..7..
//F.....
//L-J#LJ

//var p2 = solve2(grid, (1, 1), (2,1), emptyCount);
//Console.WriteLine(p2);

//curr is what we are considering, it can be empty or not
//direction is the direction we are going in
Stack<((int r, int c) curr, (int r, int c) last, char[][] grid, int emptyCount)> stack = [];
stack.Push(((1, 1), (2, 1), grid, initialEmpty));

solve2();
void solve2()
{
    while (stack.Count > 0)
    {
        ((int r, int c) curr, (int r, int c) last, char[][] grid, int emptyCount) = stack.Pop();
        if (emptyCount == 0)
        {
            Console.WriteLine(score(grid));
            break;
        }

        bool currIsEmpty = grid[curr.r][curr.c] == '.';
        if (currIsEmpty)
        {
            //try all symbols that are valid
            var poss = getValid(grid, curr.r, curr.c);
            foreach (var ch in poss)
            {
                //and keep moving away from where we have just come from
                foreach (var d in neighbours(ch))
                {
                    (int r, int c) next = (curr.r + d.dr, curr.c + d.dc);
                    if (next == last)
                        continue;

                    //NEED TO CHECK WE HAVEN'T SEEN THIS
                    if (grid[next.r][next.c] != '.')
                        continue;

                    var gridCopy = grid.Select(arr => arr.ToArray()).ToArray();
                    gridCopy[curr.r][curr.c] = ch;
                    stack.Push((next, curr, gridCopy, emptyCount - 1));
                }
            }
        }
        else
        {
            //follow the current symbol
            foreach (var d in neighbours(grid[curr.r][curr.c]))
            {
                var next = (curr.r + d.dr, curr.c + d.dc);
                if (next == last)
                    continue;

                stack.Push((next, curr, grid, emptyCount));
            }
        }
    }
}

List<(int dr, int dc)> neighbours(char ch) => ch switch {
    '|' => [(-1, 0), (1, 0)],
    '-' => [(0, -1), (0, 1)],
    '7' => [(0, -1), (1, 0)],
    'F' => [(0, 1), (1, 0)],
    'L' => [(0, 1), (-1, 0)],
    'J' => [(0, -1), (-1, 0)],
};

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