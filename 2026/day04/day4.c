#include <stdio.h>
#include <stdlib.h>
#include <string.h>

size_t min_instructions( char* barcode, size_t length)
{
    for (size_t pattern_len = 1; pattern_len <= length; pattern_len++)
    {
        int valid = 1;
        for (size_t pattern_slot = 0; pattern_slot < pattern_len && valid; pattern_slot++)
        {
            char known = '\0';
            for (size_t position = pattern_slot; position < length; position += pattern_len)
            {
                if (barcode[position] == '?')
                {
                    continue;
                }
                if (known == '\0')
                {
                    known = barcode[position];
                }
                else if (barcode[position] != known)
                {
                    valid = 0;
                    break;
                }
            }

        }
        if (valid)
        {
            return pattern_len;
        }
    }
    return 0;
}

int main()
{
    FILE *file = fopen("input.txt", "r");
    if (file == NULL)
    {
        perror("Error opening file");
        return 1;
    }
    char barcode[100];
    int total_instructions = 0;
    while (fgets(barcode, sizeof(barcode), file) != NULL)
    {
        barcode[strcspn(barcode, "\n")] = '\0';
        total_instructions += min_instructions(barcode, strlen(barcode));
    }
    printf("%d\n", total_instructions);
}