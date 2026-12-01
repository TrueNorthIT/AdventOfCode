#include <stdio.h>
#include <stdlib.h>

int is_more(int count, int number, int current_count, int current_number)
{
    return count > current_count || (count == current_count && number > current_number);
}

int is_less(int not_count, int number, int current_count, int current_number)
{
    return not_count > current_count || (not_count == current_count && number < current_number);
}

int main()
{
    FILE *file = fopen("input.txt", "r");
    if (file == NULL)
    {
        perror("Error opening file");
        return 1;
    }
    int *number_list = malloc(100 * sizeof(int));
    int capacity = 100;
    char buffer[1024];
    int i = 0;
    while (fgets(buffer, sizeof(buffer), file) != NULL)
    {
        number_list[i] = atoi(buffer);
        i++;
        if (i >= capacity)
        {
            number_list = realloc(number_list, (capacity + 100) * sizeof(int));
            capacity += 100;
        }
    }
    fclose(file);
    int *unique_numbers = malloc(i * sizeof(int));
    int unique_count = 0;
    for (int a = 0; a < i; a++)
    {
        int is_unique = 1;
        for (int b = 0; b < unique_count; b++)
        {
            if (unique_numbers[b] == number_list[a])
            {
                is_unique = 0;
                break;
            }
        }
        if (is_unique)
        {
            unique_numbers[unique_count] = number_list[a];
            unique_count++;
        }
    }
    int most = 0;
    int second_most = 0;
    int third_most = 0;
    int most_count = 0;
    int second_most_count = 0;
    int third_most_count = 0;
    int least = 0;
    int second_least = 0;
    int third_least = 0;
    int least_count = 0;
    int second_least_count = 0;
    int third_least_count = 0;
    for (int j = 0; j < unique_count; j++)
    {
        int not_count = 0;
        int count = 0;
        for (int k = 0; k < i; k++)
        {
            if (number_list[k] == unique_numbers[j])
            {
                count++;
            }
            else
            {
                not_count++;
            }
        }
        if (is_more(count, unique_numbers[j], most_count, most))
        {
            third_most_count = second_most_count;
            second_most_count = most_count;
            most_count = count;
            third_most = second_most;
            second_most = most;
            most = unique_numbers[j];
        }
        else if (is_more(count, unique_numbers[j], second_most_count, second_most))
        {
            third_most_count = second_most_count;
            second_most_count = count;
            third_most = second_most;
            second_most = unique_numbers[j];
        }
        else if (is_more(count, unique_numbers[j], third_most_count, third_most))
        {
            third_most = unique_numbers[j];
            third_most_count = count;
        }
        if (is_less(not_count, unique_numbers[j], least_count, least))
        {
            third_least_count = second_least_count;
            second_least_count = least_count;
            least_count = not_count;
            third_least = second_least;
            second_least = least;
            least = unique_numbers[j];
        }
        else if (is_less(not_count, unique_numbers[j], second_least_count, second_least))
        {
            third_least_count = second_least_count;
            second_least_count = not_count;
            third_least = second_least;
            second_least = unique_numbers[j];
        }
        else if (is_less(not_count, unique_numbers[j], third_least_count, third_least))
        {
            third_least = unique_numbers[j];
            third_least_count = not_count;
        }
    }
    printf("Product of the three most common numbers: %d\n", most * second_most * third_most);
    printf("Product of the three least common numbers: %d\n", least * second_least * third_least);
}