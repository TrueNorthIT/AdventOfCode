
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

    HashSet<string> allNodes = [];
    foreach (var instruction in instructions)
    {
        allNodes.Add(instruction.Value.node);
        if (instruction.Value.type == InstructionType.Between)
        {
            allNodes.Add(instruction.Value.nodes.Item1);
            allNodes.Add(instruction.Value.nodes.Item2);
        }
        if (instruction.Value.type == InstructionType.From)
        {
            allNodes.Add(instruction.Value.nodes.Item1);
        }
    }
    Console.WriteLine($"Nodes: {allNodes.Count}");

    var nodeMap = allNodes.Select((str, i) => (str, i)).ToDictionary(tp => tp.str, tp => tp.i);

    double[][] matrix = new double[instructions.Count][];
    int i = 0;
    foreach (var instruction in instructions)
    {
        matrix[i] = new double[nodeMap.Count + 1];
        switch (instruction.Value.type)
        {
            case InstructionType.At:
                matrix[i][nodeMap[instruction.Value.node]] = 1;
                matrix[i][nodeMap.Count] = instruction.Value.coords;
                break;
            case InstructionType.From:
                //A is -1 from B
                //A = B - 1
                //A - B = -1
                matrix[i][nodeMap[instruction.Value.node]] = 1;
                matrix[i][nodeMap[instruction.Value.nodes.Item1]] = -1;
                matrix[i][nodeMap.Count] = instruction.Value.coords;
                break;
            case InstructionType.Between:
                // A is between B and C
                // A = (B + C) / 2
                // 2 * A - B - C = 0
                matrix[i][nodeMap[instruction.Value.node]] = 2;
                matrix[i][nodeMap[instruction.Value.nodes.Item1]] = -1;
                matrix[i][nodeMap[instruction.Value.nodes.Item2]] = -1;
                matrix[i][nodeMap.Count] = 0;
                break;
        }
        i++;
    }
    int c = 0;
    for (int r = 0; r < instructions.Count; r++)
    {
    nextCol:;
        //move a 1 into the first column by swapping rows and multiplying
        if (matrix[r][c] == 0)
        {
            for (int s = r + 1; s < instructions.Count; s++)
            {
                if (matrix[s][c] != 0)
                {
                    (matrix[s], matrix[r]) = (matrix[r], matrix[s]);
                    break;
                }
            }
        }
        if (matrix[r][c] == 0)
        {
            c++;
            goto nextCol;
        }

        if (matrix[r][c] != 0)
        {
            //eliminate column c from r+1 onwards
            for (int s = r + 1; s < instructions.Count; s++)
            {
                if (matrix[s][c] != 0)
                {
                    double f = matrix[s][c] / matrix[r][c];
                    for (int c1 = 0; c1 <= nodeMap.Count; c1++)
                    {
                        matrix[s][c1] = matrix[s][c1] - f * matrix[r][c1];
                    }
                }
            }
        }
        c++;
    }

    var colX = nodeMap["X"];
    Dictionary<int, double> found = [];
    for (int r = 0; r < instructions.Count; r++)
    {
        var nonEmpty = matrix[r].Take(nodeMap.Count).Where(db => db != 0).ToArray();
        if (nonEmpty.Length == 1)
        {
            var value = matrix[r][nodeMap.Count] / nonEmpty.Single();
            var col = matrix[r].Select((db, i) => (db, i)).Where(tp => tp.db != 0).First().i;
            found[col] = value;
        }
    }
    Console.WriteLine($"{(forx ? "X" : "Y")}={found[colX]}");
}
solveFor(true);
solveFor(false);
enum InstructionType
{
    At,
    Between,
    From
}
