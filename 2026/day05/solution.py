from dataclasses import dataclass
from functools import reduce
from typing import Callable, List
import re


@dataclass
class Command:
    pattern: str
    transformation: Callable[[List[int], int], int]


class CommandParser:
    def __init__(self):
        self._commands: List[Command] = [
            Command("\\[(\\d+)\\]", lambda values, cur_value: int(str(cur_value) + str(values[0]))),
            Command("\\[\\*(\\d+)\\]", lambda values, cur_value: cur_value * values[0]),
            Command("\\[/(\\d+)\\]", lambda values, cur_value: cur_value // values[0]),
            Command("\\[(\\d+)->(\\d+)\\]", lambda values, cur_value: int("".join([x if x != str(values[0]) else str(values[1]) for x in list(str(cur_value))]))),
            Command("\\[oct\\]", lambda _, cur_value: int(oct(cur_value).replace("0o",""))),
            Command("\\[bksp\\]", lambda _, cur_value: int(str(cur_value)[:-1]) if cur_value >= 10 else 0)
        ]

    def parse(self, command_string: str) -> Callable[[int], int]:
        command: Command = list(filter(lambda cmd: re.match(cmd.pattern, command_string) is not None, self._commands))[0]
        matches = re.findall(command.pattern, command_string)

        values = []
        for x in matches:
            if isinstance(x, str) and x.isdecimal():
                values.append(int(x))
            elif isinstance(x, tuple):
                values.extend([int(y) for y in x])

        return lambda num: command.transformation(values, num)


class Microwave:
    def __init__(self):
        self.parser = CommandParser()
        self.cur_value: int = 0

    def execute(self, command_str:str):
        val = self.parser.parse(command_str)(self.cur_value)
        if val < 10000:
            self.cur_value = val

    def execute_all(self, multi_commands:str):
        for cmd in multi_commands.split(" "):
            self.execute(cmd)

    def reset(self):
        self.cur_value = 0


def run(results, microwave, commands):
    microwave.reset()

    for cmd in commands:
        microwave.execute(cmd)

    if microwave.cur_value not in results:
        results.append(microwave.cur_value)


def part1(cmd_list):
    results = []

    m = Microwave()

    for cmd_1 in cmd_list:
        run(results, m, [cmd_1])
        for cmd_2 in cmd_list:
            run(results, m, [cmd_1, cmd_2])
            for cmd_3 in cmd_list:
                run(results, m, [cmd_1, cmd_2, cmd_3])
                

    return reduce(lambda result, cur: result + cur, results)


def part2(cmd_list:List[str]):
    results = []
    valid_cmds = cmd_list.copy()

    microwave = Microwave()

    while len(valid_cmds) > 0:
        new_valid_cmds = []

        for cmd in valid_cmds:
            microwave.reset()

            microwave.execute_all(cmd)

            if microwave.cur_value in results:
                continue

            results.append(microwave.cur_value)

            for cmd_addition in cmd_list:
                new_valid_cmds.append(f"{cmd} {cmd_addition}")

        valid_cmds = new_valid_cmds

    return reduce(lambda result, cur: result + cur, results)


if __name__ == "__main__":

    cmd_list = "[1] [*6] [8] [0->5] [/3] [oct] [bksp] [1->9] [*7]".split(" ")
    cmd_list_ex = "[9] [*9] [/2] [1->9] [oct] [bksp]".split(" ")

    print(part1(cmd_list))

    print(part2(cmd_list))
