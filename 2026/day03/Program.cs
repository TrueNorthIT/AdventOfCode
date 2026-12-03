var grid = File.ReadAllLines("input.txt").Select(str => str.ToArray()).ToArray();
(int R, int C) = (grid.Length, grid[0].Length);

int p1 = 0;
for (int r = 0; r < R; r++)
    for (int c = 0; c < C; c++)
        for (int s = 2; s <= Math.Min(R-r,C-c); s++)
            if (new (int r, int c)[] { (r, c), (r + s - 1, c), (r, c + s - 1), (r + s - 1, c + s - 1) }.All(tp => grid[tp.r][tp.c] == '#'))
                p1++;

Console.WriteLine($"Part 1: {p1}");