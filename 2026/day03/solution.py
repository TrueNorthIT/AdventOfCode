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


print(find_squares(puzzle))