using System.Diagnostics;
var lines = File.ReadAllLines("input.txt");
(int R, int C) = (lines.Length + 2, lines[0].Length + 2);
char[,] parse()
{
    char[,] grid = new char[lines.Length + 2, lines[0].Length + 2];
    for (int r = 0; r < lines.Length; r++)
        for (int c = 0; c < lines[0].Length; c++)
            grid[r + 1, c + 1] = lines[r][c] == '#' ? (char)0 : lines[r][c];
    return grid;
}

const int RPACK = 1 << 16;
Point[,] ends = new Point[R,C];

int factors(char ch) => ch switch {
      '|' => 2, '-' => 3, 'F' => 5, '7' => 7, 'L' => 11, 'J' => 13,
};
  
string[,,,] valid = new string[8, 8, 8, 8];

Thread t = new(() =>
{
    Stopwatch watch = Stopwatch.StartNew();
    char[,] grid = null;
    for (int i = 0; i < 100; i++)
    {
        grid = parse();
        fillValidTable();
        Console.WriteLine($"Filled valid table in {watch.ElapsedMilliseconds}ms");
        Console.WriteLine($"P1: {solveP1(grid)} at {watch.ElapsedMilliseconds}ms");
        buildChains(grid);
        Console.WriteLine($"Built chains in {watch.ElapsedMilliseconds}ms");
        var solveOrder = findInClusterOrder(grid);
        Console.WriteLine($"Found cluster order at {watch.ElapsedMilliseconds}ms");
        var p2 = solveChains(grid, solveOrder);
        Console.WriteLine($"P2 answer {p2} at {watch.ElapsedMilliseconds}ms");
    }
    Console.WriteLine($"Average solve time {watch.ElapsedMilliseconds / 100}ms");
    print(grid, "solved");
}, 4 * 1024 * 1024);
t.Start();

long solveP1(char[,] grid)
{
    bool any;
    do
    {
        any = false;
        for (int r = 1; r < R - 1; r++)
        {
            for (int c = 1; c < C - 1; c++)
            {
                if (grid[r,c] != '.')
                    continue;

                var valid = getValidFromTable(grid, r, c);
                if (valid.Length == 1)
                {
                    grid[r,c] = valid[0];
                    any = true;
                }
            }
        }
    }
    while (any);
    return score(grid);
}

void buildChains(char[,] grid)
{
    HashSet<Point> endsToVisit = [];
    for (int r = 0; r < R; r++)
        for (int c = 0; c < C; c++)
            if (grid[r, c] != 0 && grid[r, c] != '.' 
                    && adjacent(grid[r, c], Point.Create(r, c)) is (var o1, var o2)
                    && (grid[o1.r, o1.c] == '.' || grid[o2.r, o2.c] == '.'))
                endsToVisit.Add(Point.Create(r, c));

    while (endsToVisit.Count > 0)
    {
        var end = endsToVisit.First();
        endsToVisit.Remove(end);
        var curr = end;
        var last = Point.Create(0, 0);
    repeat:;
        var (o1, o2) = adjacent(grid[curr.r,curr.c], curr);
        if (grid[o1.r,o1.c] != '.' && o1 != last)
        {
            (curr, last) = (o1, curr);
            goto repeat;
        }
        if (grid[o2.r,o2.c] != '.' && o2 != last)
        {
            (curr, last) = (o2, curr);
            goto repeat;
        }
        endsToVisit.Remove(curr);
        ends[curr.r,curr.c] = end;
        ends[end.r,end.c] = curr;
    }
}

long solveChains(char[,] grid, Span<Point> toVisit)
{
    var curr = toVisit[0];
    foreach (var ch in getValidFromTable(grid, curr.r, curr.c))
    {
        var res = -1L;
        grid[curr.r,curr.c] = ch;
        (var o1, var o2) = adjacent(ch, curr);
        
        Point? pipe1 = grid[o1.r,o1.c] != '.'
            ? o1
            : null;

        Point? pipe2 = grid[o2.r,o2.c] != '.'
            ? o2
            : null;

        var pipes = (pipe1: pipe1 == null ? pipe2 : pipe1, pipe2);
        var pipeCount = (pipe1 != null ? 1 : 0) + (pipe2 != null ? 1 : 0);
        
        switch (pipeCount)
        {
            case 0:
                ends[curr.r,curr.c] = curr;
                res = solveChains(grid, toVisit[1..]);
                ends[curr.r,curr.c] = Point.Create(0,0);
                break;
            case 1:
                var end = ends[pipes.pipe1.Value.r,pipes.pipe1.Value.c];
                //point our newly added end, to the end of what we have joined on to
                ends[curr.r,curr.c] = end;
                //point the end of what we have joined to our newly added end
                ends[end.r,end.c] = curr;
                res = solveChains(grid, toVisit[1..]);
                ends[curr.r,curr.c] = new(0);
                ends[end.r,end.c] = pipes.pipe1.Value;
                break;
            case 2:
                var end0 = ends[pipes.pipe1.Value.r,pipes.pipe1.Value.c];
                var end1 = ends[pipes.pipe2.Value.r,pipes.pipe2.Value.c];
                if (end0.r == pipes.pipe2.Value.r && end0.c == pipes.pipe2.Value.c)
                {
                    //we are done
                    if (toVisit.Length == 1)
                        return score(grid);
                }
                else
                {
                    //join the pipes
                    ends[end0.r,end0.c] = end1;
                    ends[end1.r,end1.c] = end0;
                    res = solveChains(grid, toVisit[1..]);
                    //unjoin the pipes
                    ends[end0.r,end0.c] = pipes.pipe1.Value;
                    ends[end1.r,end1.c] = pipes.pipe2.Value;
                }
                break;
            default: throw new();

        }
        if (res != -1)
            return res;
    }
    grid[curr.r, curr.c] = '.';
    return -1;
}
Span<Point> findInClusterOrder(char[,] grid)
{
    List<Point> res = [];
    HashSet<Point> visited = [];
    for (int r = 0; r < R; r++)
    {
        for (int c = 0; c < C; c++)
        {
            if (grid[r,c] == '.')
            {
                var p = Point.Create(r, c);
                if (visited.Contains(p))
                    continue;

                Queue<Point> queue = [];
                queue.Enqueue(p);
                while (queue.Count > 0)
                {
                    var curr = queue.Dequeue();
                    res.Add(curr);
                    visited.Add(curr);
                    for (int d = 0; d < 4; d++)
                    {
                        var next = d switch {
                            0 => new Point(curr.p + RPACK),
                            1 => new Point(curr.p - RPACK),
                            2 => new Point(curr.p + 1),
                            3 => new Point(curr.p - 1),
                        };
                        if (grid[next.r,next.c] == '.' && !visited.Contains(next))
                        {
                            visited.Add(next);
                            queue.Enqueue(next);
                        }

                    }
                }
            }
        }
    }
    return res.ToArray();
}

void print(char[,] grid, object name)
{
    using (StreamWriter writer = new StreamWriter($"grid{name}.txt"))
    for (int r = 1; r < R - 1; r++)
    {
        for (int c = 1; c < C - 1; c++)
            writer.Write(grid[r,c]);
        writer.WriteLine();
    }
}

(Point p, Point q) adjacent(char ch, Point p) => ch switch {
    '|' => (new(p.p - RPACK), new(p.p + RPACK)),
    '-' => (new(p.p - 1), new(p.p + 1)),
    '7' => (new(p.p - 1), new(p.p + RPACK)),
    'F' => (new(p.p + 1), new(p.p + RPACK)),
    'L' => (new(p.p - RPACK), new(p.p + 1)),
    'J' => (new(p.p - RPACK), new(p.p - 1)),
};

bool right(char ch) => ch switch {
    '-' => true,
    'L' => true,
    'F' => true,
    _ => false
};
bool right1(char ch) => right(ch) || ch == '.';
bool left(char ch) => ch switch {
    '-' => true,
    '7' => true,
    'J' => true,
    _ => false
};
bool left1(char ch) => left(ch) || ch == '.';
bool up(char ch) => ch switch {
    '|' => true,
    'J' => true,
    'L' => true,
    _ => false
};
bool up1(char ch) => up(ch) || ch == '.';
bool down(char ch) => ch switch {
    '|' => true,
    '7' => true,
    'F' => true,
    _ => false
};
bool down1(char ch) => down(ch) || ch == '.';

int indexOf(char ch) => ch switch {
    '-' => 0,
    '|' => 1,
    'L' => 2,
    'J' => 3,
    'F' => 4,
    '7' => 5,
    '.' => 6,
    _ => 7,
};
char charOf(int i) => i switch {
    0 => '-',
    1 => '|',
    2 => 'L',
    3 => 'J',
    4 => 'F',
    5 => '7',
    6 => '.',
    7 => (char)0,
};

void fillValidTable()
{
    for (int i0 = 0; i0 < 8; i0++)
        for (int i1 = 0; i1 < 8; i1++)
            for (int i2 = 0; i2 < 8; i2++)
                for (int i3 = 0; i3 < 8; i3++)
                {
                    char[,] grid = new char[3, 3];
                    grid[0, 1] = charOf(i0);
                    grid[2, 1] = charOf(i1);
                    grid[1, 2] = charOf(i2);
                    grid[1, 0] = charOf(i3);
                    valid[i0, i1, i2, i3] = String.Join("", getValid(grid, 1, 1));
                }
}
string getValidFromTable(char[,] grid, int r, int c) => 
    valid[indexOf(grid[r - 1, c]), 
    indexOf(grid[r + 1, c]), 
    indexOf(grid[r, c + 1]), 
    indexOf(grid[r, c - 1])] ?? "";

HashSet<char> getValid(char[,] grid, int r, int c)
{
    //pretty slow way but we just use this to pre-populate a 4 dimensional table
    //to look up the valid chars for a given set of neighbours
    var poss = new HashSet<char>("-|LJF7");
    
    if (!right1(grid[r,c - 1]) || !left1(grid[r,c + 1]))
        poss.Remove('-');
    if (down(grid[r-1,c]) || up(grid[r+1,c]))
        poss.Remove('-');

    if (!down1(grid[r - 1,c]) || !up1(grid[r+1,c]))
        poss.Remove('|');
    if (right(grid[r,c - 1]) || left(grid[r,c + 1]))
        poss.Remove('|');

    if (!down1(grid[r - 1,c]) || !left1(grid[r,c + 1]))
        poss.Remove('L');
    if (right(grid[r,c - 1]) || up(grid[r + 1,c]))
        poss.Remove('L');

    if (!down1(grid[r - 1,c]) || !right1(grid[r,c - 1]))
        poss.Remove('J');
    if (left(grid[r,c + 1]) || up(grid[r + 1,c]))
        poss.Remove('J');

    if (!up1(grid[r + 1,c]) || !left1(grid[r,c + 1]))
        poss.Remove('F');
    if (right(grid[r,c - 1]) || down(grid[r - 1,c]))
        poss.Remove('F');

    if (!up1(grid[r + 1,c]) || !right1(grid[r,c - 1]))
        poss.Remove('7');
    if (left(grid[r,c + 1]) || down(grid[r - 1,c]))
        poss.Remove('7');

    return poss;
}

long score(char[,] grid)
{
    long res = 0;
    for (int r = 1; r < R - 1; r++)
        for (int c = 1; c < C - 1; c++)
            if (grid[r,c] != '.' && grid[r,c] != 0)
                res += factors(grid[r,c]) * (1 + (r - 1) + 1000 * (c - 1));
    return res;
}

record struct Point(int p)
{
    public static Point Create(int r, int c) => new((r << 16) | c);
    public readonly int r => p >> 16;
    public readonly int c => p & 0xFFFF;
}
