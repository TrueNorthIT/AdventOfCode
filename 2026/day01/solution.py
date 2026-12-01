from dataclasses import dataclass
from functools import reduce
from typing import Dict, List


def get_puzzle_input(example:bool = False, most_common:bool=True) -> List[int]:
    puzzle_list: List[int] = []
    puzzle_mappings: Dict[int, int] = {}

    file = "example" if example else "puzzle_input"

    with open(f"./2026/day01/{file}", 'r') as input_file:
        while (line := input_file.readline()) != '':
            value = int(line)
            if value not in puzzle_list:
                puzzle_list.append(value)
                puzzle_mappings[value] = 1
                print(value, puzzle_list)
                continue

            cur_pos = puzzle_list.index(value)
            puzzle_mappings[value] = puzzle_mappings[value] + 1

            if cur_pos != 0:
                otr_pos = cur_pos

                for otr_pos in range(cur_pos, -1, -1):
                    value_appearences = puzzle_mappings[value]
                    prev_appearences = puzzle_mappings[puzzle_list[otr_pos - 1]]

                    if value_appearences <= prev_appearences:
                        break

                if otr_pos != cur_pos:
                    print(f"{value}->{puzzle_list[cur_pos - 1]}", f"{value_appearences}-{prev_appearences}", "switch" if value_appearences > prev_appearences else "")
                    
                    puzzle_list.remove(value)
                    puzzle_list.insert(otr_pos, value)

            print(value, puzzle_list)

    print(puzzle_mappings)

    top_three = puzzle_list[:3] if most_common else puzzle_list[-3:]

    print(puzzle_list)

    return top_three


if __name__ == "__main__":
    example = False
    most_value = get_puzzle_input(example=example, most_common=True)
    least_value = get_puzzle_input(example=example, most_common=False)

    print(reduce(lambda value, current: value * current,most_value))
    print(reduce(lambda value, current: value * current,least_value))
    