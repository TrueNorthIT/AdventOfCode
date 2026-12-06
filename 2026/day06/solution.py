import math
from queue import Queue
from typing import List, Set, Tuple


type LightRelations = List[Set[int]]

type SquareMatrix = List[List[int]]

def add_to_relations(light_relations: LightRelations, id_from: int, id_to: int):
    while len(light_relations) <= id_from:
        light_relations.append(set())

    if id_to not in light_relations[id_from]:
        light_relations[id_from].add(id_to)
        add_to_relations(light_relations, id_to, id_from)

def load_relations(filename: str) -> LightRelations:
    relations:LightRelations = []
    with open(f"./2026/day06/{filename}", 'r') as input_file:
        while (line := input_file.readline()) != '':
            from_to_split = line.strip().split('-')
            to_split = from_to_split[1].split(",")

            from_id = int(from_to_split[0])

            for to in to_split:
                add_to_relations(relations, from_id, int(to))

    return relations


def get_id_to_add(ids: Set[int], used_ids: Set[int], matrix: SquareMatrix, relations:LightRelations, pos_to_check:Tuple[int,int]) -> int:
    for id in ids:
        if id in used_ids:
            continue

        if pos_to_check[0] >= 0 and pos_to_check[1] >= 0:
            if id not in relations[matrix[pos_to_check[1]][pos_to_check[0]]]:
                continue

        return id

    return -1


def construct_square(relations: LightRelations) -> SquareMatrix:
    size = int(math.sqrt(len(relations) - relations.count(set())))

    matrix: SquareMatrix = [[-1 for _ in range(size)] for _ in range(size)]

    id_queue: Queue[tuple[int, tuple[int, int]]] = Queue()

    first_id = [len(x) for x in relations].index(2)
    id_queue.put((first_id, (0,0)))
    matrix[0][0] = first_id

    used_ids = set([first_id])

    while not id_queue.empty():
        cur_id, pos = id_queue.get()

        right_pos = (pos[0] + 1, pos[1])
        down_pos  = (pos[0],     pos[1] +1)

        added_values: List[Tuple[int, Tuple[int, int]]] = []
        
        if right_pos[0] < size and matrix[right_pos[1]][right_pos[0]] == -1:
            up_pos = (right_pos[0], right_pos[1] - 1)
            add_id = get_id_to_add(relations[cur_id],used_ids,matrix,relations,up_pos)

            if add_id != -1:
                matrix[right_pos[1]][right_pos[0]] = add_id

                used_ids.add(add_id)
                added_values.append((add_id, right_pos))

        if down_pos[1] < size and matrix[down_pos[1]][down_pos[0]] == -1:
            left_pos = (down_pos[0] -1, down_pos[1])
            add_id = get_id_to_add(relations[cur_id],used_ids,matrix,relations,left_pos)

            if add_id != -1:
                matrix[down_pos[1]][down_pos[0]] = add_id

                used_ids.add(add_id)
                added_values.append((add_id, down_pos))

        for i in range(len(added_values) - 1, -1, -1):
            id_queue.put(added_values[i])

    return matrix

use_example = False

relations = load_relations("light relations example" if use_example else "relations")

print([len(x) for x in relations].count(2))

square = construct_square(relations)

pos = len(square) // 2

sq_str = "\n".join(["-".join([str(y) for y in x]) for x in square])

print(sq_str)
print(square[pos][pos])