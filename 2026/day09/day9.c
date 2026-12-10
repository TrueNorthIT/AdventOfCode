#include <stdio.h>
#include <stdlib.h>

long long print_board_time(char** board, int rows, int cols)
{
    long long total_time = 0;
    for (int row = 0; row < rows; row++)
    {
        for (int col = 0; col < cols; col++)
        {
            long long base_time;
            switch (board[row][col])
            {
            case '|':
                base_time = 2;
                break;
            case '-':
                base_time = 3;
                break;
            case 'F':
                base_time = 5;
                break;
            case '7':
                base_time = 7;
                break;
            case 'L':
                base_time = 11;
                break;
            case 'J':
                base_time = 13;
                break;
            default:
                continue;
            }
            long long position_factor = 1 + row + 1000 * col;
            total_time += base_time * position_factor;
        }
    }
    return total_time;
}

typedef struct
{
    char **board;
    int rows;
    int cols;
    int *other;
    int last;
} Solver;

enum Direction
{
    UP = 1,
    RIGHT = 2,
    DOWN = 4,
    LEFT = 8
};

int shape_mask(char c)
{
    switch (c)
    {
        case '|': 
            return UP | DOWN;
        case '-': 
            return RIGHT | LEFT;
        case 'F': 
            return RIGHT | DOWN;
        case 'L': 
            return UP | RIGHT;
        case 'J': 
            return UP | LEFT;
        case '7': 
            return DOWN | LEFT;
        default: 
            return 0;
    }
}

int solve(Solver *solver, int pos)
{
    int rows = solver->rows;
    int cols = solver->cols;
    char **board = solver->board;
    int *other = solver->other;
    while (pos < rows * cols && board[pos / cols][pos % cols] == '#')
    {
        pos++;
    }
    if (pos == rows * cols)
    {
        return 1;
    }
    int row = pos / cols;
    int col = pos % cols;
    char orig = board[row][col];
    int need_up   = row > 0 && (shape_mask(board[row - 1][col]) & DOWN);
    int need_left = col > 0 && (shape_mask(board[row][col - 1]) & RIGHT);
    char one[2] = {orig, 0};
    const char *cands = (orig == '.') ? "|-FL7J" : one;
    for (const char *p = cands; *p; p++)
    {
        char ch = *p;
        int mask = shape_mask(ch);
        if (!!(mask & UP) != need_up || !!(mask & LEFT) != need_left)
        {
            continue;
        }
        if (mask & RIGHT)
        {
            if (col + 1 >= cols || board[row][col + 1] == '#')
            {
                continue;
            }
            if (board[row][col + 1] != '.' && !(shape_mask(board[row][col + 1]) & LEFT))
            {
                continue;
            }
        }
        else if (col + 1 < cols && board[row][col + 1] != '.' && (shape_mask(board[row][col + 1]) & LEFT))
        {
            continue;
        }
        if (mask & DOWN)
        {
            if (row + 1 >= rows || board[row + 1][col] == '#') {
                continue;
            }
            if (board[row + 1][col] != '.' && !(shape_mask(board[row + 1][col]) & UP)) {
                continue;
            }
        }
        else if (row + 1 < rows && board[row + 1][col] != '.' && (shape_mask(board[row + 1][col]) & UP))
        {
            continue;
        }
        int index[3];
        int old[3];
        int n = 0;
        #define SET(i, val) do { index[n] = (i); old[n] = other[i]; n++; other[i] = (val); } while (0)
        int above  = need_up   ? pos - cols : -1;
        int left = need_left ? pos - 1    : -1;
        if (above >= 0 && left >= 0)
        {
            int wa = other[above];
            int wl = other[left];
            if (wa == left)
            {
                if (pos != solver->last) 
                {
                    continue;
                }
            }
            else
            {
                SET(wa, wl);
                SET(wl, wa);
            }
        }
        else if (above >= 0 || left >= 0)
        {
            int u = (above >= 0) ? above : left;
            int w = other[u];
            SET(pos, w);
            SET(w, pos);
        }
        else
        {
            SET(pos, pos);
        }
        board[row][col] = ch;
        if (solve(solver, pos + 1))
        {
            return 1;
        }
        board[row][col] = orig;
        while (n--) 
        {
            other[index[n]] = old[n];
        }
        #undef SET
    }
    return 0;
}

char** make_full_board(char** board, int rows, int cols)
{
    Solver solver = {board, rows, cols, calloc(rows * cols, sizeof(int)), -1};
    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < cols; j++)
        {
            if (board[i][j] != '#')
            {
                solver.last = i * cols + j;
            }
        }
    }
    if (solve(&solver, 0))
    {
        return solver.board;
    }
    return NULL;
}

int is_valid_trace(char** board, int rows, int cols,int row_number, int col_number, char proposed_trace)
{
    switch (proposed_trace)
    {
    case '|':
        if (row_number > 0 &&
            row_number < rows - 1 &&
            (board[row_number + 1][col_number] == '|' ||
             board[row_number + 1][col_number] == 'L' ||
             board[row_number + 1][col_number] == 'J' ||
             board[row_number + 1][col_number] == '.') &&
            (board[row_number - 1][col_number] == '|' ||
             board[row_number - 1][col_number] == 'F' ||
             board[row_number - 1][col_number] == '7' ||
             board[row_number - 1][col_number] == '.') &&
            (col_number == 0 ||
             board[row_number][col_number - 1] == '.' ||
             (board[row_number][col_number - 1] != '-' &&
              board[row_number][col_number - 1] != 'L' &&
              board[row_number][col_number - 1] != 'F')) &&
            (col_number == cols - 1 ||
             board[row_number][col_number + 1] == '.' ||
             (board[row_number][col_number + 1] != '-' &&
              board[row_number][col_number + 1] != '7' &&
              board[row_number][col_number + 1] != 'J')))
        {
            return 1;
        }
        break;
    case '-':
        if (col_number > 0 &&
            col_number < cols - 1 &&
            (board[row_number][col_number + 1] == '.' ||
             board[row_number][col_number + 1] == '-' ||
             board[row_number][col_number + 1] == '7' ||
             board[row_number][col_number + 1] == 'J') &&
            (board[row_number][col_number - 1] == '.' ||
             board[row_number][col_number - 1] == '-' ||
             board[row_number][col_number - 1] == 'L' ||
             board[row_number][col_number - 1] == 'F') &&
            (row_number == rows - 1 ||
             board[row_number + 1][col_number] == '.' ||
             (board[row_number + 1][col_number] != '|' &&
              board[row_number + 1][col_number] != 'L' &&
              board[row_number + 1][col_number] != 'J')) &&
            (row_number == 0 ||
             board[row_number - 1][col_number] == '.' ||
             (board[row_number - 1][col_number] != '|' &&
              board[row_number - 1][col_number] != 'F' &&
              board[row_number - 1][col_number] != '7')))
        {
            return 1;
        }
        break;
    case 'F':
        if (col_number < cols - 1 &&
            row_number < rows - 1 &&
            (board[row_number][col_number + 1] == '.' ||
             board[row_number][col_number + 1] == '-' ||
             board[row_number][col_number + 1] == '7' ||
             board[row_number][col_number + 1] == 'J') &&
            (col_number == 0 ||
             board[row_number][col_number - 1] == '.' ||
             (board[row_number][col_number - 1] != '-' &&
              board[row_number][col_number - 1] != 'L' &&
              board[row_number][col_number - 1] != 'F')) &&
            (board[row_number + 1][col_number] == '.' ||
             board[row_number + 1][col_number] == '|' ||
             board[row_number + 1][col_number] == 'L' ||
             board[row_number + 1][col_number] == 'J') &&
            (row_number == 0 ||
             board[row_number - 1][col_number] == '.' ||
             (board[row_number - 1][col_number] != '|' &&
              board[row_number - 1][col_number] != 'F' &&
              board[row_number - 1][col_number] != '7')))
        {
            return 1;
        }
        break;
    case 'L':
        if (row_number > 0 &&
            col_number < cols - 1 &&
            (board[row_number - 1][col_number] == '.' ||
             board[row_number - 1][col_number] == '|' ||
             board[row_number - 1][col_number] == 'F' ||
             board[row_number - 1][col_number] == '7') &&
            (board[row_number][col_number + 1] == '.' ||
             board[row_number][col_number + 1] == '-' ||
             board[row_number][col_number + 1] == '7' ||
             board[row_number][col_number + 1] == 'J') &&
            (col_number == 0 ||
             board[row_number][col_number - 1] == '.' ||
             (board[row_number][col_number - 1] != '-' &&
              board[row_number][col_number - 1] != 'F' &&
              board[row_number][col_number - 1] != 'L')) &&
            (row_number == rows - 1 ||
             board[row_number + 1][col_number] == '.' ||
             (board[row_number + 1][col_number] != '|' &&
              board[row_number + 1][col_number] != 'L' &&
              board[row_number + 1][col_number] != 'J')))
        {
            return 1;
        }
        break;

    case '7':
        if (row_number < rows - 1 &&
            col_number > 0 &&
            (board[row_number + 1][col_number] == '.' ||
             board[row_number + 1][col_number] == '|' ||
             board[row_number + 1][col_number] == 'L' ||
             board[row_number + 1][col_number] == 'J') &&
            (board[row_number][col_number - 1] == '.' ||
             board[row_number][col_number - 1] == '-' ||
             board[row_number][col_number - 1] == 'F' ||
             board[row_number][col_number - 1] == 'L') &&
            (col_number == cols - 1 ||
             board[row_number][col_number + 1] == '.' ||
             (board[row_number][col_number + 1] != '-' &&
              board[row_number][col_number + 1] != '7' &&
              board[row_number][col_number + 1] != 'J')) &&
            (row_number == 0 ||
             board[row_number - 1][col_number] == '.' ||
             (board[row_number - 1][col_number] != '|' &&
              board[row_number - 1][col_number] != 'F' &&
              board[row_number - 1][col_number] != '7')))
        {
            return 1;
        }
        break;

    case 'J':
        if (row_number > 0 &&
            col_number > 0 &&
            (board[row_number - 1][col_number] == '.' ||
             board[row_number - 1][col_number] == '|' ||
             board[row_number - 1][col_number] == 'F' ||
             board[row_number - 1][col_number] == '7') &&
            (board[row_number][col_number - 1] == '.' ||
             board[row_number][col_number - 1] == '-' ||
             board[row_number][col_number - 1] == 'F' ||
             board[row_number][col_number - 1] == 'L') &&
            (col_number == cols - 1 ||
             board[row_number][col_number + 1] == '.' ||
             (board[row_number][col_number + 1] != '-' &&
              board[row_number][col_number + 1] != '7' &&
              board[row_number][col_number + 1] != 'J')) &&
            (row_number == rows - 1 ||
             board[row_number + 1][col_number] == '.' ||
             (board[row_number + 1][col_number] != '|' &&
              board[row_number + 1][col_number] != 'L' &&
              board[row_number + 1][col_number] != 'J')))
        {
            return 1;
        }
        break;
    default:
        return 0;
    }
    return 0;
}

char** fix_damaged_traces(char** board, int rows, int cols)
{
    char* possible_traces = "|-FL7J";
    int iteration_needed = 1;
    while (iteration_needed)
    {
        iteration_needed = 0;
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (board[i][j] == '.')
                {
                    int valid_trace_found = 0;
                    char only_candidate = '.';
                    for (int k = 0; k < 6; k++)
                    {
                        board[i][j] = possible_traces[k];
                        if (is_valid_trace(board, rows, cols, i, j, possible_traces[k]))
                        {
                            valid_trace_found++;
                            only_candidate = possible_traces[k];
                        }
                    }
                    if (valid_trace_found == 1)
                    {
                        board[i][j] = only_candidate;
                        iteration_needed = 1;
                    }
                    else
                    {
                        board[i][j] = '.';
                    }
                }
            }
        }
    }
    return board;
}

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
    char **board = malloc(rows * sizeof(char *));
    for (int i = 0; i < rows; i++)
    {
        board[i] = malloc(cols * sizeof(char));
    }
    rewind(file);
    for (int i = 0; i < rows; i++)
    {
        fgets(buffer, sizeof(buffer), file);
        for (int j = 0; j < cols; j++)
        {
            board[i][j] = buffer[j];
        }
    }
    fix_damaged_traces(board, rows, cols);
    char** full_board = make_full_board(board, rows, cols);
    printf("Total time: %lld\n", print_board_time(full_board, rows, cols));
}