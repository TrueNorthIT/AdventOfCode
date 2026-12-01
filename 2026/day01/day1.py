from setup import puzzleinput
import math

def part1():
    inpcl=puzzleinput("input.txt")
    inp = inpcl.getLineByLine()

    intarray = inpcl.converttoint(inp)
    mostdict = checkformost(intarray)
    print(mostdict)
    sorteddict = dict(sorted(mostdict.items(), key=lambda item: item[1],reverse=True))
    print(sorteddict)
    mostvals=[]
    iterkeys = iter(sorteddict)
    for key in iterkeys:
        if len(mostvals)==3:
            break
        mostvals.append(key)
    return math.prod(mostvals)
def part2():
    inpcl=puzzleinput("input.txt")
    inp = inpcl.getLineByLine()

    intarray = inpcl.converttoint(inp)
    mostdict = checkformost(intarray)
    print(mostdict)
    sorteddict = dict(sorted(mostdict.items(), key=lambda item: item[1],reverse=False))
    print(sorteddict)
    mostvals=[]
    iterkeys = iter(sorteddict)
    for key in iterkeys:
        if len(mostvals)==3:
            break
        mostvals.append(key)
    return math.prod(mostvals)


def forgotproblem():
    maxnumb= max(intarray)
    biggest=[maxnumb]
    secondbiggest=checkfornextbiggest(biggest,intarray)
    biggest=[maxnumb,secondbiggest]
    thirdbiggest = checkfornextbiggest(biggest,intarray)
    biggest = [maxnumb,secondbiggest,thirdbiggest]
    print(biggest)
    return maxnumb*secondbiggest*thirdbiggest
def checkfornextbiggest(bignumbers,array):
    biggest=0
    for number in array:
        if (number>biggest and number not in bignumbers):
            biggest=number
    return biggest
def checkformost(array):
    mostdict={}
    for number in array:
        returnval = mostdict.get(number)
        try:
            mostdict[number]=int(returnval)+1
        except:
            mostdict[number]=1
    return mostdict
    
        
print(part1())
print(part2())
