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
        for (size_t i = 0; i < light_count; i++)
        {
            distances[i] = (size_t)-1;
        }
        size_t head = 0;
        size_t tail = 0;
        size_t max_distance = 0;
        distances[start] = 0;
        queue[tail++] = start;
        while (head < tail)
        {
            size_t current = queue[head++];
            for (size_t j = 0; j < lights[current].connection_count; j++)
            {
                size_t neighbor = index_by_id[lights[current].connections[j]];
                if (distances[neighbor] == (size_t)-1)
                {
                    distances[neighbor] = distances[current] + 1;
                    if (distances[neighbor] > max_distance)
                    {
                        max_distance = distances[neighbor];
                    }
                    queue[tail++] = neighbor;
                }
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
}