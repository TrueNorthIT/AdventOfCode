from setup import puzzleinput
import sys

def part1():
    pz=puzzleinput("input.txt")
    lines= pz.getLineByLine()
    position = getShovelPosition(["SHOVEL"],lines)
    sys.setrecursionlimit(10000)
    


def getShovelPosition(dependencies,lines):
    dependencypositions=[]
    print(dependencies)
    for dependent in dependencies:
        dependentline=""
        for line in lines:
            subject = line.split("is")[0].strip(" ")
            if dependent == subject:
                dependentline=line
        if "at" in dependentline:
            print("at")
            depcoords = dependentline.split("at")[1].strip(" ")
            print(dependent,"is at",depcoords)
            dependencypositions.append(depcoords)
        if "from" in dependentline:
            print("from")
            offset = dependentline.split("from")[0].split("is")[1].strip(" ")
            newdep = dependentline.split("from")[1].strip(" ")
            newdeparray=[]
            newdeparray.append(newdep)
            print("looping here")
            depcoords = calculatenewcoords(getShovelPosition(newdeparray,lines)[0],offset)
            print(dependent,"is at",depcoords)
            dependencypositions.append(depcoords)
        if "between" in dependentline:
            print("between")
            between= dependentline.split("between")[1].strip(" ")
            bet1= between.split("and")[0].strip(" ")
            bet2=between.split("and")[1].strip(" ")
            bet1array=[]
            bet2array=[]
            bet1array.append(bet1)
            bet2array.append(bet2)
            bet1coords = getShovelPosition(bet1array,lines)[0]
            bet2coords= getShovelPosition(bet2array,lines)[0]
            print(dependent,"is between",bet1,bet2)
            betweencoord = betweencoords(bet1coords,bet2coords)
            print(dependent,"is at",betweencoords)
            dependencypositions.append(betweencoord)
    print("full return",dependencypositions)
    return dependencypositions
        
            
def calculatenewcoords(oldcoords,newcoords):
    old=oldcoords.split(",")
    new=newcoords.split(",")
    combinedx= int(old[0])+int(new[0])
    combinedy = int(old[1])+int(new[1])
    combined = str(combinedx)+","+str(combinedy)
    return combined

def betweencoords(coords1,coords2):
    one=coords1.split(",")
    two=coords2.split(",")
    combinedx = int((int(one[0])+int(two[0]))/2)
    combinedy = int((int(one[1])+int(two[1]))/2)
    combined = str(combinedx)+","+str(combinedy)
    return combined
part1()


            
    
