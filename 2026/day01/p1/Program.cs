// See https://aka.ms/new-console-template for more information

//var filereader = new StreamReader("R:\\source\\AOC26-day1\\AOC26-day1\\test.txt");
var filereader = new StreamReader("R:\\source\\AOC26-day1\\AOC26-day1\\input.txt");

string? line;
Dictionary<string, int> lines = new Dictionary<string, int>();

while ((line = filereader.ReadLine()) != null)
{
    if (lines.ContainsKey(line))
    {
        lines[line]++;
    }
    else
    {
        lines.Add(line, 1);
    }
}

filereader.Close();

var top3 = lines.OrderByDescending(x => x.Value).Take(3).ToList();

int answer = 1;
foreach(var i in top3)
{
    Console.WriteLine(i.Key);
    answer *= int.Parse(i.Key);
}

Console.WriteLine(answer);
