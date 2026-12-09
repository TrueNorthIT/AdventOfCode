import sys
from pathlib import Path

sys.path.append(str(Path(__file__).resolve().parent.parent))
from JoesAOCHelpers import Grid, read_input_as_grid
from JoesAoCSolver import JoesAoCSolver


sys.setrecursionlimit(2**31 - 1)

BOX_DRAWING_CHARS = {
    "|": "│",
    "-": "─",
    "F": "┌",
    "L": "└",
    "J": "┘",
    "7": "┐",
    "#": "█",
}

BASE_COST = {
    "|": 2,
    "-": 3,
    "F": 5,
    "L": 11,
    "J": 13,
    "7": 7,
}


TRACES = {
    frozenset([(0, -1), (0, 1)]): "|",
    frozenset([(-1, 0), (1, 0)]): "-",
    frozenset([(0, 1), (1, 0)]): "F",
    frozenset([(0, 1), (-1, 0)]): "7",
    frozenset([(0, -1), (1, 0)]): "L",
    frozenset([(0, -1), (-1, 0)]): "J",
}

CONNECTIONS = {v: k for k, v in TRACES.items()}

DIRECTIONS = [(0, -1), (0, 1), (-1, 0), (1, 0)]


class Day09Solver(JoesAoCSolver):
    def parse_input(self):
        return read_input_as_grid(self.input_data)

    def print_cost(self, grid: Grid, coord: tuple[int, int]):
        # BASE_COST * (1 + y + (1000 * x))
        cell = grid[coord]
        if cell in ["#", "."]:
            return 0
        x, y = coord
        if cell in BASE_COST:
            return BASE_COST[cell] * (1 + y + (1000 * x))
        return 0

    def repair_mobo_p2(self, grid: Grid):
        dots = grid.index_of(".")
        total = len(dots) + sum(len(grid.index_of(trace)) for trace in CONNECTIONS)

        def creates_loop(coord: tuple[int, int]):
            visited = set()
            stack = [coord]

            while stack:
                current = stack.pop()

                if current in visited:
                    continue

                visited.add(current)
                x, y = current

                for dx, dy in CONNECTIONS[grid[current]]:
                    neighbour = (x + dx, y + dy)

                    if grid[neighbour] == ".":
                        return False

                    if neighbour not in visited:
                        stack.append(neighbour)

            return len(visited) < total

        def recursively_place_trace(index: int):
            if index == len(dots):
                return True

            coord = dots[index]
            x, y = coord

            available = set()
            required = set()

            for dx, dy in DIRECTIONS:
                neighbour = (x + dx, y + dy)

                if not grid.in_bounds(neighbour):
                    continue

                cell = grid[neighbour]

                if cell == "#":
                    continue

                if cell == ".":
                    available.add((dx, dy))

                elif (-dx, -dy) in CONNECTIONS[cell]:
                    available.add((dx, dy))
                    required.add((dx, dy))

            candidates = [
                trace
                for connections, trace in TRACES.items()
                if required <= connections <= available
            ]

            for candidate in candidates:
                grid[coord] = candidate

                if not creates_loop(coord):
                    if recursively_place_trace(index + 1):
                        return True

                grid[coord] = "."

            return False

        return recursively_place_trace(0)

    def repair_mobo_p1(self, grid: Grid):
        changes_made = True

        while changes_made:
            changes_made = False

            for y in range(grid.ymin, grid.ymax + 1):
                for x in range(grid.xmin, grid.xmax + 1):
                    if grid[(x, y)] != ".":
                        continue

                    available = set()
                    required = set()

                    for dx, dy in DIRECTIONS:
                        neighbour = (x + dx, y + dy)

                        if not grid.in_bounds(neighbour):
                            continue

                        cell = grid[neighbour]

                        if cell == "#":
                            continue

                        if cell == ".":
                            available.add((dx, dy))

                        elif (-dx, -dy) in CONNECTIONS[cell]:
                            available.add((dx, dy))
                            required.add((dx, dy))

                    candidates = [
                        trace
                        for connections, trace in TRACES.items()
                        if required <= connections <= available
                    ]

                    if len(candidates) == 1:
                        grid[(x, y)] = candidates[0]
                        changes_made = True

                    elif len(candidates) == 0:
                        raise ValueError(f"No valid trace at {(x, y)}")

    def part1(self):

        grid = self.parse_input()
        self.repair_mobo_p1(grid)
        overall_cost = 0
        for y in range(grid.ymin, grid.ymax + 1):
            for x in range(grid.xmin, grid.xmax + 1):
                overall_cost += self.print_cost(grid, (x, y))

        return overall_cost

    def part1_examples(self):
        return [
            (
                """...#..
......
F...F.
L..7..
......
...#..""",
                290521,
            ),
        ]

    def part2(self):

        grid = self.parse_input()
        self.repair_mobo_p1(grid)
        self.repair_mobo_p2(grid)
        grid.pprint(BOX_DRAWING_CHARS)

        overall_cost = 0
        for y in range(grid.ymin, grid.ymax + 1):
            for x in range(grid.xmin, grid.xmax + 1):
                overall_cost += self.print_cost(grid, (x, y))
        return overall_cost

    def part2_examples(self):
        return [
            (
                """...#..
......
F...F.
L..7..
......
...#..""",
                662985,
            ),
        ]


if __name__ == "__main__":
    solver = Day09Solver()
    # solver.run("assertions")
    solver.run("real")
    # solver.benchmark(10000)
