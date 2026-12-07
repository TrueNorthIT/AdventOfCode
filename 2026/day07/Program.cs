void solveFor(bool forx)
{
    var instructions = File.ReadAllLines("input.txt").Select((str, i) => (str, i))
        .ToDictionary(tp => tp.i, tp => {
            if (tp.str.Contains("is at"))
            {
                var sp = tp.str.Split(" is at ");
                var coords = sp[1].Split(",").Select(int.Parse).ToArray();
                return (type: InstructionType.At, node: sp[0], coords: forx ? coords[0] : coords[1], nodes: ("", ""));
            }
            if (tp.str.Contains("from"))
            {
                var sp = tp.str.Split(" is ");
                var node = sp[0];
                var sp2 = sp[1].Split(" from ");
                var coords = sp2[0].Split(",").Select(int.Parse).ToArray();
                return (type: InstructionType.From, node: sp[0], coords: forx ? coords[0] : coords[1], nodes: (sp2[1], ""));
            }
            if (tp.str.Contains("between"))
            {
                //D is between E and B
                var sp = tp.str.Split(" is between ");
                var sp2 = sp[1].Split(" and ");
                return (type: InstructionType.Between, node: sp[0], coords: -1, nodes: (sp2[0], sp2[1]));
            }
            throw new();
        });

    var eliminated = new List<string>();
    while (true)
    {
        string r1 = null, r2 = null;
        foreach (var i1 in instructions)
            foreach (var i2 in instructions)
            {
                if (i1.Key == i2.Key)
                    continue;
                if (i1.Value.type == InstructionType.Between && i2.Value.type == InstructionType.Between)
                {
                    //HFMTW is between X and CM
                    //HFMTW is between RDJ and CM
                    if (i1.Value.node == i2.Value.node)
                    {
                        if (i1.Value.nodes.Item1 == i2.Value.nodes.Item1)
                        {
                            r1 = i1.Value.nodes.Item2;
                            r2 = i2.Value.nodes.Item2;
                            goto replace;
                        }
                        else if (i1.Value.nodes.Item2 == i2.Value.nodes.Item2)
                        {
                            r1 = i1.Value.nodes.Item1;
                            r2 = i2.Value.nodes.Item1;
                            goto replace;
                        }
                    }
                    //HFMTW is between CM and X
                    //HFMTW is between RDJ and CM
                    if (i1.Value.node == i2.Value.node)
                    {
                        if (i1.Value.nodes.Item1 == i2.Value.nodes.Item2)
                        {
                            r1 = i1.Value.nodes.Item2;
                            r2 = i2.Value.nodes.Item1;
                            if (r1 != r2)
                                goto replace;
                        }
                        else if (i1.Value.nodes.Item2 == i2.Value.nodes.Item1)
                        {
                            r1 = i1.Value.nodes.Item1;
                            r2 = i2.Value.nodes.Item2;
                            if (r1 != r2)
                                goto replace;
                        }
                    }
                    //X is between A and B
                    //Y is between A and B
                    if (i1.Value.nodes.Item1 == i2.Value.nodes.Item1
                        && i1.Value.nodes.Item2 == i2.Value.nodes.Item2)
                    {
                        r1 = i1.Value.node;
                        r2 = i2.Value.node;

                        if (r1 != r2)
                            goto replace;
                    }
                    //X is between B and A
                    //Y is between A and B
                    if (i1.Value.nodes.Item1 == i2.Value.nodes.Item2
                        && i1.Value.nodes.Item2 == i2.Value.nodes.Item1)
                    {
                        r1 = i1.Value.node;
                        r2 = i2.Value.node;
                        if (r1 != r2)
                            goto replace;
                    }
                }
                //RDJ is -1,-262 from FTH
                //RRP is -1,-262 from FTH
                if (i1.Value.type == InstructionType.From && i2.Value.type == InstructionType.From
                    && i1.Value.coords == i2.Value.coords
                    && i1.Value.nodes.Item1 == i2.Value.nodes.Item1
                    )
                {
                    r1 = i1.Value.node;
                    r2 = i2.Value.node;

                    goto replace;
                }
                //X is -1 from Y
                //X is -1 from Z
                if (i1.Value.type == InstructionType.From && i2.Value.type == InstructionType.From
                    && i1.Value.coords == i2.Value.coords
                    && i1.Value.node == i2.Value.node
                    )
                {
                    r1 = i1.Value.nodes.Item1;
                    r2 = i2.Value.nodes.Item1;

                    goto replace;
                }
                //Y is +1 from X
                //Z is -1 from Y
                if (i1.Value.type == InstructionType.From && i2.Value.type == InstructionType.From
                    && i1.Value.coords == -i2.Value.coords
                    && i1.Value.node == i2.Value.nodes.Item1
                    )
                {
                    r1 = i1.Value.nodes.Item1;
                    r2 = i2.Value.node;
                    if (r1 != r2)
                        goto replace;
                }
                //Z is +1 from Y
                //Y is -1 from X
                if (i1.Value.type == InstructionType.From && i2.Value.type == InstructionType.From
                    && i1.Value.coords == -i2.Value.coords
                    && i1.Value.nodes.Item1 == i2.Value.node
                    )
                {
                    r1 = i1.Value.node;
                    r2 = i2.Value.nodes.Item1;
                    if (r1 != r2)
                        goto replace;
                }
            }
        break;
    replace:;
        if (r2 == "X")
            (r1, r2) = (r2, r1);

        eliminated.Add(r2);

        instructions = instructions.Select(kvp => new KeyValuePair<int, (InstructionType type, string node, int coords, (string, string) nodes)>(
            kvp.Key, (kvp.Value.type,
            kvp.Value.node == r2 ? r1 : kvp.Value.node,
            kvp.Value.coords,
            (kvp.Value.nodes.Item1 == r2 ? r1 : kvp.Value.nodes.Item1, kvp.Value.nodes.Item2 == r2 ? r1 : kvp.Value.nodes.Item2))))
            .DistinctBy(kvp => kvp.Value).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

        var HFMTW = instructions.Where(kvp => kvp.Value.type == InstructionType.Between && kvp.Value.node == "HFMTW").ToArray();
        if (HFMTW.Length < 2)
        {

        }
    }

    var nodes = new Dictionary<string, int>();
    foreach (var i in instructions.Where(kvp => kvp.Value.type == InstructionType.At).Select(kvp => kvp.Key).ToArray())
    {
        nodes[instructions[i].node] = instructions[i].coords;
        instructions.Remove(i);
    }

    int count = 0;
    var queue = new Queue<int>(instructions.Keys);
    while (queue.Any())
    {
        count++;
        var i = queue.Dequeue();
        var instruction = instructions[i];
        switch (instruction.type)
        {
            case InstructionType.From:
                if (nodes.ContainsKey(instruction.nodes.Item1))
                    nodes[instruction.node] = nodes[instruction.nodes.Item1] + instruction.coords;
                else if (nodes.ContainsKey(instruction.node))
                    nodes[instruction.nodes.Item1] = nodes[instruction.node] - instruction.coords;
                else
                    queue.Enqueue(i);
                break;
            case InstructionType.Between:
                bool removed = false;
                if (nodes.ContainsKey(instruction.nodes.Item1) && nodes.ContainsKey(instruction.nodes.Item2))
                {
                    removed = true;
                    nodes[instruction.node] = (nodes[instruction.nodes.Item1] + nodes[instruction.nodes.Item2]) / 2;
                }
                else if (nodes.ContainsKey(instruction.node) && nodes.ContainsKey(instruction.nodes.Item1))
                {
                    removed = true;
                    nodes[instruction.nodes.Item2] = 2 * nodes[instruction.node] - nodes[instruction.nodes.Item1];
                }
                else if (nodes.ContainsKey(instruction.node) && nodes.ContainsKey(instruction.nodes.Item2))
                {
                    removed = true;
                    nodes[instruction.nodes.Item1] = 2 * nodes[instruction.node] - nodes[instruction.nodes.Item2];
                }
                else
                {
                    queue.Enqueue(i);
                }
                break;
            default: throw new();
        }
        if (count > 10000000) break;
    }
done:
    var left = instructions.Where(kvp => queue.Contains(kvp.Key)).Select(kvp => kvp.Value).ToList();
    Console.WriteLine(nodes["SHOVEL"]);

}

solveFor(true);
solveFor(false);

Console.WriteLine();
enum InstructionType
{
    At,
    Between,
    From
}