#include <stdio.h>
#include <stdlib.h>
#include <string.h>

typedef struct Light Light;

struct Light
{
    int light_id;
    int *connections;
    size_t connection_count;
};

size_t find_light_index(const Light *lights, size_t light_count, int light_id)
{
    for (size_t i = 0; i < light_count; i++)
    {
        if (lights[i].light_id == light_id)
        {
            return i;
        }
    }
    return light_count;
}

void add_connection(Light *light, int connection_id)
{
    for (size_t i = 0; i < light->connection_count; i++)
    {
        if (light->connections[i] == connection_id)
        {
            return;
        }
    }
    int *connections = realloc(light->connections, sizeof(*light->connections) * (light->connection_count + 1));
    light->connections = connections;
    light->connections[light->connection_count++] = connection_id;
}

void calculate_distances(const Light *lights, size_t light_count, const size_t *index_by_id, size_t start, size_t *distances, size_t *queue)
{
    for (size_t i = 0; i < light_count; i++)
    {
        distances[i] = (size_t)-1;
    }
    size_t head = 0;
    size_t tail = 0;
    distances[start] = 0;
    queue[tail++] = start;
    while (head < tail)
    {
        size_t current = queue[head++];
        for (size_t i = 0; i < lights[current].connection_count; i++)
        {
            size_t neighbor = index_by_id[lights[current].connections[i]];
            if (distances[neighbor] == (size_t)-1)
            {
                distances[neighbor] = distances[current] + 1;
                queue[tail++] = neighbor;
            }
        }
    }
}

int main()
{
    FILE *file = fopen("input.txt", "r");
    if (!file)
    {
        perror("Failed to open input file");
        return 1;
    }
    size_t lights_capacity = 1000;
    size_t light_count = 0;
    Light *lights = malloc(sizeof(*lights) * lights_capacity);
    char* line = malloc(1024 * sizeof(char));
    while (fgets(line, 1024, file) != NULL)
    {
        char *separator = strchr(line, '-');
        *separator = '\0';
        Light light = {atoi(line), NULL, 0};
        char *token = separator + 1;
        while (*token != '\0')
        {
            char *delimiter_position = strchr(token, ',');
            char delimiter = delimiter_position == NULL ? '\0' : *delimiter_position;
            if (delimiter_position != NULL)
            {
                *delimiter_position = '\0';
            }
            if (*token != '\0')
            {
                int *connections = realloc(light.connections, sizeof(*light.connections) * (light.connection_count + 1));
                light.connections = connections;
                light.connections[light.connection_count++] = atoi(token);
            }
            if (delimiter != ',')
            {
                break;
            }
            token = delimiter_position + 1;
        }
        if (light_count == lights_capacity)
        {
            size_t new_capacity = lights_capacity * 2;
            Light *new_lights = realloc(lights, sizeof(*lights) * new_capacity);
            lights = new_lights;
            lights_capacity = new_capacity;
        }
        lights[light_count++] = light;
    }
    for (size_t i = 0; i < light_count; i++)
    {
        size_t connection_count = lights[i].connection_count;
        for (size_t j = 0; j < connection_count; j++)
        {
            int connected_id = lights[i].connections[j];
            if (find_light_index(lights, light_count, connected_id) == light_count)
            {
                if (light_count == lights_capacity)
                {
                    size_t new_capacity = lights_capacity * 2;
                    Light *new_lights = realloc(lights, sizeof(*lights) * new_capacity);
                    lights = new_lights;
                    lights_capacity = new_capacity;
                }
                lights[light_count++] = (Light){connected_id, NULL, 0};
            }
        }
    }
    int max_light_id = 0;
    for (size_t i = 0; i < light_count; i++)
    {
        if (lights[i].light_id > max_light_id)
        {
            max_light_id = lights[i].light_id;
        }
    }
    size_t index_lookup_size = (size_t)max_light_id + 1;
    size_t *index_by_id = malloc(sizeof(*index_by_id) * index_lookup_size);
    for (size_t i = 0; i < index_lookup_size; i++)
    {
        index_by_id[i] = light_count;
    }
    for (size_t i = 0; i < light_count; i++)
    {
        index_by_id[lights[i].light_id] = i;
    }
    for (size_t i = 0; i < light_count; i++)
    {
        size_t connection_count = lights[i].connection_count;
        for (size_t j = 0; j < connection_count; j++)
        {
            size_t connected_index = index_by_id[lights[i].connections[j]];
            add_connection(&lights[connected_index], lights[i].light_id);
        }
    }
    size_t *distances = malloc(sizeof(*distances) * light_count);
    size_t *queue = malloc(sizeof(*queue) * light_count);
    size_t *centers = malloc(sizeof(*centers) * light_count);
    size_t center_count = 0;
    size_t smallest_max_distance = (size_t)-1;
    for (size_t start = 0; start < light_count; start++)
    {
        calculate_distances(lights, light_count, index_by_id, start, distances, queue);
        size_t max_distance = 0;
        for (size_t i = 0; i < light_count; i++)
        {
            if (distances[i] > max_distance)
            {
                max_distance = distances[i];
            }
        }
        if (max_distance < smallest_max_distance)
        {
            smallest_max_distance = max_distance;
            centers[0] = start;
            center_count = 1;
        }
        else if (max_distance == smallest_max_distance)
        {
            centers[center_count++] = start;
        }
    }
    printf("%s", "Middle light ID: ");
    for (size_t i = 0; i < center_count; i++)
    {
        printf("%d", lights[centers[i]].light_id);
    }
    printf("\n");
    size_t corner_indices[4];
    size_t corner_count = 0;
    for (size_t i = 0; i < light_count; i++)
    {
        if (lights[i].connection_count == 2)
        {
            corner_indices[corner_count++] = i;
        }
    }
    size_t corner_a = corner_indices[0];
    calculate_distances(lights, light_count, index_by_id, corner_a, distances, queue);
    size_t corner_b = light_count;
    size_t side_length = (size_t)-1;
    for (size_t i = 1; i < corner_count; i++)
    {
        size_t distance = distances[corner_indices[i]];
        if (distance < side_length)
        {
            side_length = distance;
            corner_b = corner_indices[i];
        }
    }
    size_t *distances_from_corner_a = malloc(sizeof(*distances_from_corner_a) * light_count);
    int *grid_x = malloc(sizeof(*grid_x) * light_count);
    int *grid_y = malloc(sizeof(*grid_y) * light_count);
    for (size_t i = 0; i < light_count; i++)
    {
        distances_from_corner_a[i] = distances[i];
    }
    calculate_distances(lights, light_count, index_by_id, corner_b, distances, queue);
    for (size_t i = 0; i < light_count; i++)
    {
        grid_x[i] = ((int)distances_from_corner_a[i] - (int)distances[i] + (int)side_length) / 2;
        grid_y[i] = (int)distances_from_corner_a[i] - grid_x[i];
    }
    size_t light_1 = index_by_id[1];
    size_t light_2 = index_by_id[2];
    size_t light_3 = index_by_id[3];
    size_t light_2026 = index_by_id[2026];
    int target_2_x = 29 - 47;
    int target_2_y = 59 - 30;
    int target_3_x = 56 - 47;
    int target_3_y = 35 - 30;
    int delta_2_x = grid_x[light_2] - grid_x[light_1];
    int delta_2_y = grid_y[light_2] - grid_y[light_1];
    int delta_3_x = grid_x[light_3] - grid_x[light_1];
    int delta_3_y = grid_y[light_3] - grid_y[light_1];
    int orientation_found = 0;
    int swap_axes = 0;
    int x_sign = 1;
    int y_sign = 1;
    for (int swap = 0; swap < 2 && !orientation_found; swap++)
    {
        for (int sign_x = -1; sign_x <= 1 && !orientation_found; sign_x += 2)
        {
            for (int sign_y = -1; sign_y <= 1 && !orientation_found; sign_y += 2)
            {
                int transformed_2_x = swap ? delta_2_y : delta_2_x;
                int transformed_2_y = swap ? delta_2_x : delta_2_y;
                int transformed_3_x = swap ? delta_3_y : delta_3_x;
                int transformed_3_y = swap ? delta_3_x : delta_3_y;
                if (sign_x * transformed_2_x == target_2_x &&
                    sign_y * transformed_2_y == target_2_y &&
                    sign_x * transformed_3_x == target_3_x &&
                    sign_y * transformed_3_y == target_3_y)
                {
                    orientation_found = 1;
                    swap_axes = swap;
                    x_sign = sign_x;
                    y_sign = sign_y;
                }
            }
        }
    }
    int delta_2026_x = grid_x[light_2026] - grid_x[light_1];
    int delta_2026_y = grid_y[light_2026] - grid_y[light_1];
    int transformed_2026_x = swap_axes ? delta_2026_y : delta_2026_x;
    int transformed_2026_y = swap_axes ? delta_2026_x : delta_2026_y;
    printf( "Light 2026 coordinates: %d,%d\n", 47 + x_sign * transformed_2026_x, 30 + y_sign * transformed_2026_y);
}