import os 
FILENAME = "input.txt"
path = os.path.join(os.path.dirname(os.path.abspath(__file__)),FILENAME)

### logic:
### a square is made of four even sides, to check if any point in the map makes a sqaure
### 1. find a point in the map, loop through every point (doesn't need to be efficient)
### 2. assume any point can be the top-left corner of the square
### 3. check if there exists a point to the right and a point below at equal distance to form the other corners of the square
### 4. check diagonal to ensure a fourth corner exists
### 5. if all four corners exist, a square is formed at that point
### 6. repeat for all points in the map to find all possible squares


### part 2 logic: 
### compare every possible 2 pair of points
### work out distance between the two points in terms of x and y 
### move x and y around a point to check if the other two corners of the square exist




with open(path,"r") as f: 
    squares = 0
    mapData = [line.strip() for line in f.readlines()]
    print(mapData)
    ## loop through every point in the map 
    for i in range(len(mapData)): 
        for j in range(len(mapData[i])):
            if mapData[i][j] == "#": #mapdata[i][j] is the top left corner of the square
                lengthUntilEndi = len(mapData) - i
                lengthUntilEndj = len(mapData[i]) - j
                if lengthUntilEndi > lengthUntilEndj:
                    lengthtoCheck = lengthUntilEndj
                else:
                    lengthtoCheck = lengthUntilEndi
                #loop through possible square sizes
                for size in range(1, lengthtoCheck):
                    
                    
                    if mapData[i][j+size] == "#" and mapData[i+size][j] == "#" and mapData[i+size][j+size] == "#":
                        print("Square found at", i, j, "with size", size)
                        squares += 1
print("total squares found", squares)