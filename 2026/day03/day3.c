#include <stdio.h>
#include <stdlib.h>
#include <string.h>

int main()
{
    FILE *file = fopen("input.txt", "r");
    if (file == NULL)
    {
        perror("Error opening file");
        return 1;
    }
    int rows = 0;
    int cols = 0;
    char buffer[1024];
    while (fgets(buffer, sizeof(buffer), file) != NULL)
    {
        rows++;
        if (cols == 0)
        {
            for (int i = 0; buffer[i] != '\n' && buffer[i] != '\0'; i++)
            {
                cols++;
            }
        }
    }
    char **map = malloc(cols * sizeof(char *));
    for (int i = 0; i < cols; i++)
    {
        map[i] = malloc(rows * sizeof(char));
    }
    rewind(file);
    for (int i = 0; i < rows; i++)
    {
        fgets(buffer, sizeof(buffer), file);
        for (int j = 0; j < cols; j++)
        {
            map[j][i] = buffer[j];
        }
    }
    int numberOfSquares = 0;
    int limit = (rows < cols ? rows : cols) - 1;
    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < cols; j++)
        {
            if (map[j][i] == '#')
            {
                for (int dx = -limit; dx <= limit; dx++)
                {
                    for (int dy = -limit; dy <= limit; dy++)
                    {
                        if (dx == 0 && dy == 0)
                        {
                            continue;
                        }
                        int x1 = j + dx;
                        int y1 = i + dy;
                        int x2 = j - dy;
                        int y2 = i + dx;
                        int x3 = j + dx - dy;
                        int y3 = i + dy + dx;
                        if (x1 < 0 || x1 >= cols || y1 < 0 || y1 >= rows ||
                            x2 < 0 || x2 >= cols || y2 < 0 || y2 >= rows ||
                            x3 < 0 || x3 >= cols || y3 < 0 || y3 >= rows)
                        {
                            continue;
                        }
                        if (i > y1 || (i == y1 && j > x1) ||
                            i > y2 || (i == y2 && j > x2) ||
                            i > y3 || (i == y3 && j > x3))
                        {
                            continue;
                        }
                        if (map[x1][y1] == '#' && map[x2][y2] == '#' && map[x3][y3] == '#')
                        {
                            numberOfSquares++;
                        }
                    }
                }
            }
        }
    }
    printf("Number of squares: %d\n", numberOfSquares);
}