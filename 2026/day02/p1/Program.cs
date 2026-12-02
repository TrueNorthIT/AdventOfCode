// See https://aka.ms/new-console-template for more information

//var instruction = new StreamReader("R:\\source\\AOC26-day1\\AOC26-day1\\test.txt");
var instruction = new StreamReader("R:\\source\\AOC26-day1\\AOC26-day1\\input.txt");

bool notDone = true;
int waypoint;
int distance = 0;
int previousWaypointValue = 0;
int currentWaypointValue = 0;
int loop = 0;
while(notDone)
{
    Console.WriteLine("-----");
    previousWaypointValue = currentWaypointValue;
    if (previousWaypointValue == 0) previousWaypointValue++;
    waypoint = instruction.Read();
    if (waypoint == -1) break;
    Console.WriteLine("Current Letter: " + (char)waypoint);
    currentWaypointValue = GetDistance((char)waypoint);
    Console.WriteLine("Previous Waypoint Value: " + previousWaypointValue);
    Console.WriteLine("Current Waypoint Value: " + currentWaypointValue);

    if((previousWaypointValue - currentWaypointValue) > 0 && loop != 0)
    {
        distance += (currentWaypointValue + (6 - previousWaypointValue));
        if (loop != 0) Console.WriteLine("Adjusted Offset: " + (currentWaypointValue + (6 - previousWaypointValue)));
        Console.WriteLine("looped");
    }
    else if (currentWaypointValue - previousWaypointValue == 0)
    {
        distance += 6;
        Console.WriteLine("Full 360");
    }
    else
    {
        distance += currentWaypointValue - previousWaypointValue;
        Console.WriteLine("same loop");
    }
    notDone = !(waypoint == -1);
    Console.WriteLine(distance);
    loop++;
}

Console.WriteLine(distance);

static int GetDistance(char c) =>
    c switch
    {
        'r' => 1,
        'o' => 2,
        'y' => 3,
        'g' => 4,
        'b' => 5,
        'v' => 6,
        '_' => 0
    };