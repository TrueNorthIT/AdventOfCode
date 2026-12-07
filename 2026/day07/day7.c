#include <stdio.h>
#include <stdlib.h>
#include <string.h>

typedef struct Coordinates Coordinates;
typedef struct LocationInstruction LocationInstruction;

struct Coordinates
{
    char ID;
    int x;
    int y;
};

struct LocationInstruction
{
    int type;
    size_t location;
    size_t first;
    size_t second;
    int x;
    int y;
};

enum
{
    LOCATION_AT,
    LOCATION_BETWEEN,
    LOCATION_FROM
};

double abs_val(double val)
{
    return val < 0 ? -val : val;
}

size_t find_location_index(char **location_ids, size_t *location_count, char *id)
{
    for (size_t i = 0; i < *location_count; i++)
    {
        if (strcmp(location_ids[i], id) == 0)
        {
            return i;
        }
    }
    size_t index = *location_count;
    strcpy(location_ids[index], id);
    (*location_count)++;
    return index;
}

LocationInstruction parse_instruction(char **location_ids, size_t *location_count, char *instruction)
{
    if(strstr(instruction, "at") != NULL)
    {
        char id[100];
        int x, y;
        sscanf(instruction, "%s is at %d,%d", id, &x, &y);
        size_t location_index = find_location_index(location_ids, location_count, id);
        LocationInstruction loc_inst = {LOCATION_AT, location_index, 0, 0, x, y};
        return loc_inst;
    }
    else if(strstr(instruction, "between") != NULL)
    {
        char id[100], first_id[100], second_id[100];
        sscanf(instruction, "%s is between %s and %s", id, first_id, second_id);
        size_t location_index = find_location_index(location_ids, location_count, id);
        size_t first_index = find_location_index(location_ids, location_count, first_id);
        size_t second_index = find_location_index(location_ids, location_count, second_id);
        LocationInstruction loc_inst = {LOCATION_BETWEEN, location_index, first_index, second_index, 0, 0};
        return loc_inst;
    }
    else
    {
        char id[100], source_id[100];
        int x, y;
        sscanf(instruction, "%s is %d,%d from %s", id, &x, &y, source_id);
        size_t location_index = find_location_index(location_ids, location_count, id);
        size_t source_index = find_location_index(location_ids, location_count, source_id);
        LocationInstruction loc_inst = { LOCATION_FROM, location_index, source_index, 0, x, y };
        return loc_inst;
    }
}

void solve_locations(LocationInstruction *rules, size_t rule_count, size_t location_count, Coordinates *coordinates)
{
    size_t column_count = location_count + 2;
    double *matrix = calloc(rule_count * (column_count), sizeof(double));
    for (size_t i = 0; i < rule_count; i++)
    {
        size_t row = i * column_count;
        if (rules[i].type == LOCATION_AT)
        {
            matrix[row + rules[i].location] += 1;
            matrix[row + location_count] = rules[i].x;
            matrix[row + location_count + 1] = rules[i].y;
        }
        else if (rules[i].type == LOCATION_BETWEEN)
        {
            matrix[row + rules[i].location] += 2;
            matrix[row + rules[i].first] -= 1;
            matrix[row + rules[i].second] -= 1;
        }
        else
        {
            matrix[row + rules[i].location] += 1;
            matrix[row + rules[i].first] -= 1;
            matrix[row + location_count] = rules[i].x;
            matrix[row + location_count + 1] = rules[i].y;
        }
    }
    size_t *pivot_columns = malloc(location_count * sizeof(*pivot_columns));
    size_t pivot_row = 0;
    for (size_t pivot_col = 0; pivot_col < location_count && pivot_row < rule_count; pivot_col++)
    {
        size_t selected_row = pivot_row;
        for (size_t row = pivot_row + 1; row < rule_count; row++)
        {
            if (abs_val(matrix[row * column_count + pivot_col]) > abs_val(matrix[selected_row * column_count + pivot_col]))
            {
                selected_row = row;
            }
        }
        if (abs_val(matrix[selected_row * column_count + pivot_col]) < 1e-9)
        {
            continue;
        }
        for (size_t col = 0; col < column_count; col++)
        {
            double temp = matrix[pivot_row * column_count + col];
            matrix[pivot_row * column_count + col] = matrix[selected_row * column_count + col];
            matrix[selected_row * column_count + col] = temp;
        }
        double pivot = matrix[pivot_row * column_count + pivot_col];
        for (size_t col = 0; col < column_count; col++)
        {
            matrix[pivot_row * column_count + col] /= pivot;
        }
        for (size_t row = 0; row < rule_count; row++)
        {
            if (row == pivot_row)
            {
                continue;
            }
            double factor = matrix[row * column_count + pivot_col];
            for (size_t col = 0; col < column_count; col++)
            {
                matrix[row * column_count + col] -= factor * matrix[pivot_row * column_count + col];
            }
            matrix[row * column_count + pivot_col] = 0.0;
        }
        pivot_columns[pivot_row] = pivot_col;
        pivot_row++;
    }
    for (size_t row = 0; row < pivot_row; row++)
    {
        size_t location = pivot_columns[row];
        double x = matrix[row * column_count + location_count];
        double y = matrix[row * column_count + location_count + 1];
        coordinates[location].x = (int)(x + (x < 0 ? -0.5 : 0.5));
        coordinates[location].y = (int)(y + (y < 0 ? -0.5 : 0.5));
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
    size_t instructions_size = 100;
    size_t i = 0;
    char* line = malloc(100 * sizeof(char));
    while (fgets(line, 100, file) != NULL)
    {
        strcpy(instructions[i], line);
        i++;
        if (i >= instructions_size)
        {
            instructions_size *= 2;
            instructions = realloc(instructions, instructions_size * sizeof(char *));
            for (size_t j = i; j < instructions_size; j++)
            {
                instructions[j] = malloc(100 * sizeof(char));
            }
        }
    }
    size_t location_count = 0;
    char **location_ids = malloc(i * 3 * sizeof(*location_ids));
    for (size_t j = 0; j < (i * 3); j++)
    {
        location_ids[j] = malloc(100 * sizeof(*location_ids[j]));
    }
    LocationInstruction *rules = malloc(i * sizeof(*rules));
    for (size_t r = 0; r < i; r++)
    {
        rules[r] = parse_instruction(location_ids, &location_count, instructions[r]);
    }
    Coordinates *coordinates = malloc(location_count * sizeof(*coordinates));
    solve_locations(rules, i, location_count, coordinates);
    size_t shovel = find_location_index(location_ids, &location_count, "SHOVEL");
    size_t X = find_location_index(location_ids, &location_count, "X");
    printf("Coordinates of shovel: %d %d\n", coordinates[shovel].x, coordinates[shovel].y);
    printf("Coordinates of X: %d %d\n", coordinates[X].x, coordinates[X].y);
}