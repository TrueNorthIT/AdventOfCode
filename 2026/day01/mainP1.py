file = open("C:/Users/AbbieHeelas/adventofcode/AdventOfCode/2026/day01/input.txt")

input = file.read()
listNums = input.split()
listNums.sort()
listNums = [int(x) for x in listNums]

nums = {}
count = 0
for x in range(len(listNums)-1):

    if listNums[x] in nums:
        nums[listNums[x]]+=1
    else:
        nums[listNums[x]] = 1


sorted = dict(sorted(nums.items(), key=lambda item: item[1]))
final = list(sorted)[-3:]
y = 1
for x in final:
    y = y * x

print(y)