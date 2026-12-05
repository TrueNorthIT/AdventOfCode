var buttons = File.ReadAllText("input.txt").Split(" ");
HashSet<string> all = ["0"];
int curr = 1, count = 0;
do
{
    curr = all.Count;
    all.UnionWith([.. all.SelectMany(c => buttons.Select( button => button switch {
        ['[', var d, ']']                   => c == "0" ? d.ToString() : String.Join("", c.Append(d)),
        [.. "[*", var d, ']']               => (int.Parse(c) * (d - '0')).ToString(),
        [.. "[/", var d, ']']               => (int.Parse(c) / (d - '0')).ToString(),
        ['[', var d1, .. "->", var d2, ']'] => c.Replace(d1, d2),
        "[oct]"                             => Convert.ToString(int.Parse(c), 8),
        "[bksp]"                            => c.Length == 1 ? "0" : c[..^1],
    } switch { var n => n.Length > 4 ? c : n }))]);

    if (++count == 3) Console.WriteLine(all.Sum(int.Parse));
}
while (all.Count > curr);
Console.WriteLine(all.Sum(int.Parse));