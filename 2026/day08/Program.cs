var lines = File.ReadAllLines("input.txt");
var seed = lines[0].Split(' ')[1];
var start = int.Parse(lines[1].Split(": ")[1]);
var length = int.Parse(lines[2].Split(": ")[1]);

List<char> password = seed.ToList();
long step = 0;
while (password.Count < 100000000)
{
    for (long n = step + step; n >= step; n--)
    {
        password.Add(password[(int)n]);
    }
    step++;
}

var all = string.Join("", password);
var final = String.Join("",password[(start-1)..(start + length - 1)]);

Console.WriteLine(final);

var offset = 100000000000000;
step = 1;
while (true)
{
    long L1 = seed.Length + step * (step + 1) / 2;
    long L2 = seed.Length + (step + 1) * (step + 2) / 2;

    if (L2 >= offset + start)
    {
        //we have the first L1 characters after step steps
        //generate enough new characters to cover the password we want
        List<char> p2 = [];
        while (L1 + p2.Count <= offset + start + length)
        {
            for (long n = step + step; n >= step; n--)
            {
                p2.Add(password[(int)n]);
            }
            step++;
        }
        var ans = string.Join("",p2[(int)(offset + start - L1 - 1)..].Take(length));
    }
    step++;
}
