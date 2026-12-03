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
    while(!feof(file))
    {
        for (int i = 0; i < rows; i++)
        {
            fgets(buffer, sizeof(buffer), file);
            for (int j = 0; j < cols; j++)
            {
                map[j][i] = buffer[j];
            }
        }
    }
    int numberOfSquares = 0;
    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < cols; j++)
        {
            if (map[j][i] == '#')
            {
                int k = 1;
                while ((j + k < cols) && (i + k < rows))
                {
                    if (map[j + k][i + k] == '#' && map[j + k][i] == '#' && map[j][i + k] == '#')
                    {
                        numberOfSquares++;
                    }
                    k++;
                }
            }
        }
    }
    printf("Number of squares: %d\n", numberOfSquares);
}