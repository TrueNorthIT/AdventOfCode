//var instruction = new StreamReader("R:\\source\\AOC26-day1\\AOC26-day1\\test.txt");
var instruction = new StreamReader("R:\\source\\AOC26-day1\\AOC26-day1\\input.txt");

char[] allChars = instruction.ReadToEnd().ToCharArray();List<char> r = new();List<char> o = new();List<char> y = new();List<char> g = new();List<char> b = new();List<char> v = new();

foreach (var c in allChars)
{
    Console.WriteLine(c);
    switch (c)
    {
        case 'r':
            r.Add(c);
            break;
        case 'o':
            o.Add(c);
            break;
        case 'y':
            y.Add(c);
            break;
        case 'g':
            g.Add(c);
            break;
        case 'b':
            b.Add(c);
            break;
        case 'v':
            v.Add(c);
            break;
        default:
            break;
    }
}

List<List<char>> lists = new() { r, v, b, g, y, o };List<char> joined = lists.SelectMany(list => list).ToList();

bool notDone = true;char waypoint;int distance = 0;int previousWaypointValue = 0;int currentWaypointValue = 0;int loop = 0;
foreach(char character in joined)
{
    previousWaypointValue = currentWaypointValue;
    if (previousWaypointValue == 0) previousWaypointValue++;
    waypoint = character;
    if (waypoint == -1) break;
    currentWaypointValue = GetDistance(waypoint);

    if ((previousWaypointValue - currentWaypointValue) > 0 && loop != 0)
    {
        distance += (currentWaypointValue + (6 - previousWaypointValue));
    }
    else if (currentWaypointValue - previousWaypointValue == 0)
    {
        distance += 6;
    }
    else
    {
        distance += currentWaypointValue - previousWaypointValue;
    }
    notDone = !(waypoint == -1);
    loop++;
}

static int GetDistance(char c) =>
    c switch
    {
        'r' => 1,
        'o' => 2,
        'y' => 3,
        'g' => 4,
        'b' => 5,
        'v' => 6,
        _ => 0
    };