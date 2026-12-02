#include <stdio.h>
#include <stdlib.h>

struct Waypoint
{
    char colour;
    struct Waypoint *next;
};

int main()
{
    struct Waypoint waypoints[] = {
        { 'r', &waypoints[1] },
        { 'o', &waypoints[2] }, 
        { 'y', &waypoints[3] }, 
        { 'g', &waypoints[4] }, 
        { 'b', &waypoints[5] }, 
        { 'v', &waypoints[0] }};
    FILE *file = fopen("input.txt", "r");
    if (file == NULL)
    {
        perror("Error opening file");
        return 1;
    }
    char *program_input = malloc(100 * sizeof(char));
    int capacity = 100;
    int i = 0;
    int c;
    while ((c = fgetc(file)) != EOF)
    {
        program_input[i] = c;
        i++;
        if (i >= capacity)
        {
            program_input = realloc(program_input, (capacity + 100) * sizeof(char));
            capacity += 100;
        }
    }
    program_input[i] = '\0';
    char max_order[] = { 'r', 'v', 'b', 'g', 'y', 'o' };
    char *rearranged_input = malloc(i * sizeof(char));
    int n = 0;
    for (int k = 0; k < sizeof(max_order); k++)
    {
        for (int l = 0; l < i; l++)
        {
            if (program_input[l] == max_order[k])
            {
                rearranged_input[n] = program_input[l];
                n++;
            }
        }
    }
    printf("Rearranged input: %s\n", rearranged_input);
    struct Waypoint *current = &waypoints[0];
    int distance = 0;
    for (int j = 0; j < i; j++)
    {
        while (rearranged_input[j] != '\0')
        {
            current = current->next;
            distance++;
            if (current->colour == rearranged_input[j])
            {
                break;
            }
            printf("Current colour: %c, Target colour: %c\n", current->colour, rearranged_input[j]);
        }
    }
    printf("Distance: %d\n", distance);
    free(rearranged_input);
    free(program_input);
    fclose(file);
}