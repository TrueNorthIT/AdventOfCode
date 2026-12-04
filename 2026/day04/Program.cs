var barcodes = File.ReadAllLines("input2.txt");

int p1 = 0;
foreach (var barcode in barcodes)
{
    for (int i = 0; i < barcode.Length; i++)
    {
        var instruction = barcode[0..(i+1)].ToArray();
        for (int x = 0; x < int.MaxValue; x++)
        {
            for (int y = 0; y < instruction.Length; y++)
            {
                if (x * instruction.Length + y >= barcode.Length)
                {
                    p1 += instruction.Length;
                    goto found;
                }
                if (instruction[y] == '?' && barcode[x * instruction.Length + y] != '?')
                    instruction[y] = barcode[x * instruction.Length + y];
                if (instruction[y] != '?' && barcode[x * instruction.Length + y] != '?' && instruction[y] != barcode[x * instruction.Length + y])
                    goto next;
            }
        }
    next:;
    }
found:;
}
Console.WriteLine($"P1: {p1}");