#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#define MAXR 64
#define MAXN 20
#define INF 1000000000000000LL

enum
{
    D_L,
    D_R,
    D_T,
    D_B,
    SRC,
    SNK
};

typedef struct
{
    long long d[6][6];
} Table;

typedef struct
{
    char name;
    int f;
    char rec[MAXN][MAXN + 1];
    int n;
    char mun[MAXN][MAXN + 1];
} Room;

Room rooms[MAXR];
int nrooms = 0;
int idx_of[256];

int read_grid(FILE *fp, char g[][MAXN + 1])
{
    char line[256];
    int rows = 0;
    int started = 0;
    while (fgets(line, sizeof line, fp))
    {
        line[strcspn(line, "\r\n")] = 0;
        if (line[0] == 0)
        {
            if (started)
            {
                break;
            }
            continue;
        }
        started = 1;
        if (rows < MAXN)
        {
            strncpy(g[rows], line, MAXN);
            g[rows][MAXN] = 0;
            rows++;
        }
    }
    return rows;
}

void parse(FILE *file)
{
    char line[256];
    while (fgets(line, sizeof line, file))
    {
        if (strncmp(line, "Room ", 5) != 0)
        {
            continue;
        }
        char name = (line[5] == '"') ? line[6] : line[5];
        Room *r = &rooms[nrooms];
        r->name = name;
        r->f = read_grid(file, r->rec);
        r->n = read_grid(file, r->mun);
        idx_of[(unsigned char)name] = nrooms++;
    }
}

void bfs(const Room *r, const int *sr, const int *sc, int ns, int dist[MAXN][MAXN])
{
    int dr4[4] = {1, -1, 0, 0};
    int dc4[4] = {0, 0, 1, -1};
    int n = r->n;
    int qr[MAXN * MAXN];
    int qc[MAXN * MAXN];
    int head = 0;
    int tail = 0;
    for (int i = 0; i < n; i++)
    {
        for (int j = 0; j < n; j++)
        {
            dist[i][j] = -1;
        }
    }
    for (int s = 0; s < ns; s++)
    {
        dist[sr[s]][sc[s]] = 0;
        qr[tail] = sr[s];
        qc[tail++] = sc[s];
    }
    while (head < tail)
    {
        int cr = qr[head];
        int cc = qc[head++];
        for (int k = 0; k < 4; k++)
        {
            int nr = cr + dr4[k];
            int nc = cc + dc4[k];
            if (nr < 0 || nc < 0 || nr >= n || nc >= n)
            {
                continue;
            }
            if (r->mun[nr][nc] != '.' || dist[nr][nc] != -1)
            {
                continue;
            }
            dist[nr][nc] = dist[cr][cc] + 1;
            qr[tail] = nr;
            qc[tail++] = nc;
        }
    }
}

long long min_last_col(const Room *r, int dist[MAXN][MAXN])
{
    long long best = INF;
    for (int i = 0; i < r->n; i++)
    {
        int v = dist[i][r->n - 1];
        if (v >= 0 && v < best)
        {
            best = v;
        }
    }
    return best;
}

Table level0(const Room *r)
{
    int n = r->n;
    Table t;
    for (int a = 0; a < 6; a++)
    {
        for (int b = 0; b < 6; b++)
        {
            t.d[a][b] = (a == b) ? 0 : INF;
        }
    }
    int dr[4] = {-1, -1, -1, -1};
    int dc[4] = {-1, -1, -1, -1};
    for (int i = 0; i < n; i++)
    {
        if (dr[D_L] < 0 && r->mun[i][0] == '.')
        {
            dr[D_L] = i;
            dc[D_L] = 0;
        }
        if (dr[D_R] < 0 && r->mun[i][n - 1] == '.')
        {
            dr[D_R] = i;
            dc[D_R] = n - 1;
        }
    }
    for (int j = 0; j < n; j++)
    {
        if (dr[D_T] < 0 && r->mun[0][j] == '.')
        {
            dr[D_T] = 0;
            dc[D_T] = j;
        }
        if (dr[D_B] < 0 && r->mun[n - 1][j] == '.')
        {
            dr[D_B] = n - 1;
            dc[D_B] = j;
        }
    }
    int dist[MAXN][MAXN];
    int sr[MAXN];
    int sc[MAXN];
    int ns = 0;
    for (int i = 0; i < n; i++)
    {
        if (r->mun[i][0] == '.')
        {
            sr[ns] = i;
            sc[ns++] = 0;
        }
    }
    bfs(r, sr, sc, ns, dist);
    for (int x = 0; x < 4; x++)
    {
        if (dr[x] >= 0 && dist[dr[x]][dc[x]] >= 0)
        {
            t.d[SRC][x] = dist[dr[x]][dc[x]];
        }
    }
    t.d[SRC][SNK] = min_last_col(r, dist);
    for (int x = 0; x < 4; x++)
    {
        if (dr[x] < 0)
        {
            continue;
        }
        bfs(r, &dr[x], &dc[x], 1, dist);
        for (int y = 0; y < 4; y++)
        {
            if (dr[y] >= 0 && dist[dr[y]][dc[y]] >= 0)
            {
                t.d[x][y] = dist[dr[y]][dc[y]];
            }
        }
        t.d[x][SNK] = min_last_col(r, dist);
    }
    return t;
}

void dijkstra(const long long *w, int V, int src, long long *dist, char *done)
{
    for (int i = 0; i < V; i++)
    {
        dist[i] = INF;
        done[i] = 0;
    }
    dist[src] = 0;
    while (1)
    {
        int u = -1;
        long long best = INF;
        for (int i = 0; i < V; i++)
        {
            if (!done[i] && dist[i] < best)
            {
                best = dist[i];
                u = i;
            }
        }
        if (u < 0)
        {
            break;
        }
        done[u] = 1;
        const long long *row = &w[(size_t)u * V];
        for (int v = 0; v < V; v++)
        {
            if (row[v] < INF && best + row[v] < dist[v])
            {
                dist[v] = best + row[v];
            }
        }
    }
}

Table combine(const Room *r, const Table *prev)
{
    int f = r->f;
    int SRCN = f * f * 4;
    int SNKN = SRCN + 1;
    int V = SRCN + 2;
    long long *w = malloc((size_t)V * V * sizeof *w);
    for (int a = 0; a < V; a++)
    {
        for (int b = 0; b < V; b++)
        {
            w[(size_t)a * V + b] = (a == b) ? 0 : INF;
        }
    }
#define NODE(i, j, x) ((((i) * f) + (j)) * 4 + (x))
#define EDGE(a, b, c)                              \
    do                                             \
    {                                              \
        long long *p_ = &w[(size_t)(a) * V + (b)]; \
        if ((c) < *p_)                             \
        {                                          \
            *p_ = (c);                             \
        }                                          \
    } while (0)
    for (int i = 0; i < f; i++)
    {
        for (int j = 0; j < f; j++)
        {
            const Table *ct = &prev[idx_of[(unsigned char)r->rec[i][j]]];
            for (int x = 0; x < 4; x++)
            {
                for (int y = 0; y < 4; y++)
                {
                    if (x != y && ct->d[x][y] < INF)
                    {
                        EDGE(NODE(i, j, x), NODE(i, j, y), ct->d[x][y]);
                    }
                }
            }
            if (j + 1 < f)
            {
                EDGE(NODE(i, j, D_R), NODE(i, j + 1, D_L), 1);
                EDGE(NODE(i, j + 1, D_L), NODE(i, j, D_R), 1);
            }
            if (i + 1 < f)
            {
                EDGE(NODE(i, j, D_B), NODE(i + 1, j, D_T), 1);
                EDGE(NODE(i + 1, j, D_T), NODE(i, j, D_B), 1);
            }
            if (j == 0)
            {
                for (int x = 0; x < 4; x++)
                {
                    if (ct->d[SRC][x] < INF)
                    {
                        EDGE(SRCN, NODE(i, j, x), ct->d[SRC][x]);
                    }
                }
            }
            if (j == f - 1)
            {
                for (int x = 0; x < 4; x++)
                {
                    if (ct->d[x][SNK] < INF)
                    {
                        EDGE(NODE(i, j, x), SNKN, ct->d[x][SNK]);
                    }
                }
            }
        }
    }
    int mid = f / 2;
    int ids[6] = {
        NODE(mid, 0, D_L), NODE(mid, f - 1, D_R),
        NODE(0, mid, D_T), NODE(f - 1, mid, D_B),
        SRCN, SNKN};
    long long *dist = malloc((size_t)V * sizeof *dist);
    char *done = malloc(V);
    Table t;
    for (int a = 0; a < 6; a++)
    {
        for (int b = 0; b < 6; b++)
        {
            t.d[a][b] = (a == b) ? 0 : INF;
        }
    }
    for (int a = 0; a < 5; a++)
    {
        dijkstra(w, V, ids[a], dist, done);
        for (int b = 0; b < 6; b++)
        {
            t.d[a][b] = dist[ids[b]];
        }
    }
    return t;
}

int main()
{
    FILE *file = fopen("input.txt", "r");
    if (!file)
    {
        perror("open");
        return 1;
    }
    parse(file);
    int expansions = 8;
    int start = idx_of['T'];
    Table *cur = malloc(nrooms * sizeof *cur);
    Table *next = malloc(nrooms * sizeof *next);
    for (int i = 0; i < nrooms; i++)
    {
        cur[i] = level0(&rooms[i]);
    }
    for (int k = 0; k < expansions + 1; k++)
    {
        for (int i = 0; i < nrooms; i++)
        {
            next[i] = combine(&rooms[i], cur);
        }
        Table *tmp = cur;
        cur = next;
        next = tmp;
    }
    printf("%lld\n", cur[start].d[SRC][SNK]);
}