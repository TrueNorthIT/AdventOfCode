import sys
from pathlib import Path

sys.path.append(str(Path(__file__).resolve().parent.parent))
from JoesAoCSolver import JoesAoCSolver


class Day04Solver(JoesAoCSolver):
    def parse_input(self, part: 1 | 2):
        if part == 1:
            return [list(line) for line in self.input_data.strip().split("\n")]
        if part == 2:
            return self.input_data.strip().replace("\n", "")

    def part1(self):
        sum = 0
        for barcode in self.parse_input(1):
            barcode_without_wildcards = {
                index: char for index, char in enumerate(barcode) if char != "?"
            }
            for step in range(1, len(barcode) + 1):
                if self.check_barcode(barcode_without_wildcards, step) is not False:
                    sum += step
                    break

        return sum

    # Check a barcode for an instruction length
    # We don't care about wildcards at all, they can match any character.
    # We use mod to "try" the char againsst all of it's possible positions in the repeating pattern.
    # If two chars mod map to the same index but they are different colours the pattern is invalid.
    def check_barcode(self, barcode_without_wildcards, step):
        pattern = {}

        for index, char in barcode_without_wildcards.items():
            if pattern.setdefault(index % step, char) != char:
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
        barcode_without_wildcards = {
            index: char for index, char in enumerate(barcode) if char != "?"
        }
        for step in range(1, len(barcode) + 1):
            if self.check_barcode(barcode_without_wildcards, step) is not False:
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
    solver.run("assertions")
    # solver.run("real")
    solver.benchmark(100)
