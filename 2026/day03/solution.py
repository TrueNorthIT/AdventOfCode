import math


def find_squares(forest: str) -> int:
    grid = [list(x) for x in forest.strip().split("\n")]

    squares = 0

    for y in range(len(grid)):
        for x in range(len(grid[y])):
            if grid[y][x] != "#":
                continue

            for i in range(1, len(grid) - y):
                if x + i >= len(grid[y]):
                    break

                if grid[y + i][x + i] != "#":
                    continue

                if grid[y + i][x] == grid[y][x + i] == "#":
                    squares += 1

    return squares

def find_squares_any_rot(forest: str) -> int:
    grid = [list(x) for x in forest.strip().split("\n")]

    squares = 0

    full_square_set = []

    for y in range(len(grid)):
        for x in range(len(grid[y])):
            if grid[y][x] != "#":
                continue

            for dy in range(len(grid) - y):
                for dx in range(len(grid[y + dy]) - x):
                    if dx == dy == 0 or grid[y + dy][x + dx] != "#":
                        continue

                    corner_2 = x - dy, y + dx

                    if 0 > corner_2[1] or corner_2[1] >= len(grid) or \
                        0 > corner_2[0] or corner_2[0] >= len(grid[corner_2[1]]):
                        continue

                    if grid[corner_2[1]][corner_2[0]] != "#":
                        continue

                    corner_3 = x + dx - dy, y + dy + dx

                    if 0 > corner_3[1] or corner_3[1] >= len(grid) or \
                        0 > corner_3[0] or corner_3[0] >= len(grid[corner_3[1]]):
                        continue

                    if grid[corner_3[1]][corner_3[0]] != "#":
                        continue

                    square_set = set([
                        (x, y),
                        (x + dx, y + dy),
                        corner_2,
                        corner_3
                    ])

                    if square_set not in full_square_set:
                        full_square_set.append(square_set)
                        squares += 1

    return squares


example = """
#...#
.....
.....
.....
#...#
"""

example_2 = """
#...#..
.......
..#...#
.......
#...#..
.......
..#...#
"""

example_5 = """
#.#.#
.....
#.#.#
.....
#.#.#
"""

example_30 = """
#####
#####
#####
#####
#####
"""

with open("./2026/day03/input", 'r') as input_file:
    puzzle = "\n".join([x.strip() for x in input_file.readlines()])


example_rot = """
.#...
....#
.....
#....
...#.
"""

example_5_rot = """
#.###
.##.#
##.##
.#.#.
.##.#
"""

example_6_rot = """
..#....
....#..
.#....#
...#...
#....#.
..#....
....#..
"""

example_196_rot = """
#######
#######
#######
#######
#######
#######
#######
"""

print(find_squares(puzzle))
print(find_squares_any_rot(puzzle))