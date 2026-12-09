var grid1 = File.ReadAllLines("input.txt");
char[][] grid = [Enumerable.Repeat('#', grid1.First().Length + 2).ToArray(), .. grid1.Select(str => $"X{str}X".ToArray()), Enumerable.Repeat('#', grid1.First().Length + 2).ToArray()];

var right = "-LF";
var right1 = "-LF.";
var left = "-7J";
var left1 = "-7J.";
var up = "|JL";
var up1 = "|JL.";
var down = "|7F";
var down1 = "|7F.";

Dictionary<char, int> factors = new() {
    { '|', 2},
    { '-', 3},
    { 'F', 5},
    { '7', 7},
    { 'L', 11},
    { 'J', 13},
};

bool any;
do
{
    any = false;
    for (int r = 1; r < grid.Length - 1; r++)
    {
        for (int c = 1; c < grid.First().Length - 1; c++)
        {
            if (grid[r][c] != '.')
                continue;

            var valid = getValid(r, c);
            if (valid != '.')
            {
                grid[r][c] = valid;
                any = true;
            }
        }
    }
    var str = grid.Select(arr => String.Join("", arr)).ToArray();
}
while (any);

Console.WriteLine(score());


char getValid(int r, int c)
{
    var poss = new HashSet<char>("-|LJF7");
    
    if (!right1.Contains(grid[r][c - 1]) || !left1.Contains(grid[r][c + 1]))
        poss.Remove('-');
    if (down.Contains(grid[r-1][c]) || up.Contains(grid[r+1][c]))
        poss.Remove('-');

    if (!down1.Contains(grid[r - 1][c]) || !up1.Contains(grid[r+1][c]))
        poss.Remove('|');
    if (right.Contains(grid[r][c - 1]) || left.Contains(grid[r][c + 1]))
        poss.Remove('|');

    if (!down1.Contains(grid[r - 1][c]) || !left1.Contains(grid[r][c + 1]))
        poss.Remove('L');
    if (right.Contains(grid[r][c - 1]) || up.Contains(grid[r + 1][c]))
        poss.Remove('L');

    if (!down1.Contains(grid[r - 1][c]) || !right1.Contains(grid[r][c - 1]))
        poss.Remove('J');
    if (left.Contains(grid[r][c + 1]) || up.Contains(grid[r + 1][c]))
        poss.Remove('J');

    if (!up1.Contains(grid[r + 1][c]) || !left1.Contains(grid[r][c + 1]))
        poss.Remove('F');
    if (right.Contains(grid[r][c - 1]) || down.Contains(grid[r - 1][c]))
        poss.Remove('F');

    if (!up1.Contains(grid[r + 1][c]) || !right1.Contains(grid[r][c - 1]))
        poss.Remove('7');
    if (left.Contains(grid[r][c + 1]) || down.Contains(grid[r - 1][c]))
        poss.Remove('7');

    //now filter any that co
    if (poss.Count == 1)
        return poss.First();

    return '.';
}


long score()
{
    long res = 0;
    for (int r = 1; r < grid.Length - 1; r++)
    {
        for (int c = 1; c < grid.First().Length - 1; c++)
        {
            if (grid[r][c] != '.' && grid[r][c] != '#')
            {
                res += factors[grid[r][c]] * (1 + (r - 1) + 1000 * (c - 1));
            }
        }
    }
    return res;
}