import sys
from pathlib import Path
from math import prod

sys.path.append(str(Path(__file__).resolve().parent.parent))
from JoesAoCSolver import JoesAoCSolver
from collections import Counter


class Day01Solver(JoesAoCSolver):

    def parse_input(self):
        return [
            int(line)
            for line in self.input_data.splitlines()
        ]
    
    def part1(self):
      a = self.parse_input()
      count =  Counter(a)
      most_common = [n for n, _ in count.most_common(3)]
      print(most_common)
      

      return prod(most_common)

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
      a = self.parse_input()
      count =  Counter(a)
      least_common = [n for n, _ in count.most_common()[:-4:-1]]
      print(least_common)      

      return prod(least_common)
    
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
    solver.run("real")
    # solver.benchmark(1000)
