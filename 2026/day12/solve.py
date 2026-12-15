import itertools
import math
import sys
from pathlib import Path

sys.path.append(str(Path(__file__).resolve().parent.parent))

from JoesAOCHelpers import read_input_as_grid
from JoesAoCSolver import JoesAoCSolver


def heuristic(start: tuple[int, int], end: tuple[int, int]) -> float:
    return abs(start[0] - end[0]) + abs(start[1] - end[1])


class Day12Solver(JoesAoCSolver):
    def parse_input(self):

        rooms = {}

        for r in self.input_data.split("\n\n\n"):
            _, name, *rest = r.split()
            rooms[name[1:-2]] = [
                read_input_as_grid("\n".join(rest[len(rest) // 2 :])),
                read_input_as_grid("\n".join(rest[: len(rest) // 2])),
                {},  # Dictionary to store the cost between entrances
            ]

        return rooms

    def AStar(self, start, end, neighbors, heuristic):
        movement_cost = {start: 0}
        estimated_cost = {start: heuristic(start, end)}

        closed = set()
        open = {start}
        came_from = {}

        while open:
            current = min(open, key=lambda x: estimated_cost.get(x, math.inf))

            if current == end:
                path = []
                while current in came_from:
                    path.append(current)
                    current = came_from[current]

                path.append(start)
                path.reverse()
                return path

            open.remove(current)
            closed.add(current)

            for neighbor, cost in neighbors(current):
                if neighbor in closed:
                    continue

                tentative_g_score = movement_cost[current] + cost

                if neighbor not in open:
                    open.add(neighbor)
                elif tentative_g_score >= movement_cost.get(neighbor, math.inf):
                    continue

                came_from[neighbor] = current
                movement_cost[neighbor] = tentative_g_score
                estimated_cost[neighbor] = tentative_g_score + heuristic(neighbor, end)

        return None

    def part1(self):
        rooms = self.parse_input()

        for name, (grid, _, _) in rooms.items():
            print(name, grid.get_bounds())
            print(grid.index_of("."))

        # Precompute the cost between each entrance in each room
        for room in rooms:
            grid = rooms[room][0]
            dots = set(grid.index_of("."))
            bounds = grid.get_bounds()

            entrances = [
                dot
                for dot in dots
                if dot[0] == bounds[0]
                or dot[0] == bounds[1]
                or dot[1] == bounds[2]
                or dot[1] == bounds[3]
            ]

            for pair in itertools.combinations(entrances, 2):
                path = self.AStar(
                    pair[0],
                    pair[1],
                    lambda x, grid=grid, dots=dots: [
                        (neighbor, 1)
                        for neighbor in grid.neighbors(x)
                        if neighbor in dots
                    ],
                    heuristic,
                )

                if path:
                    rooms[room][2][pair] = len(path) - 1
        costs = {name: room[2].copy() for name, room in rooms.items()}

        size = rooms["T"][0].get_bounds()[1] + 1
        layout_size = rooms["T"][1].get_bounds()[1] + 1
        # depth of 9, 8 recursive expansions + the initial level
        for depth in range(1, 10):
            next_costs = {}
            next_size = size * layout_size

            for name, (_, layout, _) in rooms.items():
                graph = {}

                def add_edge(a, b, cost, graph=graph):
                    graph.setdefault(a, {})[b] = cost
                    graph.setdefault(b, {})[a] = cost

                for y in range(layout_size):
                    for x in range(layout_size):
                        child = layout[x, y]

                        for (a, b), cost in costs[child].items():
                            add_edge(
                                (x * size + a[0], y * size + a[1]),
                                (x * size + b[0], y * size + b[1]),
                                cost,
                            )

                # Connect adjacent child rooms
                for x, y in list(graph):
                    if x % size == size - 1:
                        target = (x + 1, y)
                        if target in graph:
                            add_edge((x, y), target, 1)

                    if y % size == size - 1:
                        target = (x, y + 1)
                        if target in graph:
                            add_edge((x, y), target, 1)

                # Identify outer entrances
                entrances = [
                    (x, y)
                    for x, y in graph
                    if x in (0, next_size - 1) or y in (0, next_size - 1)
                ]

                # Calculate new traversal costs
                next_costs[name] = {}

                for a, b in itertools.combinations(entrances, 2):
                    path = self.AStar(
                        a,
                        b,
                        lambda node, graph=graph: graph[node].items(),
                        heuristic,
                    )

                    if path:
                        next_costs[name][a, b] = sum(
                            graph[u][v] for u, v in itertools.pairwise(path)
                        )

            costs = next_costs
            size = next_size

            result = min(
                (
                    cost
                    for (a, b), cost in costs["T"].items()
                    if {a[0], b[0]} == {0, size - 1}
                ),
                default=None,
            )

            print(f"Depth {depth}: {result}")

        return result

    def part1_examples(self):
        return [
            (
                """Room "T":

92tt9
2929t
TTt2T
ttt29
99t9t

##.##
##..#
..#..
#...#
##.##


Room "t":

t9tt9
9t2tt
t9t9t
tt22t
9tt29

##.##
##..#
..#..
#..##
##.##


Room "9":

92229
ttt9t
t2ttt
t9t29
9tt9t

##.##
###.#
..#..
#.###
##.##


Room "2":

92299
222t2
222t2
9t222
29229

##.##
#..##
..#..
##..#
##.##""",
                19472200,
            ),
        ]

    def part2(self):
        return 0


if __name__ == "__main__":
    solver = Day12Solver()
    # solver.run("assertions")
    solver.run("real")
    # solver.benchmark(10000)
