import sys
from pathlib import Path

sys.path.append(str(Path(__file__).resolve().parent.parent))
from JoesAoCSolver import JoesAoCSolver

from itertools import product
import functools
from collections import deque

def saftey_feature(func):
    @functools.wraps(func)
    def wrapper(self, *args, **kwargs):
        before_display = self.display        
        func(self, *args, **kwargs)
        after_display = self.display
        if len(str(after_display)) > 4:
            self.display = before_display
    return wrapper

class FancyMicrowave:

    display = 0

    def reset(self):
        self.display = 0

    def press_button(self, button):
        if "*" in button:
            self.mult(int(button[2:-1]))
        elif "/" in button:
            self.divide(int(button[2:-1]))
        elif "oct" in button:
            self.oct_rep()
        elif "bksp" in button:
            self.backspace()
        elif "->" in button:
            arrow_index = button.index("-")
            self.replace(button[1:arrow_index], button[arrow_index+2: -1])
        else: 
            self.append(button[1:-1])

    @saftey_feature
    def mult(self, number: int):
        self.display *= number

    @saftey_feature
    def append(self, number: str):
        if self.display == 0:
            self.display = int(number)
        else: 
            self.display = int(str(self.display) + number)
    @saftey_feature
    def divide(self, number: int):
        self.display //= number

    @saftey_feature
    def replace(self, a: str, b: str):
        str_display = str(self.display)
        self.display = int(str_display.replace(a.strip(), b.strip()))

    @saftey_feature
    def oct_rep(self): 
        self.display = int(oct(self.display)[2:])

    @saftey_feature
    def backspace(self):
        str_display = str(self.display)
        if len(str_display) == 1:
            str_display = 0
        else:
            self.display = int(str(self.display)[:-1])


class Day05Solver(JoesAoCSolver):

    def parse_input(self):
        return list(self.input_data.split())

    def part1(self):

        microwave = FancyMicrowave()
        buttons = self.parse_input()

        groups = list(product(buttons, repeat = 3)) + list(product(buttons, repeat = 2)) + list(product(buttons, repeat=1))

        timings = set()
        for group in groups:
            microwave.reset()
            for button in group:
                microwave.press_button(button)
            if microwave.display not in timings:
                print(" ".join(group), microwave.display)
                timings.add(microwave.display)
   
      
     
        return sum(timings)

    def part1_examples(self):
        return [("[9] [*9] [/2] [1->9] [oct] [bksp]", 4268)]

    def part2(self):
        microwave = FancyMicrowave()
        buttons = self.parse_input()

        visited = {0}
        queue = deque([0])

        while queue:
            current_val = queue.popleft()

            for button in buttons:
                microwave.display = current_val
                microwave.press_button(button)
                next_val = microwave.display

                if next_val not in visited:
                    visited.add(next_val)
                    queue.append(next_val)

        return sum(visited)

    def part2_examples(self):
        return [("[9] [*9] [/2] [1->9] [oct] [bksp]", 35332647)]


if __name__ == "__main__":
    solver = Day05Solver()
    # solver.run("assertions")
    solver.run("real")
    # solver.benchmark(1000)
