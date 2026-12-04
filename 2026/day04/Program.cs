var barcodes = File.ReadAllLines("input.txt").ToList();
barcodes.Add(String.Join("", barcodes));

List<int> solutions = [];
foreach (var barcode in barcodes)
{
    for (int i = 0; i < barcode.Length; i++)
    {
        var instruction = barcode[0..(i+1)].ToArray();
        for (int x = 0; x < int.MaxValue; x++)
        {
            for (int y = 0; y < instruction.Length; y++)
            {
                var offset = x * instruction.Length + y;
                if (offset >= barcode.Length)
                {
                    solutions.Add(instruction.Length);
                    goto found;
                }
                if (instruction[y] == '?')
                {
                    if (barcode[offset] != '?')
                        instruction[y] = barcode[offset];
                }
                else if (barcode[offset] != '?' && instruction[y] != barcode[offset])
                    goto next;
            }
        }
    next:;
    }
found:;
}
Console.WriteLine($"P1: {solutions.Sum() - solutions.Last()}, P2: {solutions.Last()}");