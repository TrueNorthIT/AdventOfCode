#include <stdio.h>
#include <stdlib.h>
#include <string.h>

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
    memcpy(seed, seed_line + 6, strcspn(seed_line, "\n"));
    seed[seed_len] = '\0';
    printf("Initial seed: %s\n", seed);
    char *start_line = malloc(100 * sizeof(char));
    fgets(start_line, 100, file);
    int start = atoi(start_line + 16);
    char *length_line = malloc(100 * sizeof(char));
    fgets(length_line, 100, file);
    int length = atoi(length_line + 17);
    int index = 1;
    while (strlen(seed) < start + length)
    {
        char* append = malloc(index + 1 * sizeof(char));
        strncpy(append, seed + index - 1, index);
        char *reversed = malloc(strlen(append) + 1);
        for (int i = 0; i < index; i++)
        {
            reversed[i] = append[index - 1 - i];
        }
        reversed[index] = '\0';
        seed = realloc(seed, (strlen(seed) + strlen(reversed) + 1) * sizeof(char));
        strcat(seed, reversed);
        printf("Seed after iteration %d: %s\n", index, seed);
        index++;
    }
    char *password = malloc(length + 1);
    strncpy(password, seed + start - 1, length);
    password[length] = '\0';
    printf("Password: %s\n", password);
}