from collections import deque
import math


def find_chr(seed: str, pos: int) -> str:
    k = int(math.floor((1 + math.sqrt(1 - 8 * (len(seed) - pos))) / 2))
    ord = int(pos - len(seed) - (k * (k - 1) / 2))

    new_pos = (k - 1) * 2 - ord

    if new_pos < len(seed):
        return seed[new_pos]
    else:
        return find_chr(seed, new_pos)


def find_str(seed:str, start_pos, length):
    password = ""

    for i in range(length):
        password += find_chr(seed, start_pos + i - 1)

    return password

start = 1510 
start += 100000000000000
length = 16

password = find_str("hwsvcdtg", start, length)

print(password)
