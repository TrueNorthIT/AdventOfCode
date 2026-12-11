#include <stdio.h>
#include <stdlib.h>
#include <string.h>

typedef struct
{
    char opcode;
    long long value;
    size_t condition;
    char condition_operator;
    long long condition_value;
} Instruction;

long long parse_instructions(Instruction *instructions, size_t instruction_count, long long starting_value)
{
    long long final_value = starting_value;
    for (size_t i = 0; i + 1 < instruction_count; i++)
    {
        if (instructions[i].condition)
        {
            int condition_met = 0;
            switch (instructions[i].condition_operator)
            {
                case '>':
                    condition_met = final_value > instructions[i].condition_value;
                    break;
                case '<':
                    condition_met = final_value < instructions[i].condition_value;
                    break;
                default:
                    return -1;
            }
            if (!condition_met)
            {
                continue;
            }
        }
        switch (instructions[i].opcode)
        {
            case 'a':
                final_value += instructions[i].value;
                break;
            case 's':
                final_value = instructions[i].value - final_value;
                break;
            default:
                return -1;
        }
    }
    return final_value;
}

int main()
{
    FILE *file = fopen("input.txt", "r");
    if (file == NULL)
    {
        perror("Error opening file");
        return 1;
    }
    char line[1024];
    Instruction *instructions = calloc(1, sizeof(Instruction));
    size_t instruction_count = 1;
    while (fgets(line, sizeof(line), file) != NULL)
    {
        if (strstr(line, "acc = acc + "))
        {
            instructions[instruction_count - 1].opcode = 'a';
            instructions[instruction_count - 1].value = atoll(line + strlen("acc = acc + "));
        }
        else 
        {
            instructions[instruction_count - 1].opcode = 's';
            instructions[instruction_count - 1].value = atoll(line + strlen("acc = "));
        }
        if(strstr(line, "if acc "))
        {
            char *condition_start = strstr(line, "if acc ") + strlen("if acc ");
            char *condition_end = strchr(condition_start, '\n');
            if (condition_end != NULL)
            {
                *condition_end = '\0';
            }
            instructions[instruction_count - 1].condition = 1;
            instructions[instruction_count - 1].condition_operator = condition_start[0];
            instructions[instruction_count - 1].condition_value = atoll(&condition_start[2]);
        }
        instruction_count++;
        instructions = realloc(instructions, instruction_count * sizeof(Instruction));
        instructions[instruction_count - 1] = (Instruction){0};
    }
    printf("Final value: %lld\n", parse_instructions(instructions, instruction_count, (long long)2026));
}