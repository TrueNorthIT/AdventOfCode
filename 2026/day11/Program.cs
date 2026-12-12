var rules = File.ReadAllLines("input.txt").Select(line => line.Split(" ") switch {
    var sp => new Rule(   
        sp[2] == "acc" ? '+' : '-',
        long.Parse(sp[sp[2] == "acc" ? 4 : 2]),
        sp.Length == 9 ? sp[7][0] : ' ',
        sp.Length == 9 ? long.Parse(sp[8]) : long.MinValue)
}).ToArray();

var acc = rules.Aggregate(2026L, (acc, rule) => 
    (rule.guard, rule.type, acc > rule.comp, acc < rule.comp) switch {
           ('>', '+', true, _)
        or ('<', '+', _, true)
        or (' ', '+', _, _) 
        => rule.op + acc,
           ('>', '-', true, _)
        or ('<', '-', _, true)
        or (' ', '-', _, _) 
        => rule.op - acc,
        _ => acc
});
Console.WriteLine($"P1: {acc}");

var watch = System.Diagnostics.Stopwatch.StartNew();
List<(long lo, long hi)> canReach = [(2026,2026)];
foreach (var rule in rules.Reverse())
{
    if (rule.guard == ' ')
    {
        for (int i = 0; i < canReach.Count; i++)
            canReach[i] = order(an(rule, canReach[i]));
        continue;
    }

    (long lo, long hi) ruleRange
        = (rule.type == '+' ? rule.op + rule.comp : rule.op - rule.comp) switch { var limit =>    
            (rule.type == '+' ^ rule.guard == '>')
            ? ruleRange = (long.MinValue, limit - 1)
            : ruleRange = (limit + 1, long.MaxValue)};

    List<(long lo, long hi)> rn = [];
    foreach (var (lo, hi) in canReach)
    {
        var mappedRange = (Math.Max(lo, ruleRange.lo), Math.Min(hi, ruleRange.hi));
        if (any(mappedRange))
            rn.Add(order(an(rule, mappedRange)));

        (long lo, long hi) notMapped = (
            rule.guard == '<' ? Math.Max(lo, rule.comp) : lo, 
            rule.guard == '>' ? Math.Min(hi, rule.comp) : hi);
        
        if (any(notMapped))
            rn.Add(notMapped);
    }
    canReach = merge(rn);
}
Console.WriteLine($"P2: {canReach.Sum(tp => 1 + (tp.hi - tp.lo))} in {watch.ElapsedMilliseconds}ms");

List<(long lo, long hi)> merge(List<(long lo, long hi)> rn)
{
    List<(long lo, long hi)> merged = [];
    var ordered = rn.OrderBy(x => x.lo).ToArray();
    var curr = ordered[0];
    foreach (var range in ordered.Skip(1))
    {
        if (range.lo <= curr.hi + 1)
        {
            curr = (curr.lo, Math.Max(range.hi, curr.hi));
            continue;
        }
        merged.Add(curr);
        curr = range;
    }
    merged.Add(curr);
    return merged;
}

bool any((long lo, long hi) tp) => tp.lo <= tp.hi;
(long lo, long hi) order((long lo, long hi) range) => range.lo > range.hi ? (range.hi, range.lo) : range;
(long lo, long hi) an(Rule rule, (long lo, long hi) an1) => rule.type == '+' 
    ? (an1.lo - rule.op, an1.hi - rule.op) 
    : (rule.op - an1.lo, rule.op - an1.hi);

record Rule(char type, long op, char guard, long comp);