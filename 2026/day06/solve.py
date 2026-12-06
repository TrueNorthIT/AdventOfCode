import functools
import sys
from pathlib import Path

sys.path.append(str(Path(__file__).resolve().parent.parent))
from JoesAoCSolver import JoesAoCSolver
from itertools import permutations
from math import sqrt
import time
from collections import defaultdict



stats = {
    "attempts": 0,
    "pruned": 0,
    "max_placed": 1,
    "start_time": time.time(),
}

def find_light(g, light):
    target = str(light)
    for r, row in enumerate(g):
        for c, val in enumerate(row):
            if val == target:
                return r, c
    return None

def try_place_light(g, pos, light):
    try:
        if pos[0] < 0 or pos[1] < 0:
            return False
        if g[pos[0]][pos[1]] == " ":
            g[pos[0]][pos[1]] = str(light)
            return True
        return False
    except IndexError:
        return False

def extend_from_light(g, light, new_lights):
    pos = find_light(g, light)
    for next_light in new_lights:
        if find_light(g, next_light) is not None:
            continue

        positions = [
            (pos[0] + 2, pos[1]),
            (pos[0] - 2, pos[1]),
            (pos[0], pos[1] + 2),
            (pos[0], pos[1] - 2),
        ]

        worked = False
        for target_pos in positions:
            if try_place_light(g, target_pos, next_light):
                worked = True
                break

        if not worked:
            raise IndexError("Bugger")
    return g

# Works for example, blows up on real :( 
def solve_recursive(g, to_expand, expanded):
    stats["attempts"] += 1

    placed_count = len(expanded) + len(to_expand)

    if placed_count > stats["max_placed"]:
        stats["max_placed"] = placed_count
        elapsed = time.time() - stats["start_time"]
        print(
            f"[New Best] {placed_count}/{total_lights} lights placed | "
            f"Attempts: {stats['attempts']:,} | Elapsed: {elapsed:.2f}s"
        )

    elif stats["attempts"] % 5000 == 0:
        elapsed = time.time() - stats["start_time"]
        print(
            f"[Working...] Best: {stats['max_placed']}/{total_lights} | "
            f"Current: {placed_count}/{total_lights} | "
            f"Attempts: {stats['attempts']:,} | Pruned: {stats['pruned']:,} | "
            f"Time: {elapsed:.2f}s"
        )

    if len(expanded) == total_lights:
        elapsed = time.time() - stats["start_time"]
        print(
            f"[SOLVED] Found in {stats['attempts']:,} attempts ({elapsed:.2f}s)!"
        )
        return g

    current_light = to_expand[0]
    remaining_queue = to_expand[1:]

    unplaced_neighbours = [
        n for n in connection_map[current_light] if find_light(g, n) is None
    ]

    for option in permutations(unplaced_neighbours):
        grid_copy = [row[:] for row in g]
        try:
            extend_from_light(grid_copy, current_light, option)

            next_queue = remaining_queue + list(option)
            next_expanded = expanded | {current_light}

            result = solve_recursive(grid_copy, next_queue, next_expanded)
            if result is not None:
                return result

        except IndexError:
            stats["pruned"] += 1
            continue

    return None



def solve_forced(g, start_corner, total_lights, connection_map):


    def set_cell(g, r, c, light):
        g[r * 2][c * 2] = light

    def get_cell(g, r, c):        
        return g[r * 2][c * 2]


    side_size = int(sqrt(total_lights)) - 1
    placed = set()

    # start from the corner
    set_cell(g, 0, 0, start_corner)
    placed.add(start_corner)

    right_nb, down_nb = connection_map[start_corner]
    # we can safely set it's two connections
    set_cell(g, 0, 1, right_nb)
    set_cell(g, 1, 0, down_nb)
    placed.update([right_nb, down_nb])


    # if we place the top two rows the only option then is down

    # 4--9--2
    # |  |  |
    # 1--6--5
    # |  |  |
    # ?--?--?

    # so when we go to place 1, it's top neighbour is already set, it's left neighbour is set (empty) and it's right neighour is already set, that means it has to go below

    for c in range(1, side_size):
        curr = get_cell(g, 0, c)
        below_left = get_cell(g, 1, c - 1)

        diag = next(
            x for x in connection_map[curr]
            if x not in placed and x in connection_map[below_left]
        )

        set_cell(g, 1, c, diag)
        placed.add(diag)

        right = next(x for x in connection_map[curr] if x not in placed)
        set_cell(g, 0, c + 1, right)
        placed.add(right)

    last_top = get_cell(g, 0, side_size)
    last_row1 = next(x for x in connection_map[last_top] if x not in placed)
    set_cell(g, 1, side_size, last_row1)
    placed.add(last_row1)

    for r in range(2, side_size+1):
        for c in range(side_size+1):
            above = get_cell(g, r - 1, c)
            down = next(x for x in connection_map[above] if x not in placed)
            set_cell(g, r, c, down)
            placed.add(down)

    return g



class Day06Solver(JoesAoCSolver):

    def parse_input(self):

        connection_map = defaultdict(list)
        for line in self.input_data.split("\n"):
            num_str, rest = line.split("-", 1)
            num = int(num_str)
            connections = list(map(int, rest.split(",")))
            connection_map[num].extend(connections)
            for con in connections:
                connection_map[con].append(num)

        return connection_map

    def pprint(self, grid):

        for row in grid:
            print("".join(map(str, row))) 


       
    def part1(self):
        connection_map = self.parse_input()
        total_lights = len(connection_map)

        sorted_asc = dict(sorted(connection_map.items(), key=lambda item: len(item[1])))
        side_size = (int(sqrt(total_lights)) * 2) - 1
        grid = [[" " for _ in range(side_size)] for _ in range(side_size)]
        corners = list(sorted_asc.keys())[:4]
        start_corner = corners[0]

        grid = [[" " for _ in range(side_size)] for _ in range(side_size)]
        solved_grid = solve_forced(grid, start_corner, total_lights, connection_map)

        self.pprint(solved_grid)

        centre = side_size//2
        return int(solved_grid[centre][centre])


    def part1_examples(self):
        return [
            (
                """7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3""",
                6,
            )
        ]

    def part2(self):
        connection_map = self.parse_input()
        total_lights = len(connection_map)

        print(f"We have {total_lights} lights!")

        sorted_asc = dict(sorted(connection_map.items(), key=lambda item: len(item[1])))
        side_size = (int(sqrt(total_lights)) * 2) - 1
        grid = [[" " for _ in range(side_size)] for _ in range(side_size)]
        corners = list(sorted_asc.keys())[:4]
        start_corner = corners[0]

        grid = [[" " for _ in range(side_size)] for _ in range(side_size)]
        solved_grid = solve_forced(grid, start_corner, total_lights, connection_map)

        # self.pprint(solved_grid)


        compact = [row[::2] for row in grid[::2]]

        l1_loc = (0, 0)

        for r in range(41):
            for c in range(41):
                if compact[r][c] == 1:
                    l1_loc = (r, c)
        print(f"Light1 is at : {l1_loc}")

        # we don't need to physicaly rotate the grid, just know the offset from our value to the real value

        desired_l1_loc = (47, 30)
        x_off = desired_l1_loc[0] - l1_loc[0]
        y_off = desired_l1_loc[1] + l1_loc[1]

        print(f"Offset is {x_off}, {y_off}")

        for r in range(41):
            for c in range(41):
                if compact[r][c] == 2026:
                    x = r + x_off
                    y = y_off - c
                    return f"{x},{y}"
    


if __name__ == "__main__":
    solver = Day06Solver()
    # solver.run("assertions")
    solver.run("real")
    # solver.benchmark(1000)
