import math
import sys
from pathlib import Path

sys.path.append(str(Path(__file__).resolve().parent.parent))
from JoesAoCSolver import JoesAoCSolver


class Day08Solver(JoesAoCSolver):
    def parse_input(self):
        seed = self.input_data.splitlines()[0].split(": ")[1]
        password_start = int(self.input_data.splitlines()[1].split(": ")[1])
        password_length = int(self.input_data.splitlines()[2].split(": ")[1])
        return seed, password_start, password_length

    def part1_examples(self):
        return [
            (
                """Seed: abcde
Password start: 60
Password length: 8""",
                "dceacbed",
            )
        ]

    def part1(self):
        seed, password_start, password_length = self.parse_input()
        grown_string = seed

        n = 0
        while len(grown_string) < password_start + password_length:
            grown_string += (grown_string[n : n + n + 1])[::-1]
            n += 1

        return grown_string[password_start - 1 : password_start + password_length - 1]

    def part2_examples(self):
        return [
            (
                """Seed: abcde
Password start: 60
Password length: 8""",
                "dceacbed",
            )
        ]

    def length_at_n(self, password_length, n):
        return password_length + (n * (n + 1)) // 2

    def get_password(self, seed, password_start, password_length):
        seed_len = len(seed)

        def char_at(index):
            while index >= seed_len:
                triangular_index = (math.isqrt(1 + 8 * (index - seed_len)) - 1) // 2
                r = (index - seed_len) - triangular_index * (triangular_index + 1) // 2
                index = 2 * triangular_index - r
            return seed[index]

        start_idx = password_start - 1
        return "".join(char_at(start_idx + offset) for offset in range(password_length))

    def part2(self):
        seed, password_start, password_length = self.parse_input()
        password_start += 100000000000000

        n = 1
        end_len = 0

        while end_len < password_start:
            n += 1
            end_len = self.length_at_n(password_length, n)

        password = self.get_password(seed, password_start, password_length)

        print("Calculated password is", password)

        print("Calculated end_len is", end_len, "for n =", n)

        return 0


if __name__ == "__main__":
    solver = Day08Solver()
    solver.run("assertions")
    solver.run("real")
    # solver.benchmark(100)
