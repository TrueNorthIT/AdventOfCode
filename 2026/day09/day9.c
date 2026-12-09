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
    printf("Fixed board:\n");
    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < cols; j++)
        {
            printf("%c", board[i][j]);
        }
        printf("\n");
    }
    printf("Total time: %lld\n", print_board_time(board, rows, cols));
}