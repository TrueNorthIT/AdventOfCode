from setup import puzzleinput

def part1():
    pz=puzzleinput("input.txt")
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
        
            
print(part1())
