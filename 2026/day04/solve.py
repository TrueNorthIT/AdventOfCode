import sys
from pathlib import Path

sys.path.append(str(Path(__file__).resolve().parent.parent))
from JoesAoCSolver import JoesAoCSolver

class Day04Solver(JoesAoCSolver):

    def parse_input(self, part: 1|2):
        if part == 1:
          return [list(line) for line in self.input_data.strip().split("\n")]
        if part == 2:
          return self.input_data.strip().replace("\n", "")

        
    def part1(self):
      sum = 0
      for barcode in self.parse_input(1):
          for step in range(1,len(barcode)+1):
            if self.check_barcode(barcode, step) is not False:
              sum += step
              break

      return sum


    # build up repeating chunks until the pattern is complete
    def check_barcode(self, barcode: list[str], repeat_pattern: int):
        pattern = [None] * repeat_pattern
        for index, char in enumerate(barcode):
            if char != "?":
                if pattern[index % repeat_pattern] is None:
                    pattern[index % repeat_pattern] = char
                elif pattern[index % repeat_pattern] != char:
                    return False
        return True

  
    def part1_examples(self):
        return [
            (
                """rgbrgbrgbr
?rv
o??v???y
??bg?v??
??b?????
???
""",
                16,
            )
        ]

    def part2(self):        
      sum = 0
      barcode = self.parse_input(2)
      for step in range(1,len(barcode)+1):
        if self.check_barcode(barcode, step) is not False:
          sum += step
          break

      return sum


    def part2_examples(self):
        return [
            (
                """rro??
?g
?g???
??r?????
??g?
??
yy?v?o
???v
b?g??
?y??v?or
????r?o
??
?????
?r??v?r
""",
                16,
            )
        ]


if __name__ == "__main__":
    solver = Day04Solver()
    # solver.run("assertions")
    solver.run("real")
    # solver.benchmark(100)
