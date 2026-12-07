//A is at 10606,13707
//B is +17,-161 from A
//C is -91,+60 from D
//E is at 10379,13888
//G is +0,-0 from H
//SHOVEL is between F and C
//F is at 9960,13817
//D is between E and B
var instructions = File.ReadAllLines("input.txt").Select((str,i) => (str,i))
    .ToDictionary(tp => tp.i, tp => {
        if (tp.str.Contains("is at"))
        {
            var sp = tp.str.Split(" is at ");
            var coords = sp[1].Split(",").Select(int.Parse).ToArray();
            return (type: InstructionType.At, node: sp[0], coords: new int [] {coords[0], coords[1] }, nodes: new string []{ });
        }
        if (tp.str.Contains("from"))
        {
            var sp = tp.str.Split(" is ");
            var node = sp[0];
            var sp2 = sp[1].Split(" from "); 
            var coords = sp2[0].Split(",").Select(int.Parse).ToArray();
            return (type: InstructionType.From, node: sp[0], coords: new int[] { coords[0], coords[1] }, nodes: new string[] { sp2[1]});
        }
        if (tp.str.Contains("between"))
        {
            //D is between E and B
            var sp = tp.str.Split(" is between ");
            var sp2 = sp[1].Split(" and ");
            return (type: InstructionType.Between, node: sp[0], coords: new int[] { }, nodes: sp2);
        }
        throw new();
    });

var nodes = new Dictionary<string, (int x, int y)>();
foreach (var i in instructions.Where(kvp => kvp.Value.type == InstructionType.At).Select(kvp => kvp.Key).ToArray())
{
    nodes[instructions[i].node] = (instructions[i].coords[0], instructions[i].coords[1]);
    instructions.Remove(i);
}

var queue = new Queue<int>(instructions.Keys);
while (queue.Any())
{
    var i = queue.Dequeue();
    var instruction = instructions[i];
    switch (instruction.type)
    {
        case InstructionType.From:
            if (nodes.ContainsKey(instruction.nodes[0]))
            {
                (int x, int y) = nodes[instruction.nodes[0]];
                nodes[instruction.node] = (x + instruction.coords[0], y +  instruction.coords[1]);
                if (instruction.node == "SHOVEL") goto done;
            }
            else
            {
                queue.Enqueue(i);
            }
            break;
        case InstructionType.Between:
            if (nodes.ContainsKey(instruction.nodes[0]) && nodes.ContainsKey(instruction.nodes[1]))
            {
                (int x1, int y1) = nodes[instruction.nodes[0]];
                (int x2, int y2) = nodes[instruction.nodes[1]];
                nodes[instruction.node] = ((x1 + x2) / 2, (y1 + y2) / 2);
                if (instruction.node == "SHOVEL") goto done;
            }
            else
            {
                queue.Enqueue(i);
            }
            break;
        default: throw new();
    }
}
done:
Console.WriteLine(nodes["SHOVEL"]);

enum InstructionType
{
    At,
    Between,
    From
}
