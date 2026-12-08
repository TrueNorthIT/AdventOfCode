from setup import puzzleinput
import math
def part1():
    pz=puzzleinput("test.txt")
    grid = pz.getGrid()
    linenumber=0
    squarenum=0
    for line in grid:
        pointnumber=0
        linestring=line[0]
        for point in linestring:
            if point != "#":
                pointnumber+=1
                continue
            for secondpointer in range(pointnumber+1,len(linestring)):
                if linestring[secondpointer]=='#':
                    squareval=checksquare(pointnumber,secondpointer,linenumber,grid)
                    squarenum+=squareval
            pointnumber+=1

        linenumber+=1
    return squarenum

def part2():
    straightsquares = part1()
    pz=puzzleinput("test.txt")
    grid = pz.getGrid()
    squarenum=0
    gradientarray=[]
    gridlength = len(grid)
    for tilt in range(1,len(grid)):
        print(tilt,"tilt")
        linenumber=0
        for line in grid:
            pointnumber=0
            linestring=line[0]
            for point in linestring:
                if point != "#":
                    pointnumber+=1
                    continue
                secondpointercounter=1
                for secondpointer in range(pointnumber+1,len(linestring)):
                    tiltedlevel=secondpointercounter+pointnumber/tilt
                    if tilt==3:
                        print(pointnumber/tilt)
                        print(secondpointercounter)
                        print(tiltedlevel)
                    if tiltedlevel!=int(tiltedlevel):
                        secondpointercounter+=1
                        if tilt==3:
                            print(pointnumber)
                            print(linenumber)
                            print(secondpointer)
                            print(tiltedlevel)
                            print("\n")
                        continue
                    if(tiltedlevel>gridlength):
                        secondpointercounter+=1
                        if tilt==3:
                            print(pointnumber)
                            print(linenumber)
                            print(secondpointer)
                            print(tiltedlevel)
                            print("\n")
                        continue
                    tiltedlevel=int(tiltedlevel)
                    if grid[tiltedlevel][0][secondpointer]=='#':
                        squareval=checktiltedsquare(pointnumber,tiltedlevel,linenumber,secondpointer,grid,tilt)
                        squarenum+=squareval
                    secondpointercounter+=1
                secondpointercounter=1
                for secondpointer in range(pointnumber+1,len(linestring)):
                    tiltedlevel=secondpointercounter-pointnumber/tilt
                    if tiltedlevel!=int(tiltedlevel):
                        secondpointercounter+=1                     
                        continue
                    if(tiltedlevel>gridlength or tiltedlevel<0):
                        secondpointercounter+=1
                        continue
                    tiltedlevel=int(tiltedlevel)
                    if grid[tiltedlevel][0][secondpointer]=='#':
                        squareval=checktiltedsquare(pointnumber,tiltedlevel,linenumber,secondpointer,grid,tilt)
                        squarenum+=squareval
                    secondpointercounter+=1
                pointnumber+=1
            linenumber+=1
    return squarenum+straightsquares
                
def checktiltedsquare(x1,y2,x2,y1,grid,tilt):
    squarewidth=y1-x1
    squarelength=y2-x2
    gridlength = len(grid)
    gridwidth = len(grid[0][0])

    print("checking")
    z1=x1-squarelength
    z2=x2+squarewidth
    a1=y1-squarelength
    a2=y2+squarewidth
    points=[[x1,x2],[y1,y2],[z1,z2],[a1,a2]]
    print(points)
    if(isinbounds(points,gridlength,gridwidth)==False):
        return 0
    print(points)
    for point in points:
        if grid[point[1]][0][point[0]]=='#':
            continue
        else:
            print(point)
            print(grid)
            return 0
    print("done")
    return 1

def isinbounds(points,gridlength,gridwidth):
    for point in points:
        if point[0]<gridwidth and point[1]<gridlength:
            continue
        else:
            return False
    return True

    

def checksquare(firstcorner,secondcorner,linenumber,grid):
    squaresize = secondcorner-firstcorner
    gridlength = len(grid)
    gridwidth = len(grid[0][0])
    if (squaresize+linenumber)>=gridlength:
        return 0
    if secondcorner>gridwidth:
        return 0

    if grid[squaresize+linenumber][0][firstcorner]=='#' and grid[squaresize+linenumber][0][secondcorner]=='#' and grid[linenumber][0][firstcorner]=='#' and grid[linenumber][0][secondcorner]=='#':
        return 1


    return 0
        
            
print(part2())
