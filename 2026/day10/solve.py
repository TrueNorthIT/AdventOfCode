import math
import sys
from pathlib import Path

sys.path.append(str(Path(__file__).resolve().parent.parent))
from collections import deque
from heapq import heappop, heappush
from itertools import count

from JoesAOCHelpers import Grid, read_input_as_grid
from JoesAoCSolver import JoesAoCSolver


def heuristic(a: tuple[int, int], b: tuple[int, int], grid: Grid) -> int:
    # Can#t move onto # so inf
    if grid[a] == "#" or grid[b] == "#":
        return math.inf
    return abs(a[0] - b[0]) + abs(a[1] - b[1])


def AStar(start: tuple[int, int], end: tuple[int, int], grid: Grid):
    movement_cost = {}
    estimated_cost = {}

    movement_cost[start] = 0
    estimated_cost[start] = heuristic(start, end, grid)

    closed = set()

    open = {start}
    came_from = {}

    while len(open) > 0:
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

        for neighbor in grid.neighbors(current):
            if neighbor in closed or grid[neighbor] == "#":
                continue
            tentative_g_score = movement_cost[current] + 1
            if neighbor not in open:
                open.add(neighbor)
            elif tentative_g_score >= movement_cost.get(neighbor, math.inf):
                continue

            came_from[neighbor] = current
            movement_cost[neighbor] = tentative_g_score
            estimated_cost[neighbor] = tentative_g_score + heuristic(
                neighbor, end, grid
            )

    return None


# Works but is too slow :(
def bfs(grid: Grid):
    robots = frozenset(grid.index_of("@"))
    shelters = set(grid.index_of("S"))

    queue = deque([(robots, 0)])
    visited = {robots}

    directions = [(0, 1), (0, -1), (1, 0), (-1, 0)]

    while queue:
        current, distance = queue.popleft()

        if current <= shelters:
            return distance

        for dr, dc in directions:
            positions = set(current)

            ordered = sorted(current, key=lambda p: p[0] * dr + p[1] * dc, reverse=True)

            for r, c in ordered:
                neighbor = (r + dr, c + dc)

                if (
                    grid.in_bounds(neighbor)
                    and grid[neighbor] != "#"
                    and neighbor not in positions
                ):
                    positions.remove((r, c))
                    positions.add(neighbor)

            state = frozenset(positions)

            if state not in visited:
                visited.add(state)
                queue.append((state, distance + 1))

    return None


def p2_AStar(grid: Grid):
    robots = frozenset(grid.index_of("@"))
    shelters = set(grid.index_of("S"))
    directions = [(0, 1), (0, -1), (1, 0), (-1, 0)]

    distances = {shelter: 0 for shelter in shelters}
    queue = deque(shelters)

    while queue:
        current = queue.popleft()

        for neighbor in grid.neighbors(current):
            if neighbor in distances or grid[neighbor] == "#":
                continue

            distances[neighbor] = distances[current] + 1
            queue.append(neighbor)

    def heuristic(robots):
        # the "best" move we can make is one that minimises the maximum distance of any robot to a shelter
        return max(distances.get(robot, math.inf) for robot in robots)

    movement_cost = {robots: 0}
    estimated_cost = {robots: heuristic(robots)}

    counter = count()
    open = [(estimated_cost[robots], next(counter), robots)]
    closed = set()

    while len(open) > 0:
        _, _, current = heappop(open)

        if current in closed:
            continue

        if current <= shelters:
            return movement_cost[current]

        closed.add(current)

        for dr, dc in directions:
            positions = set()

            for r, c in current:
                neighbor = (r + dr, c + dc)

                if neighbor in distances:
                    positions.add(neighbor)
                else:
                    positions.add((r, c))
            # frozen set so it's hashable for the cost dicts
            neighbor = frozenset(positions)

            if neighbor in closed:
                continue

            tentative_g_score = movement_cost[current] + 1

            if tentative_g_score >= movement_cost.get(neighbor, math.inf):
                continue

            movement_cost[neighbor] = tentative_g_score
            estimated_cost[neighbor] = tentative_g_score + heuristic(neighbor)

            heappush(open, (estimated_cost[neighbor], next(counter), neighbor))

    return None


class Day10Solver(JoesAoCSolver):
    def parse_input(self):
        maps = self.input_data.split("\n\n")
        return [read_input_as_grid(m) for m in maps]

    def part1(self):
        grids = self.parse_input()
        grid_costs = []
        for i, grid in enumerate(grids):
            robots = grid.index_of("@")
            shelters = grid.index_of("S")
            costs = {}

            for robot in robots:
                for shelter in shelters:
                    path = AStar(robot, shelter, grid)
                    costs[(i, robot, shelter)] = len(path) - 1 if path else math.inf

            grid_cost = 0
            assigned_shelters = set()
            for robot in robots:
                min_cost = math.inf
                best_shelter = None
                for shelter in shelters:
                    if shelter in assigned_shelters:
                        continue
                    cost = costs.get((i, robot, shelter), math.inf)
                    if cost < min_cost:
                        min_cost = cost
                        best_shelter = shelter
                if best_shelter is not None:
                    assigned_shelters.add(best_shelter)
                    grid_cost += min_cost

            print(f"Finished processing grid {i} with cost {grid_cost}")
            grid_costs.append(grid_cost)

        return math.prod(grid_costs)

    def part2(self):
        print("Starting part 2\n")
        grids = self.parse_input()
        grid_costs = []
        for i, grid in enumerate(grids):
            cost = p2_AStar(grid)
            print(f"Finished processing grid {i} with cost {cost}")
            grid_costs.append(cost)

        return math.prod(grid_costs)

    def part1_examples(self):
        return [
            (
                """###################
#@#...#@....#@....#
#.#.#.#.###.#.#####
#...#.#.#.#.#.#...#
#.#####.#.#.#.#.#.#
#....S#...#S#...#S#
###################

#########################
#@..#.#@....#@..#.#@....#
#.###.#.#####.#.#.#####.#
#.....#.#...#.#.#.#.#...#
#####.#.#.###.###.#.#.###
#....S#....S#....S#....S#
#########################

#########################
#@..#...#@....#.#@......#
#.#.#.#.#.#####.#.#.#####
#.#...#.#.#.....#.#.....#
#.#######.#.###.#.#####.#
#...#...#.#...#.#.#...#.#
#.#.#.###.###.#.#.###.#.#
#.#....S#.....#S#...#..S#
#########################""",
                48384,
            )
        ]

    #     def part2(self):
    #         if USE_GOLF:
    #             return self.part2_golf()
    #         else:
    #             return self.part2_algo()

    def part2_examples(self):
        return [
            (
                """###################
#@#...#@....#@....#
#.#.#.#.###.#.#####
#...#.#.#.#.#.#...#
#.#####.#.#.#.#.#.#
#....S#...#S#...#S#
###################""",
                21,
            ),
            (
                """#########################
#@..#.#@....#@..#.#@....#
#.###.#.#####.#.#.#####.#
#.....#.#...#.#.#.#.#...#
#####.#.#.###.###.#.#.###
#....S#....S#....S#....S#
#########################""",
                16,
            ),
        ]


if __name__ == "__main__":
    solver = Day10Solver()
    # solver.run("assertions")
    solver.run("real")
    # solver.benchmark(1000)
