var rules = new List<rule>();
foreach (var line in File.ReadAllLines("input.txt"))
{
    var sp = line.Split(" = ");
    var gSp = line.Split(" if ");
    var guard = Guard.None;
    var g = -1L;
    if (gSp.Length > 1)
    {
        var gSp2 = gSp[1].Split(" ");
        if (gSp2[1] == ">")
            guard = Guard.Greater;
        else
            guard = Guard.Less;

        g = long.Parse(gSp2[2]);
    }
    var opS = sp[1].Split(" ");
    if (sp[1].StartsWith("acc"))
        rules.Add(new(Type.AccPlus, long.Parse(opS[2]), guard, g));
    else
        rules.Add(new(Type.MinusAcc, long.Parse(opS[0]), guard, g));
}
long acc = 2026;
foreach (var rule in rules)
{
    switch (rule.guard)
    {
        case Guard.Greater:
            if (acc <= rule.comp)
                continue;
            break;
        case Guard.Less:
            if (acc >= rule.comp)
                continue;
            break;
        default:
            break;
    }
    switch (rule.type)
    {
        case Type.AccPlus:
            acc += rule.op;
            break;
        case Type.MinusAcc:
            acc = rule.op - acc;
            break;
    }
}

Console.WriteLine(acc);

//acc = acc + 48 if acc < 460
//acc = 1538 - acc
//acc = 2109 - acc if acc > 1055
//acc = acc + 513

record rule(Type type, long op, Guard guard, long comp);

enum Type
{
    AccPlus,
    MinusAcc,
}
enum Guard
{
    Greater,
    Less,
    None,
}