from functools import reduce
import math
from typing import List


def get_barcodes(filename:str="input") -> List[str]:
    with open(f"./2026/day04/{filename}", 'r') as file:
        barcodes = [x.strip() for x in file.readlines()]

    return barcodes


def eq(barcode1:str, barcode2:str) -> bool:
    if len(barcode1) != len(barcode2):
        return False

    for i in range(len(barcode1)):
        b1 = barcode1[i]
        b2 = barcode2[i]

        if b1 == b2 or b1 == "?" or b2 == "?":
            continue

        return False

    return True


def build_instruction(barcode: str, instruction: str) -> str:
    built_instruction = ""
    
    for i in range(len(instruction)):
        if instruction[i] != "?":
            built_instruction += instruction[i]
            continue

        new_char = 'r'

        for n in range(i, len(barcode), len(instruction)):
            if barcode[n] != "?":
                new_char = barcode[n]
                break
            
        built_instruction += new_char

    return built_instruction


def rebuild_barcode(barcode: str, instruction: str) -> str:
    built_instruction = build_instruction(barcode, instruction)

    rebuilt_barcode = built_instruction * int(math.ceil(len(barcode) / len(built_instruction)))
    return rebuilt_barcode[:len(barcode)]


def get_min_instructions(barcodes: List[str]) -> int:
    instructions = []

    for barcode in barcodes:
        instruction = ""

        for colour in barcode:
            instruction += colour

            rebuilt_barcode = rebuild_barcode(barcode, instruction)

            if eq(barcode, rebuilt_barcode):
                break

        instructions.append(build_instruction(barcode, instruction))

    return instructions


min_instructions_example = get_min_instructions(get_barcodes("example"))
min_instructions = get_min_instructions(get_barcodes())

print(min_instructions_example)
print(reduce(lambda result, cur: result + cur, [len(x) for x in min_instructions_example]))

print(reduce(lambda result, cur: result + cur, [len(x) for x in min_instructions]))

min_instructions_pt2 = get_min_instructions(["".join(get_barcodes())])
print (len(min_instructions_pt2[0]))