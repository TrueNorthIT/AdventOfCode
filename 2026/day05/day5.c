#include <stdio.h>
#include <stdlib.h>
#include <string.h>

int handle_input(char *input, int output)
{
    if (strcmp(input, "bksp") == 0)
    {
        return output / 10;
    }
    if (strcmp(input, "oct") == 0)
    {
        char octal[12];
        snprintf(octal, sizeof(octal), "%o", (unsigned int)output);
        return atoi(octal);
    }
    if (input[0] == '*')
    {
        int factor = atoi(input + 1);
        return output * factor;
    }
    if (input[0] == '/')
    {
        int divisor = atoi(input + 1);
        return output / divisor;
    }
    char *arrow = strstr(input, "->");
    if (arrow != NULL)
    {
        char number[16];
        snprintf(number, sizeof(number), "%d", output);
        for (int i = 0; number[i] != '\0'; i++)
        {
            if (number[i] == input[0])
            {
                number[i] = arrow[2];
            }
        }
        return atoi(number);
    }
    int digits = atoi(input);
    if (output == 0)
    {
        return digits;
    }
    int scale = 1;
    for (int i = 0; i < strlen(input); i++)
    {
        scale *= 10;
    }
    return output * scale + digits;
}

void explore(char **button_strings, int button_count)
{
    int queue[10000];
    unsigned char seen[10000] = {0};
    int head = 0;
    int tail = 0;
    seen[0] = 1;
    queue[tail++] = 0;
    while (head < tail)
    {
        int output = queue[head++];
        for (int i = 0; i < button_count; i++)
        {
            int candidate = handle_input(button_strings[i], output);
            if (candidate >= 10000)
            {
                candidate = output;
            }
            int next_output = candidate;
            if (!seen[next_output])
            {
                seen[next_output] = 1;
                queue[tail++] = next_output;
            }
        }
    }
    int sum = 0;
    for (int output = 0; output < 10000; output++)
    {
        if (seen[output])
        {
            sum += output;
        }
    }
    printf("%lld\n", sum);
}

int main()
{
    FILE *file = fopen("input.txt", "r");
    if (file == NULL)
    {
        perror("Error opening file");
        return 1;
    }
    char **button_strings = malloc(100 * sizeof(char *));
    int button_count = 0;
    char* buffer = malloc(256);
    fgets(buffer, 256, file);
    char *token = strtok(buffer, "[]");
    while (token != NULL)
    {
        if (button_count + 1 >= 100)
        {
            button_strings = realloc(button_strings, (button_count + 100) * sizeof(char *));
        } 
        button_strings[button_count++] = token;
        token = strtok(NULL, "[]");
    }
    explore(button_strings, button_count);
}