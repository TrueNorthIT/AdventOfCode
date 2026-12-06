import math
from queue import Queue
from typing import Callable, List, Set, Tuple


type LightRelations = List[Set[int]]
type SquareMatrix = List[List[int]]
type Coordinates = Tuple[int, int]
type Transformation = Callable[[Coordinates], Coordinates]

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

    id_queue: Queue[tuple[int, Coordinates]] = Queue()

    first_id = [len(x) for x in relations].index(2)
    id_queue.put((first_id, (0,0)))
    matrix[0][0] = first_id

    used_ids = set([first_id])

    while not id_queue.empty():
        cur_id, pos = id_queue.get()

        right_pos = (pos[0] + 1, pos[1])
        down_pos  = (pos[0],     pos[1] +1)

        added_values: List[Tuple[int, Coordinates]] = []
        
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


def apply_transformation(square: SquareMatrix, transformation: Transformation) -> SquareMatrix:
    midpoint = len(square) // 2

    matrix: SquareMatrix = [[-1 for _ in range(len(square))] for _ in range(len(square))]

    for y in range(len(square)):
        for x in range(len(square[y])):
            new_x, new_y = transformation((x - midpoint, y - midpoint))
            new_x += midpoint
            new_y += midpoint

            # print(f"{x},{y}", f"{new_x},{new_y}")

            matrix[new_y][new_x] = square[y][x]

    return matrix


def find(square: SquareMatrix, value: int) -> Coordinates | None:
    for y in range(len(square)):
        for x in range(len(square)):
            if square[y][x] == value:
                return (x,y)

    return None


def get_orientation(square: SquareMatrix) -> List[int]:
    return [
        square[0][0],
        square[0][len(square) - 1],
        square[len(square) - 1][0],
        square[len(square) - 1][len(square) - 1]
    ]


def orient(square: SquareMatrix, relative_coords: List[Coordinates], find_value: int) -> Tuple[SquareMatrix, Coordinates] | None:
    transformations: List[Transformation] = [
        lambda c: (c[1], -c[0]), # Rotate 90
        lambda c: (-c[0], c[1])  # Flip horizontally
    ]

    spent_orientation: List[List[int]] = [get_orientation(square)]

    transformation_queue: Queue[Tuple[SquareMatrix,Transformation]] = Queue()

    for n in transformations:
        transformation_queue.put((square, n))

    attempt = 0

    while not transformation_queue.empty():
        attempt += 1
        print(attempt)

        matrix, transformation = transformation_queue.get()


        new_matrix = apply_transformation(matrix, transformation)

        # print(new_matrix)
        orientation = get_orientation(new_matrix)

        print(orientation)

        complete = True

        coord_1 = find(new_matrix, 1)

        if coord_1 is None:
            raise ValueError("1 should be in the matrix")

        for n in range(len(relative_coords)):
            coord_n = (coord_1[0] + relative_coordinates[n][0], coord_1[1] + relative_coordinates[n][1])

            if coord_n[0] >= len(square) or coord_n[1] >= len(square) or\
                new_matrix[coord_n[1]][coord_n[0]] != n + 2:
                complete = False
                break

        if complete:
            coord_value = find(new_matrix, find_value)

            if coord_value is None:
                raise ValueError("Cannot be complete and not find value")

            return (new_matrix, (coord_value[0] - coord_1[0], coord_value[1] - coord_1[1]))

        if orientation not in spent_orientation:
            spent_orientation.append(orientation)

            for n in transformations:
                transformation_queue.put((new_matrix, n))

    return None


def get_coords(square: SquareMatrix) -> List[Coordinates | None]:
    coords: List[Coordinates | None] = [None for _ in range(3)]

    for y in range(len(square)):
        for x in range(len(square[y])):
            if square[y][x] != -1 and square[y][x] <= 3:
                coords[square[y][x] - 1] = (x, y)

    return coords


use_example = False

relations = load_relations("light relations example" if use_example else "relations")

coordinates_example = [(11,20),(10,22),(12,20)]
coordinates_puzzle  = [(47,30),(29,59),(56,35)]

coordinates = coordinates_example if use_example else coordinates_puzzle

relative_coordinates = [(coordinates[x][0] - coordinates[0][0], coordinates[x][1] - coordinates[0][1]) \
                        for x in range(1, len(coordinates))]


print([len(x) for x in relations].count(2))

square = construct_square(relations)

pos = len(square) // 2

sq_str = "\n".join(["-".join([str(y) for y in x]) for x in square])

print(sq_str)
print(square[pos][pos])

print([find(square, x + 1) for x in range(3)])

result = orient(square, relative_coordinates, 7 if use_example else 2026)

if result is not None:
    result_matrix, relative_pos = result

    final_pos = (coordinates[0][0] + relative_pos[0], coordinates[0][1] + relative_pos[1])
    print(final_pos)
else:
    print("Could not orient")
