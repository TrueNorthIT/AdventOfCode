from dataclasses import dataclass
from typing import List, Optional


def waypoint_traversal(waypoints:str, command: str) -> int:
    distance = 0
    cur_pos = 0

    for cur_cmd in command:
        cur_pos += 1
        distance += 1

        while waypoints[cur_pos] != cur_cmd:
            distance += 1
            cur_pos += 1

    return distance


base_waypoints = "roygbv"

@dataclass
class BinaryTree:
    root: Optional[BinaryNode] = None

@dataclass
class BinaryNode:
    value: any
    left_node: Optional[BinaryNode] = None
    right_node: Optional[BinaryNode] = None


def get_max_distance(waypoints:str, command:str) -> int:
    orderings = {base_waypoints[x]:x for x in range(len(base_waypoints))}
    print(orderings)

    binary_tree = BinaryTree()

    def insert_value(node: BinaryNode, value:str):
        value_ordering = orderings[value]
        node_ordering = orderings[node.value]

        if value_ordering <= node_ordering:
            if node.left_node is None:
                node.left_node = BinaryNode(value)
            else:
                insert_value(node.left_node, value)
        else:
            if node.right_node is None:
                node.right_node = BinaryNode(value)
            else:
                insert_value(node.right_node, value)

    for cur_cmd in command:
        if binary_tree.root is None:
            binary_tree.root = BinaryNode(cur_cmd)
            continue
        insert_value(binary_tree.root, cur_cmd)

    def traverse_tree(node: BinaryNode) -> List[str]:
        traversal = []

        if node.right_node is not None:
            traversal.extend(traverse_tree(node.right_node))

        traversal.append(node.value)

        if node.left_node is not None:
            traversal.extend(traverse_tree(node.left_node))
        return traversal

    tree_to_list = traverse_tree(binary_tree.root)

    # First command needs to be lowest for max dist
    # All instances of this command need to be brought to front
    lowest_cmd = tree_to_list[-1]
    lowest_cmd_count = tree_to_list.count(lowest_cmd)
    for _ in range(lowest_cmd_count):
        tree_to_list.insert(0, tree_to_list[-1])
    tree_to_list = tree_to_list[:-lowest_cmd_count]

    new_cmd = "".join(tree_to_list)

    print(new_cmd)

    return waypoint_traversal(waypoints, new_cmd)

command = "bgoorobbooorrborgovoroggvvgvrrorbgrrrrrbgbbgovbgrrgrrrrovgbrrorrgbrrbvbogvrorggbbbvbogrggvrogbbgrrvrgbggrbbvrbggbbrbgrvrvbbrbrrvvrbbbrvbrvgrgrrvgbgggrvgorrvorgrorgobgrrbrvbgvvobgorrrbrggbgogvrrbgrogvgvbbrorggrbogbvvrrrvvrbbrgrbrgobvgroggoorvororvbgbgbbobgvbrgbrrvovrrogvvrgrgrborvbrvbgrbggvobrbggvgvvrvgrrrvgvrrrgvgvrggrobvbrororvvbgbbbrrgrrrbgrrrborobrvbrrovrbrgrrborbggvvrrbvrorgobggorgrrvrgvvgoggbggbgobbvrrrbvggvrboborbgoooovbobrrrorgbovogogvvrrvvvrbbgvvvgvrvvgogbggrvrrooovoogvggrvorrbvrvgrrrgbrggrrrrbgovbgvrvvgbbrorbbrbgrggvgrvbvvbrbvrbbrgrgbrbrvvgovvbvvgbgrbrggvrrvrborvgrgggrbgvgvbboborgrogvrvrgooovbovrgvggvrrbbborbrvgbbvbrrbbrbgrbrvbgorgbbovggoggbrovgvbrvvvggrrbbrbrgvgvvobrbgrgrrgbvboorbbobbrvvvrrgrrrrogvvrvvvrvobbogrvboorbrbggvovbbbobbbrrgvvrvbobgorrrorrvrovbggroorrgbrbggggvrbrgvorrogvrbrrrvrvgbvvovgvgrgvrgvrrboobrggvgvroovrobvgbbgrgggrrrbrvrovvbgrgvogvvggvvrrvorvvgrgbvogrgrrvgbrvrrgorgorobrrgbvrgvvvrgvrvvrrrvoobo"

waypoints = base_waypoints * len(command)

# Part 1
print(waypoint_traversal(waypoints, command))

# Part 2
print(get_max_distance(waypoints, command))

