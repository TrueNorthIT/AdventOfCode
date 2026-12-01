def part1(filename: str) -> int:
    counts = dict()
    for line in open(filename, 'r'):
        line = line.rstrip()
        if line and line != '\n':
            counts[line] = counts[line] + 1 if line in counts else 1

    most_pop = [count_item.key for idx, count_item in enumerate(sorted((CountItem(counts[x], int(x)) for x in counts.keys()), reverse=True)) if idx < 3]
    return most_pop[0] * most_pop[1] * most_pop[2]

def part2(filename: str) -> int:
    counts = dict()
    for line in open(filename, 'r'):
        line = line.rstrip()
        if line and line != '\n':
            counts[line] = counts[line] + 1 if line in counts else 1

    most_pop = [count_item.key for idx, count_item in enumerate(sorted((CountItem(counts[x], int(x)) for x in counts.keys()), reverse=False)) if idx < 3]
    return most_pop[0] * most_pop[1] * most_pop[2]

class CountItem:
    def __init__(self, count: int, key: int):
        self.count = count
        self.key = key

    def __gt__(self, other: CountItem):
        return self.count > other.count

    def __eq__(self, value: CountItem):
        return self.count == value.count

print(part1('input.txt'))
