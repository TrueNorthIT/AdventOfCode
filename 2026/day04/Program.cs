var barcodes = File.ReadAllLines("input.txt");
int solve(string barcode) =>
    Enumerable.Range(1, barcode.Length).First(i => 
    {
        var instr = barcode[0..i].ToArray();
        for (var x = 0; x < barcode.Length; x++)
            if (instr[x % i] == '?')
                instr[x % i] = barcode[x];
            else if (barcode[x] != '?' && instr[x % i] != barcode[x])
                return false;
        return true;
    });
Console.WriteLine((barcodes.Sum(solve), solve(String.Join("",barcodes))));