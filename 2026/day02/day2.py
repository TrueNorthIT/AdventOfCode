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



    
    

print(part1())
    
