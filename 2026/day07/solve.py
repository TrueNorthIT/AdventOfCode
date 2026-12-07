import sys
from pathlib import Path

sys.path.append(str(Path(__file__).resolve().parent.parent))
import re
from collections import defaultdict, deque

from JoesAoCSolver import JoesAoCSolver
from z3 import Real, Solver, sat


class Day07Solver(JoesAoCSolver):
    def parse_input(self, input_data=None):

        positions = {}
        unresolved = []

        for line in (input_data or self.input_data).splitlines():
            if " is at " in line:
                name, coords = line.split(" is at ")
                x, y = map(int, coords.split(","))
                positions[name] = (x, y)
            elif " is " in line and " from " in line:
                name, rest = line.split(" is ")
                dxdy, ref_name = rest.split(" from ")
                dx, dy = map(int, dxdy.split(","))
                if ref_name in positions:
                    x, y = positions[ref_name]
                    positions[name] = (x + dx, y + dy)
                else:
                    unresolved.append((name, dx, dy, ref_name))
            elif " is between " in line:
                name, rest = line.split(" is between ")
                ref1, ref2 = rest.split(" and ")
                if ref1 in positions and ref2 in positions:
                    x1, y1 = positions[ref1]
                    x2, y2 = positions[ref2]
                    positions[name] = ((x1 + x2) // 2, (y1 + y2) // 2)
                else:
                    unresolved.append((name, ref1, ref2))
        return positions, unresolved

    def part1(self, input_data=None, to_find="SHOVEL"):
        positions, unresolved = self.parse_input(input_data)

        if to_find in positions:
            return ",".join(map(str, positions[to_find]))

        while unresolved:
            name, *rest = unresolved.pop(0)
            if len(rest) == 3:
                dx, dy, ref_name = rest
                if ref_name in positions:
                    x, y = positions[ref_name]
                    positions[name] = (x + dx, y + dy)
                    if name == to_find:
                        return ",".join(map(str, positions[name]))
                else:
                    unresolved.append((name, dx, dy, ref_name))
            elif len(rest) == 2:
                ref1, ref2 = rest
                if ref1 in positions and ref2 in positions:
                    x1, y1 = positions[ref1]
                    x2, y2 = positions[ref2]
                    positions[name] = ((x1 + x2) // 2, (y1 + y2) // 2)
                    if name == to_find:
                        return ",".join(map(str, positions[name]))
                else:
                    unresolved.append((name, ref1, ref2))
        return positions

    def part2(self):
        lines = [l.strip() for l in self.input_data.splitlines() if l.strip()]

        adj = defaultdict(set)
        line_vars = []
        for line in lines:
            names = re.findall(r"\b[A-Z]+\b", line)
            line_vars.append((line, names))
            for a in names:
                for b in names:
                    if a != b:
                        adj[a].add(b)

        component = set()
        q = deque(["X"])
        while q:
            curr = q.popleft()
            if curr not in component:
                component.add(curr)
                q.extend(adj[curr])

        s = Solver()
        vars_map = {name: (Real(f"{name}_x"), Real(f"{name}_y")) for name in component}

        for line, names in line_vars:
            if not any(n in component for n in names):
                continue
            if " is at " in line:
                name, coords = line.split(" is at ")
                x, y = map(int, coords.split(","))
                vx, vy = vars_map[name]
                s.add(vx == x, vy == y)
            elif " is " in line and " from " in line:
                name, rest = line.split(" is ")
                dxdy, ref = rest.split(" from ")
                dx, dy = map(int, dxdy.split(","))
                vx, vy = vars_map[name]
                rx, ry = vars_map[ref]
                s.add(vx == rx + dx, vy == ry + dy)
            elif " is between " in line:
                name, rest = line.split(" is between ")
                ref1, ref2 = rest.split(" and ")
                vx, vy = vars_map[name]
                x1, y1 = vars_map[ref1]
                x2, y2 = vars_map[ref2]
                s.add(2 * vx == x1 + x2, 2 * vy == y1 + y2)

        if s.check() == sat:
            m = s.model()
            xx, xy = vars_map["X"]
            return f"{m[xx]},{m[xy]}"
        return None


if __name__ == "__main__":
    solver = Day07Solver()
    # solver.run("assertions")
    solver.run("real")
    # solver.benchmark(10000)
