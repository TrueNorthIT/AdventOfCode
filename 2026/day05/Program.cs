string[] buttons = File.ReadAllText("input.txt").Split(" ");
HashSet<string> next(HashSet<string> current)
{
    HashSet<string> results = [];
    foreach (var c in current)
    {
        foreach (var button in buttons)
        {
            string n;
            switch(button)
            {
                case ['[', char d, ']']:
                    n = c == "0" ? d.ToString() : String.Join("",c.Append(d));
                    break;
                case ['[', '*', char d, ']']:
                    n = (int.Parse(c) * (d - '0')).ToString();
                    break;
                case ['[', '/', char d, ']']:
                    n = (int.Parse(c) / (d - '0')).ToString();
                    break;
                case ['[', char d1, '-', '>', char d2, ']']:
                    n = c.Replace(d1, d2);
                    break;
                case "[oct]":
                    n = Convert.ToString(int.Parse(c), 8);
                    break;
                case "[bksp]":
                    n = c.Length == 1 ? "0" : c.Substring(0, c.Length - 1);
                    break;
                default: throw new();
            }
            results.Add(n.Length > 4 ? c : n);
        }
    }
    return results;
}

HashSet<string> start = ["0"];
var press1 = next(start);
var press2 = next(press1);
var press3 = next(press2);

var reachable = start.Concat(press1).Concat(press2).Concat(press3).ToHashSet();
var p1 = reachable.Select(int.Parse).Sum();
Console.WriteLine(p1);


int curr = start.Count;
HashSet<string> all = new(start);
do
{
    curr = all.Count;
    all.UnionWith(next(all));
}
while (all.Count > curr);
var p2 = all.Select(int.Parse).Sum();
Console.WriteLine(p2);
