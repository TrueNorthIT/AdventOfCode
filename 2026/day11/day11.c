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

typedef struct
{
    long long low;
    long long high;
} Interval;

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

void append_interval(Interval **intervals, size_t *count, size_t *capacity, long long low, long long high)
{
    if (low > high)
    {
        return;
    }
    if (*count == *capacity)
    {
        size_t new_capacity = *capacity == 0 ? 1 : *capacity * 2;
        *intervals = realloc(*intervals, new_capacity * sizeof(Interval));
        *capacity = new_capacity;
    }
    (*intervals)[(*count)++] = (Interval){low, high};
}

int compare_intervals(const void *left, const void *right)
{
    Interval *a = (Interval *)left;
    Interval *b = (Interval *)right;
    if (a->low != b->low)
    {
        return (a->low > b->low) - (a->low < b->low);
    }
    return (a->high > b->high) - (a->high < b->high);
}

size_t merge_intervals(Interval *intervals, size_t count)
{
    if (count < 2)
    {
        return count;
    }
    qsort(intervals, count, sizeof(Interval), compare_intervals);
    size_t merged_count = 1;
    for (size_t i = 1; i < count; i++)
    {
        Interval *previous = &intervals[merged_count - 1];
        int adjacent = intervals[i].low == previous->high + 1;
        if (intervals[i].low <= previous->high || adjacent)
        {
            if (intervals[i].high > previous->high)
            {
                previous->high = intervals[i].high;
            }
        }
        else
        {
            intervals[merged_count++] = intervals[i];
        }
    }
    return merged_count;
}

int clip_to_condition(const Instruction *instruction, int condition_met, long long *low, long long *high)
{
    if (instruction->condition_operator == '<')
    {
        if (condition_met)
        {
            if (*high >= instruction->condition_value)
            {
                *high = instruction->condition_value - 1;
            }
        }
        else if (*low < instruction->condition_value)
        {
            *low = instruction->condition_value;
        }
    }
    else
    {
        if (condition_met)
        {
            if (*low <= instruction->condition_value)
            {
                *low = instruction->condition_value + 1;
            }
        }
        else if (*high > instruction->condition_value)
        {
            *high = instruction->condition_value;
        }
    }
    return *low <= *high;
}

long long reverse_parse_instructions(Instruction *instructions, size_t instruction_count, long long starting_value)
{
    Interval *current = malloc(sizeof(Interval));
    current[0] = (Interval){starting_value, starting_value};
    size_t current_count = 1;
    size_t current_capacity = 1;
    Interval *next = NULL;
    size_t next_count = 0;
    size_t next_capacity = 0;
    for (size_t i = instruction_count - 1; i-- > 0;)
    {
        Instruction *instruction = &instructions[i];
        for (size_t j = 0; j < current_count; j++)
        {
            long long target_low = current[j].low;
            long long target_high = current[j].high;
            long long predecessor_low;
            long long predecessor_high;
            if (instruction->opcode == 'a')
            {
                predecessor_low = target_low - instruction->value;
                predecessor_high = target_high - instruction->value;
            }
            else
            {
                predecessor_low = instruction->value - target_high;
                predecessor_high = instruction->value - target_low;
            }
            if (!instruction->condition)
            {
                append_interval(&next, &next_count, &next_capacity, predecessor_low, predecessor_high);
                continue;
            }
            long long skip_low = target_low;
            long long skip_high = target_high;
            int valid = clip_to_condition(instruction, 0, &skip_low, &skip_high);
            if (valid)
            {
                append_interval(&next, &next_count, &next_capacity, skip_low, skip_high);
            }
            valid = clip_to_condition(instruction, 1, &predecessor_low, &predecessor_high);
            if (valid)
            {
                append_interval(&next, &next_count, &next_capacity, predecessor_low, predecessor_high);
            }
        }
        next_count = merge_intervals(next, next_count);
        Interval *values = current;
        current = next;
        next = values;
        size_t capacity = current_capacity;
        current_capacity = next_capacity;
        next_capacity = capacity;
        current_count = next_count;
        next_count = 0;
    }
    long long result = 0;
    for (size_t i = 0; i < current_count; i++)
    {
        result += current[i].high - current[i].low + 1;
    }
    return result;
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
    printf("Possible location IDs: %lld\n", reverse_parse_instructions(instructions, instruction_count, 2026));
}