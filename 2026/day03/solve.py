from pathlib import Path
import sys

sys.path.append(str(Path(__file__).resolve().parent.parent))
from JoesAoCSolver import JoesAoCSolver

from itertools import permutations, combinations, pairwise

class Day03Solver(JoesAoCSolver):

    def parse_input(self):
        trees = []
        for y, line in enumerate(self.input_data.splitlines()):
            for x, spot in enumerate(line):
                if spot == "#":
                    trees.append((x, y))
        max_x = self.input_data.splitlines()[0].__len__() - 1
        max_y = self.input_data.splitlines().__len__() - 1
        print(f"Max X: {max_x}, Max Y: {max_y}")
        return trees, max_x, max_y

    def find_sqaures(self, grid_aligned=True):

        trees, max_x, max_y = self.parse_input()
        trees = set(trees)
        tree_pairs = list(combinations(trees, 2))

        # dx, dy between pairs of trees as ((pair), (dx, dy))
        deltas = [((x1, y1), (x2, y2), (x2 - x1, y2 - y1)) for (x1, y1), (x2, y2) in tree_pairs]

        # Treat every pair as one side of a square, the other two corners are the side rotated 90 degrees either way
        # Each square gets found once per side, the set dedupes them
        squares = set()
        for t1, t2, (dx, dy) in deltas:
            # grid aligned squares only have horizontal or vertical sides
            if grid_aligned and dx != 0 and dy != 0:
                continue
            x1, y1 = t1
            x2, y2 = t2

            square_a = (t1, t2, (x1 - dy, y1 + dx), (x2 - dy, y2 + dx))
            square_b = (t1, t2, (x1 + dy, y1 - dx), (x2 + dy, y2 - dx))

            for corners in (square_a, square_b):
                if all(c in trees for c in corners):
                    squares.add(tuple(sorted(corners)))

        return len(squares)


        
    def part1(self):
        return self.find_sqaures()



    def part1_examples(self):
        return [
            (
"""#...#
.....
.....
.....
#...#
""", 1,
),
(
""".#..#
.....
.....
.#..#
.....
""", 1,
),
(
"""#...#..
.......
..#...#
.......
#...#..
.......
..#...#
""", 2,
),
(
"""#.#.#
.....
#.#.#
.....
#.#.#
""", 5,
),
(
"""#####
#####
#####
#####
#####
""", 30
),
("""#######
#######
#######
#######
#######
#######
#######""", 91)
        ]


    def part2(self):
        # return 0
        return self.find_sqaures(grid_aligned=False)

    def part2_examples(self):
        return [
            (
""".......
.......
.......
.......
......#
.....#.
....#.#
""", 0
),
(
    """.......
.......
.......
.....#.
.......
....#..
..#...#""", 0
),
(""".......
.......
.......
.......
...#...
......#
....##.""", 0),
(""".......
.......
.......
.......
.....#.
......#
....##.""", 0),
(""".#...
....#
.....
#....
...#.""", 1),
(
                """#######
#######
#######
#######
#######
#######
#######
""", 196
),
        ]


if __name__ == "__main__":
    solver = Day03Solver()
    # solver.run("assertions")
    # solver.run("real")
    solver.benchmark(10)
