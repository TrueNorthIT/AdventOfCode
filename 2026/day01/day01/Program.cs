var s = File.ReadAllLines("input.txt").Select(int.Parse).GroupBy(i => i).OrderBy(g => g.Count()).Select(g => g.Key).ToArray();
var p = (int[] s) => Console.WriteLine(s[0] * s[1] * s[2]);
p(s); p(s.Reverse().ToArray());