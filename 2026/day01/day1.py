import os 
FILENAME = "input.txt"
path = os.path.join(os.path.dirname(os.path.abspath(__file__)),FILENAME)


dict = {}
with open(path,"r") as f:
    for line in f:
        line = line.strip()
        if line in dict:
            dict[line] += 1 
        else:
            dict[line] = 1

sorted_dict = {}
for key in sorted(dict, key=dict.get):
    sorted_dict[key] = dict[key]

most_common = int(list(sorted_dict)[-1]) * int(list(sorted_dict)[-2]) * int(list(sorted_dict)[-3])
print("most common:",most_common)
least_common = int(list(sorted_dict)[1]) * int(list(sorted_dict)[0]) * int(list(sorted_dict)[2])
print("least common:",least_common)