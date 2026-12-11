var rules = File.ReadAllLines("input.txt").Select(line => line.Split(" ") switch {
    var sp => new Rule(   
        sp[2] == "acc" ? Type.Plus : Type.Minus,
        long.Parse(sp[sp[2] == "acc" ? 4 : 2]),
        sp.Length == 9 ? sp[7][0] : ' ',
        sp.Length == 9 ? long.Parse(sp[8]) : long.MinValue)
}).ToList();

var acc = rules.Aggregate(2026L, (acc, rule) => 
    (rule.guard, rule.type, acc > rule.comp, acc < rule.comp) switch {
        ('>', Type.Plus, true, _)
        or ('<', Type.Plus, _, true)
        or (' ', Type.Plus, _, _) 
            => rule.op + acc,
        ('>', Type.Minus, true, _)
        or ('<', Type.Minus, _, true)
        or (' ', Type.Minus, _, _) 
            => rule.op - acc,
        _ => acc
});
Console.WriteLine($"P1: {acc}");

// *** P2 ***
// rules
//   a(n+1) = ap(n) + op
//   a(n+1) = op - a(n)

// inverted
//   a(n) = a(n+1) - op
//   a(n) = op - a(n+1)

// rule is applied if
//   a(n) <> c(n)

// rewrite in terms of a(n+1)
//   a(n+1) <> op(n) + comp(n)
//   a(n+1) >< op(n) - comp(n) : flips sign

HashSet<(long lo, long hi)> canReach = [(2026, 2026)];
rules.Reverse();
foreach (var rule in rules)
{
    if (rule.guard == ' ')
    {
        canReach = [.. canReach.Select(range => order(anr(rule, range)))];
        continue;
    }

    var limit = rule.type == Type.Plus
        ? rule.op + rule.comp
        : rule.op - rule.comp;

    (long lo, long hi) appliesTo = 
        (rule.type == Type.Plus ^ rule.guard == '>')
            ? appliesTo = (long.MinValue, limit - 1)
            : appliesTo = (limit + 1, long.MaxValue);

    List<(long lo, long hi)> rn = [];
    foreach (var (lo, hi) in canReach)
    {
        var applyTo = (Math.Max(lo, appliesTo.lo), Math.Min(hi, appliesTo.hi));
        if (valid(applyTo))
            rn.Add(order(anr(rule, applyTo)));

        (long lo, long hi) notMapped = (
            rule.guard == '<' ? Math.Max(lo, rule.comp) : lo, 
            rule.guard == '>' ? Math.Min(hi, rule.comp) : hi);
        
        if (valid(notMapped))
            rn.Add(notMapped);
    }
    canReach = merge(rn);
}

HashSet<(long lo, long hi)> merge(List<(long lo, long hi)> rn)
{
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

bool valid((long lo, long hi) tp) => tp.lo <= tp.hi;
(long lo, long hi) order((long lo, long hi) tp) => tp.lo > tp.hi ? (tp.hi, tp.lo) : (tp.lo, tp.hi);
(long lo, long hi) anr(Rule rule, (long lo, long hi) arn) => (an(rule, arn.lo), an(rule, arn.hi));
long an(Rule rule, long an1) => rule.type == Type.Plus ? an1 - rule.op : rule.op - an1;

var p2 = canReach.Sum(tp => 1 + (tp.hi - tp.lo));
Console.WriteLine($"P2: {p2}");

record Rule(Type type, long op, char guard, long comp);

enum Type
{
    Plus,
    Minus,
}