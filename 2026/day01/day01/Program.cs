var s = File.ReadAllLines("input.txt").Select(int.Parse).GroupBy(i => i).OrderBy(g => g.Count()).Select(g => g.Key).ToList();
Console.WriteLine($"P2: {s[0] * s[1] * s[2]}");
s.Reverse();
Console.WriteLine($"P1: {s[0] * s[1] * s[2]}");