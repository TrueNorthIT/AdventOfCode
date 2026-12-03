using System.Numerics;

var grid = File.ReadAllLines("input.txt").Select(str => str.ToArray()).ToArray();
(int R, int C) = (grid.Length, grid[0].Length);

int p1 = 0;
for (int r = 0; r < R; r++)
    for (int c = 0; c < C; c++)
        for (int s = 2; s <= Math.Min(R-r,C-c); s++)
            if (new (int r, int c)[] { (r, c), (r + s - 1, c), (r, c + s - 1), (r + s - 1, c + s - 1) }.All(tp => grid[tp.r][tp.c] == '#'))
                p1++;

Console.WriteLine($"Part 1: {p1}");

bool valid(Complex c) => c.Real >= 0 && c.Real < R && c.Imaginary >= 0 && c.Imaginary < C;
int p2 = 0;
for (int r = 0; r < R; r++)
    for (int c = 0; c < C; c++)
        //generate all vectors right and down from our starting point
        //(each square has exactly one side like this with a +'ve vr)
        //successive points are found by rotating the vector 90 degrees and adding to the last corner
        for (int vr = 1; vr < R - r; vr++)
            for (int vc = 0; vc < C - c; vc++)
            {
                var s = new Complex(vr, vc);
                var c1 = new Complex(r, c);
                var c2 = c1 + s;
                var c3 = c2 + s * new Complex(0, 1);
                var c4 = c3 - s;

                if (new[] { c1, c2, c3, c4 }.All(c => valid(c) && grid[(int)c.Real][(int)c.Imaginary] == '#'))
                    p2++;
            }

Console.WriteLine($"Part 2: {p2}");