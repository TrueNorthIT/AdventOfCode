import sys
from pathlib import Path
from collections import defaultdict
from math import prod

sys.path.append(str(Path(__file__).resolve().parent.parent))
from JoesAoCSolver import JoesAoCSolver


class Counter: 
  def __init__(self, iterable):
    self.data = defaultdict(int)
    for item in iterable:
      self.data[item] += 1

  def most_common(self, n=None):
    sorted_keys = sorted(self.data, key=self.data.__getitem__, reverse=True)    
    return sorted_keys[:n]

  def least_common(self, n=None):
    sorted_keys = sorted(self.data, key=self.data.__getitem__)
    return sorted_keys[:n]

class Day01Solver(JoesAoCSolver):

    def parse_input(self):
      return [int(line) for line in self.input_data.splitlines()]
    
    def part1(self):  
      return prod([n for n in Counter(self.parse_input()).most_common(3)])

    def part1_examples(self):
        return [
            (
                """57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76""",
                186276,
            )
        ]

    def part2(self):  
      return prod([n for n in Counter(self.parse_input()).least_common(3)])
  
    
    def part2_examples(self):
        return [
            (
                """57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76""",
                193050,
            )
        ]


if __name__ == "__main__":
    solver = Day01Solver()
    # solver.run("assertions")
    # solver.run("real")
    solver.benchmark(10000)
