from setup import puzzleinput
import math
def part1():
    start=0
    inputarray=["div3","*9","9","*7","bskp","oct","0->3","1->9","7"]
    numbers=newsetget(0,start)
    print(sorted(numbers))
    return sum(numbers)
def part2():
    start=0
    inputarray=["div3","*9","9","*7","bskp","oct","0->3","1->9","7"]
    overallset=set([])
    numbers=newsetgetpart2(start,inputarray)
    while True:
        newernumbers=set([])
        if len(numbers.difference(overallset))==0:
            break
        diffnumbers=numbers.difference(overallset)
        overallset=overallset.union(numbers)
        numbers=diffnumbers
        for number in numbers:
            getnumbers=newsetgetpart2(number,inputarray)
            newernumbers=newernumbers.union(getnumbers)
        numbers=newernumbers
        print(len(overallset))
    return sum(overallset)
        


def newsetget(depth,number):
    inputarray=["div3","*9","9","*7","bskp","oct","0->3","1->9","7"]
    if depth==3:
        return set([])
    newset=set([])
    print(number)
    for i in inputarray:
        if "div" in i:
            newnum=divides(int(i[3]),number)
        elif "*" in i:
            newnum=multiply(int(i[1]),number)
        elif "bskp" in i:
            newnum=bskp(number)
        elif "oct" in i:
            newnum =octal(number)
        elif "->" in i:
            newnum = replace(int(i[0]),int(i[3]),number)
        else:
            newnum = appending(int(i),number)
        newset.add(newnum)   
    print(newset)
    newerset=newset
    for val in newset:
        furtherset = newsetget(depth+1,val)
        newerset = newerset.union(furtherset)
        
    return newerset
def newsetgetpart2(number,inputarray):
    newset=set([])
    for i in inputarray:
        if "div" in i:
            newnum=divides(int(i[3]),number)
        elif "*" in i:
            newnum=multiply(int(i[1]),number)
        elif "bskp" in i:
            newnum=bskp(number)
        elif "oct" in i:
            newnum =octal(number)
        elif "->" in i:
            newnum = replace(int(i[0]),int(i[3]),number)
        else:
            newnum = appending(int(i),number)
        if newnum<=9999:
            newset.add(newnum)
    return newset
    


def multiply(operationnumber,startnumber):
    return operationnumber*startnumber

def appending(operationnumber,startnumber):
    if startnumber==0:
        return operationnumber
    else:
        return int(str(startnumber)+str(operationnumber))

def divides(operationnumber,startnumber):
    return math.floor(startnumber/operationnumber)

def replace(operationnumber,replacenumber,startnumber):
    stringstart=str(startnumber)
    newnumber=stringstart.replace(str(operationnumber),str(replacenumber))
    return  int(newnumber)

def octal(startnumber):
    octrep=0
    numberleft=startnumber
    while True:
        if numberleft<=0:
            break
        vals=biggerthan(0,numberleft)
        power=vals-1
        numberleft=numberleft-math.pow(8,power)
        octrep=octrep+math.pow(10,power)
    return int(octrep)
        
    
def biggerthan(power,val):
    if val>(8**power)-1:
        return biggerthan(power+1,val)
    return power

def bskp(startingval):
    stringstartval=str(startingval)
    length=len(stringstartval)
    if length==1:
        return 0
    else:
        return int(stringstartval[0:length-1])

print(part2())
