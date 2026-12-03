import sys
from pathlib import Path

DAY_DIR = Path(__file__).parent.parent

# Answers the puzzle text gives for the sample input.
PART1_SAMPLE_ANSWER = 0
PART2_SAMPLE_ANSWER = 0


def part1(text: str) -> int:
    lines = text.splitlines()
    MAX_WIDTH = 141
    MAX_HEIGHT= 141

    tree = '#'
    snow = '.'
    d2_array = []

    for row in lines:
        d2_array.append(list(row))

    ## To traverse a array now, we can simply
    ## d2_array[0][0] ()
    
    total_hash = 0
    ## Find number of #
    for x in range(MAX_HEIGHT):
        for y in range(MAX_WIDTH):

            plot = d2_array[x][y]

            if plot == tree:
                # total_hash+=1
                ##We found a tree, lets find all possible squares for that tree
                ## Smallest Square is +x +y, then +x +y until x or y = 5
                for expance in range(1,MAX_HEIGHT):
                    #No More Squares
                    if expance+x >= MAX_HEIGHT or expance+y >= MAX_HEIGHT:
                        continue

                    topLeft = d2_array[x][y]
                    topRight = d2_array[x+expance][y]
                    bottomLeft = d2_array[x][y+expance]
                    bottomRight = d2_array[x+expance][y+expance]
                    if topLeft == tree and topRight == tree and bottomLeft == tree and bottomRight == tree:
                        #print(topLeft, topRight, bottomLeft, bottomRight)
                        total_hash +=1


    print(total_hash)




    return 0


def part2(text: str) -> int:
    lines = text.splitlines()
    return 0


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
