import os
import heapq

input_file_path = os.path.join(os.path.dirname(__file__),"input.txt")

input_file = open(input_file_path, "r")
id_list = input_file.read().splitlines()

id_list = sorted(id_list)

prev_id = -1
id_count = {}

for i in range(len(id_list)):
    current_id = id_list[i]
    if prev_id == current_id:
        id_count[current_id] += 1
    else:
        id_count[current_id] = 1
    prev_id = current_id

biggest_ids = heapq.nlargest(3, id_count, key=id_count.get)
answer = int(biggest_ids[0]) * int(biggest_ids[1]) * int(biggest_ids[2])

smallest_ids = heapq.nsmallest(3, id_count, key=id_count.get)
answer2 = int(smallest_ids[0]) * int(smallest_ids[1]) * int(smallest_ids[2])

print(answer)
print(answer2)