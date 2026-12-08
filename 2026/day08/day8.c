#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <stdint.h>
#include <math.h>

int main()
{
    FILE *file = fopen("input.txt", "r");
    if (file == NULL)
    {
        perror("Error opening file");
        return 1;
    }
    char *seed_line = malloc(100 * sizeof(char));
    fgets(seed_line, 100, file);
    size_t seed_len = strcspn(seed_line + 6, "\n");
    char *seed = malloc(seed_len + 1);
    memcpy(seed, seed_line + 6, seed_len);
    seed[seed_len] = '\0';
    char *start_line = malloc(100 * sizeof(char));
    fgets(start_line, 100, file);
    uint64_t start = strtoull(start_line + 16, NULL, 10) + 100000000000000ULL;
    char *length_line = malloc(100 * sizeof(char));
    fgets(length_line, 100, file);
    uint64_t length = strtoull(length_line + 17, NULL, 10);
    char *password = malloc(length + 1);
    for (uint64_t i = 0; i < length; i++)
    {
        uint64_t position = start - 1 + i;
        while (position >= seed_len)
        {
            uint64_t q = position - seed_len;
            uint64_t m = (uint64_t)((sqrtl(8.0L * (long double)q + 1.0L) -1.0L) / 2.0L);
            while (m > 0 && m * (m + 1) / 2 > q)
            {
                m++;
            }
            while ((m + 1) * (m + 2) / 2 <= q)
            {
                m--;
            }
            uint64_t j = q - m * (m + 1) / 2;
            position = 2 * m - j;
        }
        password[i] = seed[position];
    }
    password[length] = '\0';
    printf("%s\n", password);
}