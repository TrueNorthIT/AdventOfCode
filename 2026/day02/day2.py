import os 
FILENAME = "input.txt"
path = os.path.join(os.path.dirname(os.path.abspath(__file__)),FILENAME)
LIST = ["r","o","y","g","b","v"]
OPTIMISED_LIST = ["r","v","b","g","y","o"]


def rearrangeProgram(input): #part 2 
    dict = {i:input.count(i) for i in input}
    print(dict)
    #logically, optimised list has all red, then violet, then blue, and so on in the order of reversed LIST
    optimised = []
    for color in OPTIMISED_LIST:
        optimised.extend([color] * dict.get(color, 0))
    return optimised

pointer = 0
total = 0
with open(path,"r") as f:
    input = f.readline()
    input = rearrangeProgram(input)
    # we have a letter per input, we need to move over the list by x amount  
    for letter in input:
        listIndex = LIST.index(letter)
        if listIndex > pointer:
            total = total + (listIndex - pointer)
        if listIndex < pointer:
            total = total + (len(LIST) - pointer + listIndex)
        if listIndex == pointer:
            total = total + len(LIST)
        pointer = listIndex
        print(total)
            
    
    
    
    

