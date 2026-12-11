var rules = new List<rule>();
foreach (var line in File.ReadAllLines("input.txt"))
{
    var sp = line.Split(" ");
    var guard = sp.Length == 9 ? sp[7][0] : ' ';
    var comp = sp.Length == 9 ? long.Parse(sp[8]) : long.MinValue;

    if (sp[2] == "acc")
        rules.Add(new(Type.Plus, long.Parse(sp[4]), guard, comp));
    else
        rules.Add(new(Type.Minus, long.Parse(sp[2]), guard, comp));
}

long acc = 2026;
foreach (var rule in rules)
{
    switch (rule.guard)
    {
        case '>':
            if (acc <= rule.comp)
                continue;
            break;
        case '<':
            if (acc >= rule.comp)
                continue;
            break;
    }
    switch (rule.type)
    {
        case Type.Plus:
            acc += rule.op;
            break;
        case Type.Minus:
            acc = rule.op - acc;
            break;
    }
}

Console.WriteLine($"P1: {acc}");

HashSet<(long lo, long hi)> canReach = [(2026, 2026)];
rules.Reverse();
foreach (var rule in rules)
{
    if (rule.guard == ' ')
    {
        canReach = [.. canReach.Select(range => order((an(rule, range.lo), an(rule, range.hi))))];
        continue;
    }

    List<(long lo, long hi)> rn = [];
    //For plus rules: a(n+1)  <> op(n) + comp(n) 
    //For minus rules: a(n+1) >< op(n) - comp(n)
    var limit = rule.type == Type.Plus
        ? rule.op + rule.comp
        : rule.op - rule.comp;

    (long lo, long hi) appliesTo = 
        (rule.type == Type.Plus && rule.guard == '<'
            || rule.type == Type.Minus && rule.guard == '>')
        ? appliesTo = (long.MinValue, limit - 1)
        : appliesTo = (limit + 1, long.MaxValue);            

    foreach (var an1 in canReach)
    {
        (long lo, long hi) applyTo = (Math.Max(an1.lo, appliesTo.lo), Math.Min(an1.hi, appliesTo.hi));
        if (applyTo.lo <= applyTo.hi)
            rn.Add(order((an(rule, applyTo.lo), an(rule, applyTo.hi))));

        (long lo, long hi) notMapped = (
            rule.guard == '<' ? Math.Max(an1.lo, rule.comp) : an1.lo, 
            rule.guard == '>' ? Math.Min(an1.hi, rule.comp) : an1.hi);
        
        if (notMapped.lo <= notMapped.hi)
            rn.Add(notMapped);
    }
    canReach = merge(rn);
}

HashSet<(long lo, long hi)> merge(List<(long lo, long hi)> rn)
{
    //we should have mapped all ranges to new ranges that lead to 2026
    //we must merge them all so they are consecutive
    HashSet<(long lo, long hi)> merged = [];
    var ordered = rn.OrderBy(x => x.lo).ToArray();
    var curr = ordered[0];
    foreach (var range in ordered.Skip(1))
    {
        if (range.lo <= curr.hi + 1)
        {
            curr = (curr.lo, Math.Max(range.hi, curr.hi));
        }
        else
        {
            merged.Add(curr);
            curr = range;
        }
    }
    merged.Add(curr);
    return merged;
}

(long lo, long hi) order((long lo, long hi) tp) => tp.lo > tp.hi ? (tp.hi, tp.lo) : (tp.lo, tp.hi);
long an(rule rule, long an1) => rule.type == Type.Plus ? an1 - rule.op : rule.op - an1;

var p2 = canReach.Sum(tp => 1 + (tp.hi - tp.lo));
Console.WriteLine($"P2: {p2}");

record rule(Type type, long op, char guard, long comp);

enum Type
{
    Plus,
    Minus,
}