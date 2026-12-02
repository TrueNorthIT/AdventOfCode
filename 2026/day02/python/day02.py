import sys
from pathlib import Path

DAY_DIR = Path(__file__).parent.parent

# Answers the puzzle text gives for the sample input.
PART1_SAMPLE_ANSWER = 0
PART2_SAMPLE_ANSWER = 0


def part1(text: str) -> int:
    lines = text.splitlines()
    #We want the relative distance, given we are at x distance to y
    ## roygbv
    ##in = [0    1   2   3   4   5]
    path = ['r','o','y','g','b','v']
    inverse_path = path[::-1]
    # print(path, inverse_path)
    tda = {}
    ## r[0],[0] = 5
    ## r[0],[1] = 1
    ## r[0],[2] = 2

    ## o[1],[0] = 4
    ## o[1],[1] = 5
    ##            1
    
    ## {r : { r:5, o:1, y: } 
    ##  o : { r:4, o:5    }  }
    ##for every letter
    full_array = {}
    for x in path:
        inx = path.index(x)
        #get the array reoredered
        reordered = path[inx:] + path[:inx]
        reordered_2 = reordered[1:] + reordered[:1]
        dict_ = {}

        for y in reordered_2:
            distance_ = reordered_2.index(y)+1
            distance = {y:distance_}
            dict_.update(distance)

        # print(dict_)
        full_array.update({x:dict_})
    print(full_array)

    #Given our full array we now just need to calculate and add all the numbers

    print(lines)
    print(lines[0])
    lines2 = list(lines[0])
    length_l = len(lines2)
    total = 0
    for x in range(length_l-1):
        current = lines2[x]
        future = lines2[x+1]
        val = full_array[current][future]
        print(val)
        total += val

    print("Total: "+ str(total))




        
        



        # print(reordered)
        # print("--")
        # print(reordered_2)

        





    # for x in path:
    #     tda[x:[]]
    #     xpath = {}
    #     for y in path:

    #         value = 0
    #         if x == y:
    #             value = 5
    #         if y 

    #         xpath.update({x:})
    # return 0


def part2(text: str) -> int:
    lines = text.splitlines()

    ##Given a program rearrange it so that the distance from it is the LARGEST path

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
