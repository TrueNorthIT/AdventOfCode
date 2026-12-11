#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <ctype.h>
#include <stdint.h>

#define INFINITE UINT32_MAX
#define MAX_ROBOTS 32

typedef struct
{
    size_t rows;
    size_t cols;
    uint8_t *wall;
    uint32_t *dist;
} Grid;

typedef struct { 
    size_t *items; 
    size_t len;
    size_t cap; 
} Bucket;

typedef struct { 
    Bucket *bucket; 
    size_t n; 
} Buckets;

typedef struct
{
    size_t n;
    uint16_t *arena;
    uint32_t *g;
    size_t count;
    size_t capacity;
    uint32_t *table;
    size_t mask;
} Seen;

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

static Grid build_grid(const Region *region)
{
    Grid grid;
    grid.rows = region->map_rows;
    grid.cols = strlen(region->map[0]);
    size_t cells = grid.rows * grid.cols;
    grid.wall = malloc(cells);
    grid.dist = malloc(cells * sizeof *grid.dist);
    size_t *queue = malloc(cells * sizeof *queue);
    size_t head = 0, tail = 0;
    for (size_t i = 0; i < grid.rows; i++)
    {
        for (size_t j = 0; j < grid.cols; j++)
        {
            char c = region->map[i][j];
            size_t idx = i * grid.cols + j;
            grid.wall[idx] = (c == '#' || c == 'X');
            grid.dist[idx] = INFINITE;
            if (c == 'S')
            {
                grid.dist[idx] = 0;
                queue[tail++] = idx;
            }
        }
    }
    long deltas[4] = {-(long)grid.cols, (long)grid.cols, -1, 1};
    while (head < tail)
    {
        size_t cur = queue[head++];
        for (int d = 0; d < 4; d++)
        {
            size_t nxt = cur + deltas[d];
            if (!grid.wall[nxt] && grid.dist[nxt] == INFINITE)
            {
                grid.dist[nxt] = grid.dist[cur] + 1;
                queue[tail++] = nxt;
            }
        }
    }
    return grid;
}

static void step(const Grid *g, const uint16_t *cur, uint16_t *next, size_t n, int dir, uint8_t *occ)
{
    long deltas[4] = {-(long)g->cols, (long)g->cols, -1, 1};
    long delta = deltas[dir];
    for (size_t i = 0; i < n; i++) occ[cur[i]] = 1;
    if (dir == 0 || dir == 2)
    {
        for (size_t i = 0; i < n; i++)
        {
            uint16_t p = cur[i];
            uint16_t t = (uint16_t)(p + delta);
            if (g->wall[t] || occ[t]) { next[i] = p; }
            else { occ[p] = 0; occ[t] = 1; next[i] = t; }
        }
    }
    else
    {
        for (size_t i = n; i-- > 0; )
        {
            uint16_t p = cur[i];
            uint16_t t = (uint16_t)(p + delta);
            if (g->wall[t] || occ[t]) 
            { 
                next[i] = p; 
            }
            else
            { 
                occ[p] = 0; 
                occ[t] = 1; 
                next[i] = t; 
            }
        }
    }
    for (size_t i = 0; i < n; i++) 
    {
        occ[next[i]] = 0;
    }
    for (size_t i = 1; i < n; i++)
    {
        uint16_t v = next[i];
        size_t j = i;
        while (j > 0 && next[j - 1] > v) 
        {
            next[j] = next[j - 1]; 
            j--; 
        }
        next[j] = v;
    }
}

uint64_t hash_state(const uint16_t *s, size_t n)
{
    uint64_t hash = 1469598103934665603ULL;
    for (size_t i = 0; i < n; i++)
    {
        hash ^= s[i];
        hash *= 1099511628211ULL;
    }
    return hash;
}

void table_grow(Seen *s)
{
    size_t new_mask = (s->mask + 1) * 2 - 1;
    uint32_t *t = calloc(new_mask + 1, sizeof *t);
    for (size_t i = 0; i < s->count; i++)
    {
        size_t slot = hash_state(s->arena + i * s->n, s->n) & new_mask;
        while (t[slot]) slot = (slot + 1) & new_mask;
        t[slot] = (uint32_t)(i + 1);
    }
    free(s->table);
    s->table = t;
    s->mask = new_mask;
}

int seen_or_add(Seen *seen, const uint16_t *state, size_t *index)
{
    size_t slot = hash_state(state, seen->n) & seen->mask;
    while (seen->table[slot])
    {
        size_t other_index = seen->table[slot] - 1;
        if (memcmp(seen->arena + other_index * seen->n, state, seen->n * sizeof *state) == 0)
        {
            *index = other_index;
            return 0;
        }
        slot = (slot + 1) & seen->mask;
    }
    if (seen->count == seen->capacity)
    {
        seen->capacity *= 2;
        seen->arena = realloc(seen->arena, seen->capacity * seen->n * sizeof *seen->arena);
        seen->g = realloc(seen->g, seen->capacity * sizeof *seen->g);
    }
    memcpy(seen->arena + seen->count * seen->n, state, seen->n * sizeof *state);
    seen->g[seen->count] = INFINITE;
    seen->table[slot] = (uint32_t)(seen->count + 1);
    *index = seen->count++;
    if (seen->count * 2 > seen->mask + 1) 
    {
        table_grow(seen);
    }
    return 1;
}

void seen_init(Seen *s, size_t n)
{
    s->n = n;
    s->count = 0;
    s->capacity = 1024;
    s->arena = malloc(s->capacity * n * sizeof *s->arena);
    s->g = malloc(s->capacity * sizeof *s->g);
    s->mask = (1u << 12) - 1;
    s->table = calloc(s->mask + 1, sizeof *s->table);
}

uint32_t heuristic(const Grid *g, const uint16_t *s, size_t n)
{
    uint32_t h = 0;
    for (size_t i = 0; i < n; i++)
    {
        uint32_t d = g->dist[s[i]];
        if (d == INFINITE) 
        {
            return INFINITE;
        }
        if (d > h) 
        {
            h = d;
        }
    }
    return h;
}

static void bucket_push(Buckets *buckets, size_t f, size_t index)
{
    if (f >= buckets->n)
    {
        size_t new_n = (f + 1) * 2;
        buckets->bucket = realloc(buckets->bucket, new_n * sizeof *buckets->bucket);
        memset(buckets->bucket + buckets->n, 0, (new_n - buckets->n) * sizeof *buckets->bucket);
        buckets->n = new_n;
    }
    Bucket *b = &buckets->bucket[f];
    if (b->len == b->cap)
    {
        b->cap = b->cap ? b->cap * 2 : 16;
        b->items = realloc(b->items, b->cap * sizeof *b->items);
    }
    b->items[b->len++] = index;
}

size_t broadcast_astar(Region *region)
{
    Grid grid = build_grid(region);
    size_t n = region->robot_count;
    uint8_t *occ = calloc(grid.rows * grid.cols, 1);
    uint16_t start[MAX_ROBOTS];
    for (size_t i = 0; i < n; i++)
    {
        start[i] = (uint16_t)(region->robots[i].position.row * grid.cols + region->robots[i].position.col);
    }
    Seen S;
    seen_init(&S, n);
    Buckets buckets = {0};
    size_t index;
    seen_or_add(&S, start, &index);
    S.g[index] = 0;
    bucket_push(&buckets, heuristic(&grid, start, n), index);
    size_t result = 0;
    int found = 0;
    for (size_t f = 0; f < buckets.n && !found; f++)
    {
        for (size_t i = 0; i < buckets.bucket[f].len; i++)
        {
            size_t cur_idx = buckets.bucket[f].items[i];
            uint16_t cur[MAX_ROBOTS];
            memcpy(cur, S.arena + cur_idx * n, n * sizeof *cur);
            uint32_t g = S.g[cur_idx];
            uint32_t h = heuristic(&grid, cur, n);
            if (g + h != f) 
            {
                continue;
            }
            if (h == 0) 
            {
                result = g; found = 1; break;
            }
            for (int d = 0; d < 4; d++)
            {
                uint16_t next[MAX_ROBOTS];
                step(&grid, cur, next, n, d, occ);
                uint32_t nh = heuristic(&grid, next, n);
                if (nh == INFINITE) 
                {
                    continue;
                }
                size_t j;
                seen_or_add(&S, next, &j);
                if (g + 1 < S.g[j])
                {
                    S.g[j] = g + 1;
                    bucket_push(&buckets, g + 1 + nh, j);
                }
            }
        }
    }
    fprintf(stderr, "region: %zu robots, %zu states, answer %zu\n", n, S.count, result);
    return result;
}

int is_whitespace(const char *str)
{
    for (size_t i = 0; str[i] != '\0'; i++)
    {
        if (!isspace((unsigned char)str[i]))
        {
            return 0;
        }
    }
    return 1;
}

int main()
{
    FILE *file = fopen("input.txt", "r");
    if (file == NULL)
    {
        perror("Error opening file");
        return 1;
    }
    Region *regions = calloc(1, sizeof *regions);
    size_t region_count = 1;
    int start_new_region = 0;
    char line[1024];
    while (fgets(line, sizeof line, file) != NULL)
    {
        line[strcspn(line, "\r\n")] = '\0';
        if (is_whitespace(line))
        {
            if (regions[region_count - 1].map_rows > 0)
            {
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
    for (size_t k = 0; k < region_count; k++)
    {
        total_moves *= broadcast_astar(&regions[k]);
    }
    printf("Total moves: %zu\n", total_moves);
}