from setup import puzzleinput

def part1():
    puzinp=puzzleinput("input.txt")
    inp = puzinp.getFullFile()
    currentposition='r'
    overalldistance=0
    for val in inp:
        if val=="\n":
            continue
        distance=distancetonext(currentposition,val)
        currentposition=val
        overalldistance+=distance
    return overalldistance
    

def distancetonext(currentposition,newposition):
    repeatstring="roygbv"
    firstpositionval=repeatstring.find(currentposition)
    newpositionval=repeatstring.find(newposition)
    modval =(newpositionval-firstpositionval)%6
    if modval==0:
        return 6
    return modval


def part2():
    puzinp=puzzleinput("input.txt")
    inp = puzinp.getFullFile()
    overalldistance=0
    currentposition='r'
    repeatstring="roygbv"
    exclude=[]
    for string in repeatstring:
        newbig= newbiggest(currentposition,exclude)
        exclude.append(newbig[1])
        numberof = inp.count(newbig[1])
        if numberof==0:
            continue
        overalldistance+=newbig[0]+6*(numberof-1)
        currentposition=newbig[1]
    return overalldistance
        
def newbiggest(currentposition,exclude):
    repeatstring="roygbv"
    longestdistance=0
    newposition=''
    for string in repeatstring:
        if string in exclude:
            continue
        distanceto=distancetonext(currentposition,string)
        if distanceto>longestdistance:
            longestdistance=distanceto
            newposition=string
    return longestdistance,newposition
    
    

print(part2())
    
