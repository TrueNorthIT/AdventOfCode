from array import array
from collections import defaultdict
from operator import itemgetter
import sys
from pathlib import Path

DAY_DIR = Path(__file__).parent.parent

# Answers the puzzle text gives for the sample input.
PART1_SAMPLE_ANSWER = 0
PART2_SAMPLE_ANSWER = 0


def part1(text: str) -> int:
    lines = text.splitlines()
    dict = defaultdict()

    ## Constructs our Dictionary
    for x in lines:
        key = str(x)

        if key in dict:
            dict.update({key:dict[key]+1})
        else:
            dict.setdefault(x,1)

    ## print(dict)
    ## Gets our 3 largest numbers and multiplies them
    total = 1

    dict_values: list = list(dict.values())

    dict_items: list = list(dict.items())
    
    # values = list(counts.values())     
    # pairs = list(counts.items())

    print(dict_values)
    dict_values.sort()
    dict_items_sorted = sorted(dict_items,key=itemgetter(1))
    ## Source-- https://www.geeksforgeeks.org/python/python-sort-list-according-second-element-sublist/
    ## Literaly never heard of this itemgetter poo

    for i in range(3):
        item = dict_items_sorted.pop()[0]
        total = total * int(item)
        ## Multiply total by the highest number and remove it from dict

    return total


def part2(text: str) -> int:
    lines = text.splitlines()

    dict = defaultdict()
    
    ## Constructs our Dictionary
    for x in lines:
        key = str(x)

        if key in dict:
            dict.update({key:dict[key]+1})
        else:
            dict.setdefault(x,1)

    ## print(dict)
    ## Gets our 3 largest numbers and multiplies them
    total = 1

    dict_values: list = list(dict.values())

    dict_items: list = list(dict.items())
    
    # values = list(counts.values())     
    # pairs = list(counts.items())

    print(dict_values)
    dict_values.sort()
    dict_items_sorted = sorted(dict_items,key=itemgetter(1))
    dict_items_sorted.reverse()
    ## Source-- https://www.geeksforgeeks.org/python/python-sort-list-according-second-element-sublist/
    ## Literaly never heard of this itemgetter poo

    for i in range(3):
        item = dict_items_sorted.pop()[0]
        total = total * int(item)
        ## Multiply total by the highest number and remove it from dict

    return total
    
    


def read(name: str) -> str:
    path = DAY_DIR / name
    if not path.exists():
        sys.exit(f"No {name}: save it in {DAY_DIR}")
    return path.read_text().strip()


if __name__ == "__main__":
    if "--sample" in sys.argv:
        sample = read("sample.txt")
        sample2 = read("sample2.txt") if (DAY_DIR / "sample2.txt").exists() else sample
        for label, solve, data, want in [
            ("Part 1", part1, sample, PART1_SAMPLE_ANSWER),
            ("Part 2", part2, sample2, PART2_SAMPLE_ANSWER),
        ]:
            got = solve(data)
            print(f"{label}: {'PASS' if got == want else 'FAIL'}  got {got}, expected {want}")
    else:
        text = read("input.txt")
        print("Part 1:", part1(text))
        print("Part 2:", part2(text))
