import sys
from pathlib import Path

sys.path.append(str(Path(__file__).resolve().parent.parent))
from JoesAoCSolver import JoesAoCSolver

class Day02Solver(JoesAoCSolver):

    def parse_input(self):
      return  list(self.input_data)
    
    def part1(self):  

      sequence = "roygbv"

      current_index = 0

      instructions = self.parse_input()
      distance = 0

      for waypoint in instructions:
        # print("We are at", sequence[current_index], "moving to", waypoint)
        next_index = sequence.index(waypoint)

        # Calculate the number of steps to move from current_index to next_index in the repeating sequence
        steps = (next_index - current_index) % len(sequence)
        steps = 6 if steps == 0 else steps
        # print("Steps to move:", steps)
        distance += steps
        current_index = next_index
      return distance



    def part1_examples(self):
        return [
            ("roygbv", 11,),
            ("vbgyor", 30,),
            ("vvvvvv", 35)
        ]

    def part2(self):  
      instructions = self.parse_input()

      possible_waypoints = {
        "r": instructions.count("r"),
        "o": instructions.count("o"),
        "y": instructions.count("y"),
        "g": instructions.count("g"),
        "b": instructions.count("b"),
        "v": instructions.count("v")
      }

      colour_to_colour_distances = {
        "r": {
          "r": 6,
          "o": 1,
          "y": 2,
          "g": 3,
          "b": 4,
          "v": 5
        },
        "o": {
          "r": 5,
          "o": 6,
          "y": 1,
          "g": 2,
          "b": 3,
          "v": 4
        },
        "y": {
          "r": 4,
          "o": 5,
          "y": 6,
          "g": 1,
          "b": 2,
          "v": 3
        },
        "g": {
          "r": 3,
          "o": 4,
          "y": 5,
          "g": 6,
          "b": 1,
          "v": 2
        },
        "b": {
          "r": 2,
          "o": 3,
          "y": 4,
          "g": 5,
          "b": 6,
          "v": 1
        },
        "v": {
          "r": 1,
          "o": 2,
          "y": 3,
          "g": 4,
          "b": 5,
          "v": 6
        }
      }


      total_distance = 0
      current_waypoint = "r"
      while any(possible_waypoints.values()):
        farthest_colour = max(
          ["r", "o", "y", "g", "b", "v"],
          key=lambda c: colour_to_colour_distances[current_waypoint][c] if possible_waypoints[c] else -1
        )
        total_distance += colour_to_colour_distances[current_waypoint][farthest_colour]
        current_waypoint = farthest_colour
        possible_waypoints[farthest_colour] -= 1

      return total_distance
  
    
    def part2_examples(self):
      return [
              ("rybryb", 32,),
              ("groovyyoyo", 55),
              ("roygbvroygbvroygbv", 103)
          ]


if __name__ == "__main__":
    solver = Day02Solver()
    # solver.run("assertions")
    # solver.run("real")
    solver.benchmark(10000)
