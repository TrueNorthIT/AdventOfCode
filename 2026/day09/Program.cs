using System.Collections;
using System.Diagnostics;
using System.Numerics;

const byte Wall = 0;
const byte Dash = 1;
const byte Pipe = 2;
const byte SymL = 3;
const byte SymJ = 4;
const byte SymF = 5;
const byte Sym7 = 6;
const byte Empty = 7;


var lines = File.ReadAllLines("input.txt");
(int R, int C) = (lines.Length + 2, lines[0].Length + 2);

byte[] charIndex = new byte[128];
foreach (var ch in "#-|LJF7.")
    charIndex[ch] = indexOf(ch);

byte[,] parse()
{
    byte[,] grid = new byte[lines.Length + 2, lines[0].Length + 2];
    for (int r = 0; r < lines.Length; r++)
        for (int c = 0; c < lines[0].Length; c++)
            grid[r + 1, c + 1] = charIndex[lines[r][c]];
    return grid;
}

const int RPACK = 1 << 16;
Point[,] ends = new Point[R,C];

//the symbols that would be valid given the N,S,E,W symbols, keyed in that order
Choice[,,,] valid = new Choice[8, 8, 8, 8];

void log(Stopwatch watch, Func<string> message)
{
    watch.Stop();
    Console.WriteLine(message());
    watch.Start();
}
Thread t = new(() =>
{
    Stopwatch watch = Stopwatch.StartNew();
    byte[,] grid = null;
    const int N = 500;
    long parseTicks = 0;
    long tableTicks = 0;
    long solve1Ticks = 0;
    long chainTicks = 0;
    long clusterTicks = 0;
    long solve2Ticks = 0;
    long p1 = -1, p2 = -1;
    for (int i = 0; i < N; i++)
    {
        var e = watch.ElapsedTicks;
        grid = parse();
        parseTicks += watch.ElapsedTicks - e;
        e = watch.ElapsedTicks;
        fillValidTable();
        tableTicks += watch.ElapsedTicks - e;
        e = watch.ElapsedTicks;
        p1 = solveP1(grid);
        solve1Ticks += watch.ElapsedTicks - e;
        e = watch.ElapsedTicks;
        buildChains(grid);
        chainTicks += watch.ElapsedTicks - e;
        e = watch.ElapsedTicks;
        var solveOrder = findInClusterOrder(grid);
        clusterTicks += watch.ElapsedTicks - e;
        e = watch.ElapsedTicks;
        trySolveChains(grid, solveOrder, out p2);
        solve2Ticks += watch.ElapsedTicks - e;
    }
    watch.Stop();
    Console.WriteLine($"p1={p1}, p2={p2}");
    Console.WriteLine($"Average solve time for {N} solves {((float)watch.ElapsedMilliseconds) / N}ms");
    Console.WriteLine($"Parsing {parseTicks / (10 * N)}us");
    Console.WriteLine($"Table   {tableTicks / (10 * N)}us");
    Console.WriteLine($"Solve1  {solve1Ticks / (10 * N)}us");
    Console.WriteLine($"Chains  {chainTicks / (10 * N)}us");
    Console.WriteLine($"Cluster {clusterTicks / (10 * N)}us");
    Console.WriteLine($"Solve2  {solve2Ticks/ (10 * N)}us");
    print(grid, "solved");
}, 4 * 1024 * 1024);
t.Start();

long solveP1(byte[,] grid)
{
    Queue<Point> queue = [];
    for (int r = 1; r < R - 1; r++)
        for (int c = 1; c < C - 1; c++)
            if (grid[r, c] == Empty)
                queue.Enqueue(Point.Create(r, c));

    while (queue.TryDequeue(out Point curr))
    {
        if (grid[curr.r, curr.c] != Empty)
            continue;

        var valid = getValidFromTable(grid, curr.r, curr.c);
        if (BitOperations.PopCount(valid.Bits) == 1)
        {
            grid[curr.r, curr.c] = (byte)BitOperations.TrailingZeroCount(valid.Bits);
            //queue any empty neighbours
            for (int d = 0; d < 4; d++)
            {
                var next = d switch {
                    0 => new Point(curr.p + RPACK),
                    1 => new Point(curr.p - RPACK),
                    2 => new Point(curr.p + 1),
                    3 => new Point(curr.p - 1),
                };
                if (grid[next.r, next.c] == Empty)
                    queue.Enqueue(next);
            }
        }
    }
    return score(grid);
}

void buildChains(byte[,] grid)
{
    BitArray[] visited = new BitArray[R];
    for (int r = 0; r < R; r++)
        visited[r] = new BitArray(C);

    Queue<Point> endsToVisit = [];
    for (int r = 1; r < R - 1; r++)
        for (int c = 1; c < C - 1; c++)
            if (    grid[r, c] != Wall && grid[r, c] != Empty 
                    && adjacent(grid[r, c], Point.Create(r, c)) is (var o1, var o2)
                    && (grid[o1.r, o1.c] == Empty || grid[o2.r, o2.c] == Empty))
                endsToVisit.Enqueue(Point.Create(r, c));

    while (endsToVisit.TryDequeue(out var end))
    {
        if (visited[end.r][end.c])
            continue;

        visited[end.r][end.c] = true;
        var curr = end;
        var last = new Point(0);
    repeat:;
        var (o1, o2) = adjacent(grid[curr.r,curr.c], curr);
        if (grid[o1.r,o1.c] != Empty && grid[o1.r, o1.c] != Wall && o1 != last)
        {
            (curr, last) = (o1, curr);
            goto repeat;
        }
        if (grid[o2.r, o2.c] != Empty && grid[o2.r, o2.c] != Wall && o2 != last)
        {
            (curr, last) = (o2, curr);
            goto repeat;
        }
        visited[curr.r][curr.c] = true;
        ends[curr.r,curr.c] = end;
        ends[end.r,end.c] = curr;
    }
}

bool trySolveChains(byte[,] grid, Span<Point> toVisit, out long res)
{
    var curr = toVisit[0];
    var choice = getValidFromTable(grid, curr.r, curr.c);
    for (byte i = 0; i < 8; i++)
    {
        if (!choice.IsSet(i))
            continue;

        grid[curr.r, curr.c] = i;
        (var o1, var o2) = adjacent(i, curr);
        var pipe1 = grid[o1.r, o1.c] != Empty ? o1 : new Point(0);
        var pipe2 = grid[o2.r, o2.c] != Empty ? o2 : new Point(0);

        var pipes = (pipe1: pipe1.p == 0 ? pipe2 : pipe1, pipe2);
        var pipeCount = (pipe1.p != 0 ? 1 : 0) + (pipe2.p != 0 ? 1 : 0);

        switch (pipeCount)
        {
            case 0:
                ends[curr.r, curr.c] = curr;
                if (trySolveChains(grid, toVisit[1..], out res)) return true;
                ends[curr.r, curr.c] = new(0);
                break;
            case 1:
                var end = ends[pipes.pipe1.r, pipes.pipe1.c];
                //point our newly added end, to the end of what we have joined on to
                ends[curr.r, curr.c] = end;
                //point the end of what we have joined to our newly added end
                ends[end.r, end.c] = curr;
                if (trySolveChains(grid, toVisit[1..], out res)) return true;
                ends[curr.r, curr.c] = new(0);
                ends[end.r, end.c] = pipes.pipe1;
                break;
            case 2:
                var end0 = ends[pipes.pipe1.r, pipes.pipe1.c];
                var end1 = ends[pipes.pipe2.r, pipes.pipe2.c];
                if (end0.r == pipes.pipe2.r && end0.c == pipes.pipe2.c)
                {
                    //we are done
                    if (toVisit.Length == 1)
                    {
                        res = score(grid);
                        return true;
                    }
                }
                else
                {
                    //join the pipes
                    ends[end0.r, end0.c] = end1;
                    ends[end1.r, end1.c] = end0;
                    if (trySolveChains(grid, toVisit[1..], out res)) return true;
                    //unjoin the pipes
                    ends[end0.r, end0.c] = pipes.pipe1;
                    ends[end1.r, end1.c] = pipes.pipe2;
                }
                break;
        }
    }
    grid[curr.r, curr.c] = Empty;
    res = -1;
    return false;
}
Span<Point> findInClusterOrder(byte[,] grid)
{
    BitArray[] visited = new BitArray[R];
    for (int r = 0; r < R; r++)
        visited[r] = new BitArray(C);

    List<Point> res = [];
    Queue<Point> queue = [];
    for (int r = 1; r < R - 1; r++)
    {
        for (int c = 1; c < C - 1; c++)
        {
            if (grid[r,c] == Empty)
            {
                if (visited[r][c])
                    continue;

                queue.Enqueue(Point.Create(r, c));
                while (queue.TryDequeue(out var curr))
                {
                    res.Add(curr);
                    visited[curr.r][curr.c] = true;
                    for (int d = 0; d < 4; d++)
                    {
                        var next = d switch {
                            0 => new Point(curr.p + RPACK),
                            1 => new Point(curr.p - RPACK),
                            2 => new Point(curr.p + 1),
                            3 => new Point(curr.p - 1),
                        };
                        if (grid[next.r,next.c] == Empty && !visited[next.r][next.c])
                        {
                            visited[next.r][next.c] = true;
                            queue.Enqueue(next);
                        }
                    }
                }
            }
        }
    }
    return res.ToArray();
}

void print(byte[,] grid, object name)
{
    using (StreamWriter writer = new StreamWriter($"grid{name}.txt"))
    for (int r = 1; r < R - 1; r++)
    {
        for (int c = 1; c < C - 1; c++)
            writer.Write(charOf(grid[r,c]));
        writer.WriteLine();
    }
}

byte indexOf(char ch) => ch switch {
    '#' => Wall,
    '-' => Dash,
    '|' => Pipe,
    'L' => SymL,
    'J' => SymJ,
    'F' => SymF,
    '7' => Sym7,
    '.' => Empty,
};
int factors(byte ch) => ch switch {
    Pipe => 2,
    Dash => 3,
    SymF => 5,
    Sym7 => 7,
    SymL => 11,
    SymJ => 13,
};

(Point p, Point q) adjacent(byte b, Point p) => b switch {
    Dash => (new(p.p - 1), new(p.p + 1)),
    Pipe => (new(p.p - RPACK), new(p.p + RPACK)),
    SymL => (new(p.p - RPACK), new(p.p + 1)),
    SymJ => (new(p.p - RPACK), new(p.p - 1)),
    SymF => (new(p.p + 1), new(p.p + RPACK)),
    Sym7 => (new(p.p - 1), new(p.p + RPACK)),
};

bool right(byte b) => b switch {
    Dash => true,
    SymL => true,
    SymF => true,
    _ => false
};
bool right1(byte b) => right(b) || b == Empty;
bool left(byte b) => b switch {
    Dash => true,
    Sym7 => true,
    SymJ => true,
    _ => false
};
bool left1(byte b) => left(b) || b == Empty;
bool up(byte b) => b switch {
    Pipe => true,
    SymJ => true,
    SymL => true,
    _ => false
};
bool up1(byte b) => up(b) || b == Empty;
bool down(byte b) => b switch {
    Pipe => true,
    Sym7 => true,
    SymF => true,
    _ => false
};
bool down1(byte b) => down(b) || b == Empty;

char charOf(byte i) => i switch {
    Dash => '-',
    Pipe => '|',
    SymL => 'L',
    SymJ => 'J',
    SymF => 'F',
    Sym7 => '7',
    Empty => '.',
    Wall => '#',
};

void fillValidTable()
{
    for (byte i0 = 0; i0 < 8; i0++)
        for (byte i1 = 0; i1 < 8; i1++)
            for (byte i2 = 0; i2 < 8; i2++)
                for (byte i3 = 0; i3 < 8; i3++)
                    valid[i0, i1, i2, i3] = getValid(i0, i1, i2, i3);
}
Choice getValidFromTable(byte[,] grid, int r, int c) => 
    valid[grid[r - 1, c],grid[r + 1, c],grid[r, c + 1],grid[r, c - 1]];

Choice getValid(byte north, byte south, byte east, byte west)
{
    //use this to pre-populate a 4 dimensional table
    //to look up the valid chars for a given set of neighbours
    //var north = grid[r - 1, c]; var south = grid[r + 1, c];
    //var east = grid[r, c + 1]; var west = grid[r, c - 1];
    
    var res = new Choice(0);
    if (!(!right1(west) || !left1(east) || down(north) || up(south)))
        res = res.Set(Dash);
    if (!(!down1(north) || !up1(south) || right(west) || left(east)))
        res = res.Set(Pipe);
    if (!(!down1(north) || !left1(east) || right(west) || up(south)))
        res = res.Set(SymL);
    if (!(!down1(north) || !right1(west) || left(east) || up(south)))
        res = res.Set(SymJ);
    if (!(!up1(south) || !left1(east) || right(west) || down(north)))
        res = res.Set(SymF);
    if (!(!up1(south) || !right1(west) || left(east) || down(north)))
        res = res.Set(Sym7);

    return res;
}

long score(byte[,] grid)
{
    long res = 0;
    for (int r = 1; r < R - 1; r++)
        for (int c = 1; c < C - 1; c++)
            if (grid[r,c] != Empty && grid[r,c] != Wall)
                res += factors(grid[r,c]) * (1 + (r - 1) + 1000 * (c - 1));
    return res;
}
struct Choice(byte b)
{
    public readonly uint Bits => b;
    public readonly bool IsSet(byte symbol) => (b & (0x1 << symbol)) != 0;
    public readonly Choice Set(byte symbol) {
        return new((byte) (b | (0x1 << symbol)));
    }
}

readonly record struct Point(int p)
{
    public static Point Create(int r, int c) => new((r << 16) | c);
    public readonly int r => p >> 16;
    public readonly int c => p & 0xFFFF;
}
