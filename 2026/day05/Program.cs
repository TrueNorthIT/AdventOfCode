var buttons = File.ReadAllText("input.txt").Split(" ");
HashSet<string> next(HashSet<string> current)
{
    HashSet<string> results = [];
    foreach (var c in current)
        foreach (var button in buttons)
        {
            var n = button switch {
                ['[', char d, ']'] => c == "0" ? d.ToString() : String.Join("", c.Append(d)),
                [.. "[*", char d, ']'] => (int.Parse(c) * (d - '0')).ToString(),
                [.. "[/", char d, ']'] => (int.Parse(c) / (d - '0')).ToString(),
                ['[', char d1, .. "->", char d2, ']'] => c.Replace(d1, d2),
                "[oct]" => Convert.ToString(int.Parse(c), 8),
                "[bksp]" => c.Length == 1 ? "0" : c.Substring(0, c.Length - 1),
                _ => throw new(),
            };
            results.Add(n.Length > 4 ? c : n);
        }
    return results;
}

HashSet<string> all = ["0"];
int curr = all.Count, count = 0;
do
{
    curr = all.Count;
    all.UnionWith(next(all));
    count++;
    if (count == 3) Console.WriteLine(all.Sum(int.Parse));
}
while (all.Count > curr);
Console.WriteLine(all.Sum(int.Parse));