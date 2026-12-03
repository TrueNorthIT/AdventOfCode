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
    {
        //generate all vectors right and down from our starting point (each square has exactly one side like this)
        //succesive points are found by rotating the vector 90 degrees and adding to the last corner
        for (int vr = 1; vr < R; vr++)
            for (int vc = 0; vc < C; vc++)
            {
                if (vr == vc && vr == 0)
                    continue;

                var v = new Complex(vr, vc);
                var i = new Complex(0, 1);
                var s1 = new Complex(r, c);
                var s2 = s1 + v*i;
                var s3 = s2 + v * i * i;
                var s4 = s3 + v * i * i * i;

                var corners = new[] { s1, s2, s3, s4 };
                if (!corners.All(valid))
                    continue;

                if (corners.All(c => grid[(int)c.Real][(int)c.Imaginary] == '#'))
                    p2++;
            }
    }

Console.WriteLine($"Part 2: {p2}");