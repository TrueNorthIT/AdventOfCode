#include <stdio.h>
#include <stdlib.h>
#include <string.h>

typedef struct Coordinates Coordinates;

struct Coordinates
{
    char ID;
    int x;
    int y;
};

char* find_instruction(char** instructions, size_t instructions_count, const char* id)
{
    for (size_t i = 0; i < instructions_count; i++)
    {
        char instruction_id[100];
        sscanf(instructions[i], "%99s", instruction_id);
        if (strcmp(instruction_id, id) == 0)
        {
            return instructions[i];
        }
    }
    return NULL;
}

Coordinates find_coordinates(char** instructions, char* instruction, size_t instructions_count, int is_shovel)
{
    if (strstr(instruction, "between") != NULL)
    {
        char first_id[100];
        char second_id[100];
        sscanf(instruction, "%*s %*s %*s %99s %*s %99s", first_id, second_id);
        Coordinates first_coordinate = find_coordinates(instructions, find_instruction(instructions, instructions_count, first_id), instructions_count, 0);
        Coordinates second_coordinate = find_coordinates(instructions, find_instruction(instructions, instructions_count, second_id), instructions_count, 0);
        if (is_shovel)
        {
            return (Coordinates){.ID = '!', .x = (first_coordinate.x + second_coordinate.x) / 2, .y = (first_coordinate.y + second_coordinate.y) / 2};
        }
        return (Coordinates){.ID = instruction[0], .x = (first_coordinate.x + second_coordinate.x) / 2, .y = (first_coordinate.y + second_coordinate.y) / 2};
    }
    else if (strstr(instruction, "from") != NULL)
    {
        int offset_x;
        int offset_y;
        char id[100];
        sscanf(instruction, "%*s %*s %d,%d %*s %99s", &offset_x, &offset_y, id);
        Coordinates from_coordinates = find_coordinates(instructions, find_instruction(instructions, instructions_count, id), instructions_count, 0);
        return (Coordinates){.ID = instruction[0], .x = from_coordinates.x + offset_x, .y = from_coordinates.y + offset_y};
    }
    else
    {
        int x;
        int y;
        sscanf(instruction, "%*s %*s %*s %d,%d", &x, &y);
        return (Coordinates){.ID = instruction[0], .x = x, .y = y};
    }
}

int main() 
{
    FILE *file = fopen("input.txt", "r");
    if (file == NULL) {
        perror("Error opening file");
        return 1;
    }
    char** instructions = malloc(100 * sizeof(char*));
    for (int i = 0; i < 100; i++) {
        instructions[i] = malloc(100 * sizeof(char));
    }
    char* shovel = malloc(100 * sizeof(char));
    size_t instructions_size = 100;
    size_t i = 0;
    char* line = malloc(100 * sizeof(char));
    while (fgets(line, 100, file) != NULL) {
        if (strstr(line, "SHOVEL") != NULL)
        {
            strcpy(shovel, line);
        }
        else
        {
            strcpy(instructions[i], line);
            i++;
            if (i >= instructions_size) 
            {
                instructions_size *= 2;
                instructions = realloc(instructions, instructions_size * sizeof(char*));
                for (size_t j = i; j < instructions_size; j++) 
                {
                    instructions[j] = malloc(100 * sizeof(char));
                }
            }
        }
    }
    Coordinates shovel_coordinates = find_coordinates(instructions, shovel, i, 1);
    printf("SHOVEL: %d %d", shovel_coordinates.x, shovel_coordinates.y);
    printf("\n");
}