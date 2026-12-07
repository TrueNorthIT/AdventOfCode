from queue import Queue
import re
from typing import Dict, List, Set, Tuple


type Coordinate = Tuple[int, int]


class VolcanoExplorer:
    def __init__(self):
        self._instruction_queue: Queue = Queue()

        self._positions: Dict[str, Coordinate] = {}
        self._depends_on: Dict[str, Dict[str, Set[str]]] = {}

    def execute(self, instruction_set: List[str])->Coordinate | None:
        for ins in instruction_set:
            self._instruction_queue.put(ins.strip())

        while not self._instruction_queue.empty():
            cur_instruction = self._instruction_queue.get()

            result = self.parse(cur_instruction)

            if result is not None:
                self._positions[result[0]] = result[1]
                self.remove_dependencies(result[0])

        return self._positions["SHOVEL"] if "SHOVEL" in self._positions.keys() else None

    def remove_dependencies(self, key: str):
        if key in self._depends_on.keys():
            self._depends_on.pop(key)

        dependencies_to_remove = []
        for k in self._depends_on:
            for ins in self._depends_on[k]:
                dependencies = self._depends_on[k][ins]
                dependencies.discard(key)
                if len(dependencies) == 0:
                    self._instruction_queue.put(ins)
                    dependencies_to_remove.append(k)
                    break

        for dep in dependencies_to_remove:
            self._depends_on.pop(dep)


    def parse(self, instruction:str) -> Tuple[str, Coordinate] | None:
        simple_assign = re.match("([A-Z]+) is at (\\d+),(\\d+)", instruction)

        if simple_assign is not None:
            grps = simple_assign.groups()
            return grps[0], (int(grps[1]),int(grps[2]))

        relative = re.match("([A-Z]+) is ([\\+|\\-]\\d+),([\\+|\\-]\\d+) from ([A-Z]+)",instruction)

        if relative is not None:
            grps = relative.groups()

            if grps[3] in self._positions.keys():
                other_pos = self._positions[grps[3]]
                new_pos = (other_pos[0] + int(grps[1]), other_pos[1] + int(grps[2]))

                return grps[0], new_pos
            elif grps[0] in self._positions.keys():
                other_pos = self._positions[grps[0]]
                new_pos = (other_pos[0] - int(grps[1]), other_pos[1] - int(grps[2]))

                return grps[3], new_pos
            
            self.add_dependence(grps[0], instruction, set([grps[3]]))
            self.add_dependence(grps[3], instruction, set([grps[0]]))

        between = re.match("([A-Z]+) is between ([A-Z]+) and ([A-Z]+)", instruction)

        if between is not None:
            grps = between.groups()

            if grps[1] in self._positions.keys() and grps[2] in self._positions.keys():
                pos_1 = self._positions[grps[1]]
                pos_2 = self._positions[grps[2]]

                mid_pos = ((pos_1[0] + pos_2[0]) // 2, (pos_1[1] + pos_2[1]) // 2)

                return grps[0], mid_pos
            elif grps[0] in self._positions.keys() and grps[1] in self._positions.keys():
                pos_1 = self._positions[grps[0]]
                pos_2 = self._positions[grps[1]]

                pos_3 = (pos_1[0] * 2 - pos_2[0], pos_1[1] * 2 - pos_2[1]) 

                return grps[2], pos_3
            elif grps[0] in self._positions.keys() and grps[2] in self._positions.keys():
                pos_1 = self._positions[grps[0]]
                pos_2 = self._positions[grps[2]]

                pos_3 = (pos_1[0] * 2 - pos_2[0], pos_1[1] * 2 - pos_2[1]) 

                return grps[1], pos_3

            self.add_dependence(grps[0], instruction, set([grps[1], grps[2]]))
            self.add_dependence(grps[1], instruction, set([grps[0], grps[2]]))
            self.add_dependence(grps[2], instruction, set([grps[0], grps[1]]))

        return None

    def add_dependence(self, x:str, instruction:str, potential_dependencies: Set[str]):
        dependencies = set(filter(lambda x: x not in self._positions.keys(), potential_dependencies))

        if x not in self._depends_on.keys():
            self._depends_on[x] = {}

        self._depends_on[x][instruction] = dependencies

        
def get_puzzle_input(use_example:bool=False) -> List[str]:
    if use_example:
        example = """
            A is at 10606,13707
        B is +17,-161 from A
        C is -91,+60 from D
        E is at 10379,13888
        G is +0,-0 from H
        SHOVEL is between F and C
        F is at 9960,13817
        D is between E and B
        """.strip()
        return [str(x) for x in example.split("\n")]
    else:
        lines = []

        with open("./2026/day07/puzzle", 'r') as input_file:
            lines = input_file.readlines()

        return [x.replace("\n","") for x in lines]
    

if __name__ == "__main__":
    explorer = VolcanoExplorer()

    puzzle = get_puzzle_input(False)

    result = explorer.execute(puzzle)
    print(f"SHOVEL: {result}")

    print(explorer._depends_on["X"])
    print(explorer._depends_on["DTCGGQ"])
    print(explorer._depends_on["JH"])
    print(explorer._depends_on["TJ"])

    