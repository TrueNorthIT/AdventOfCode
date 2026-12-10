#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <ctype.h>

typedef struct
{
    size_t row;
    size_t col;
} Position;

typedef struct
{
    Position position;
    size_t moves;
} Robot;

typedef struct
{
    char **map;
    size_t map_rows;
    Robot *robots;
    size_t robot_count;
    size_t total_moves;
} Region;

int valid_move(Region *region, int new_row, int new_col)
{
    if (new_row < 0 || new_row >= region->map_rows)
    {
        return 0;
    }
    if (new_col < 0 || new_col >= strlen(region->map[new_row]))
    {
        return 0;
    }
    char cell = region->map[new_row][new_col];
    if (cell == '#' || cell == 'X')
    {
        return 0;
    }
    return 1;
}

void bfs(Region *region, Position start, size_t *moves)
{
    size_t rows = region->map_rows;
    size_t cols = strlen(region->map[0]);
    Position* queue = malloc(rows * cols * sizeof *queue);
    size_t *distances = malloc(rows * cols * sizeof *distances);
    for (size_t i = 0; i < rows * cols; i++)
    {
        distances[i] = (size_t)-1;
    }
    distances[start.row * cols + start.col] = 0;
    size_t head = 0;
    size_t tail = 0;
    queue[tail++] = start;
    int directions[4][2] = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
    while (head < tail)
    {
        Position current = queue[head++];
        size_t current_index = current.row * cols + current.col;
        if (region->map[current.row][current.col] == 'S')
        {
            *moves = distances[current_index];
            return;
        }
        for (size_t direction = 0; direction < 4; direction++)
        {
            int new_row = current.row + directions[direction][0];
            int new_col = current.col + directions[direction][1];
            if (!valid_move(region, new_row, new_col))
            {
                continue;
            }
            size_t new_index = new_row * cols + new_col;
            if (distances[new_index] == (size_t)-1)
            {
                distances[new_index] = distances[current_index] + 1;
                Position new_position = {new_row, new_col};
                queue[tail++] = new_position;
            }
        }
    }
}

int is_whitespace(const char *str)
{
    for (size_t i = 0; str[i] != '\0'; i++) {
        if (!isspace((unsigned char)str[i])) {
            return 0;
        }
    }
    return 1;
}

int main(void)
{
    FILE *file = fopen("input.txt", "r");
    if (file == NULL) {
        perror("Error opening file");
        return 1;
    }
    Region *regions = calloc(1, sizeof *regions);
    size_t region_count = 1;
    int start_new_region = 0;
    char line[1024];
    while (fgets(line, sizeof line, file) != NULL) {
        line[strcspn(line, "\r\n")] = '\0';
        if (is_whitespace(line)) {
            if (regions[region_count - 1].map_rows > 0) {
                start_new_region = 1;
            }
            continue;
        }
        if (start_new_region) {
            regions = realloc(regions, sizeof *regions * (region_count + 1));
            regions[region_count] = (Region){0};
            region_count++;
            start_new_region = 0;
        }
        Region *region = &regions[region_count - 1];
        char **map = realloc(region->map, sizeof *region->map * (region->map_rows + 1));
        region->map = map;
        region->map[region->map_rows++] = malloc(strlen(line) + 1);
        memcpy(region->map[region->map_rows - 1], line, strlen(line) + 1);
    }
    for (size_t k = 0; k < region_count; k++)
    {
        for (size_t i = 0; i < regions[k].map_rows; i++)
        {
            for (size_t j = 0; j < strlen(regions[k].map[i]); j++)
            {
                if (regions[k].map[i][j] == '@')
                {
                    regions[k].robots = realloc(regions[k].robots, sizeof(Robot) * (regions[k].robot_count + 1));
                    regions[k].robots[regions[k].robot_count].position.row = i;
                    regions[k].robots[regions[k].robot_count].position.col = j;
                    regions[k].robots[regions[k].robot_count].moves = 0;
                    regions[k].robot_count++;
                }
            }
        }
    }
    size_t total_moves = 1;
    size_t region_moves = 0;
    for (size_t k = 0; k < region_count; k++)
    {
        for (size_t i = 0; i < regions[k].robot_count; i++)
        {
            Robot *robot = &regions[k].robots[i];
            bfs(&regions[k], robot->position, &robot->moves);
            region_moves += robot->moves;
        }
        total_moves *= region_moves;
        region_moves = 0;
    }
    printf("Total moves: %zu\n", total_moves);
}