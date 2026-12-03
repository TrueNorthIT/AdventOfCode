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
    squares = set()
    mapData = [line.strip() for line in f.readlines()]
    print(mapData)
    ## loop through every point in the map 
    for i in range(len(mapData)): 
        for j in range(len(mapData[i])):
            if mapData[i][j] == "#":
                for x in range(i, len(mapData)):
                    for y in range(j, len(mapData[x])):
                        ## check every square left and down
                        if mapData[x][y] == "#" and (x != i or y != j):
                            dx = x - i
                            dy = y - j
                            corner1 = (i - dy, j + dx) if i - dy >= 0 and j + dx < len(mapData[i]) and mapData[i - dy][j + dx] == "#" else None
                            corner2 = (x - dy, y + dx) if x - dy >= 0 and y + dx < len(mapData[x]) and mapData[x - dy][y + dx] == "#" else None
                            # dy and dx being greater than 0 ensures we are not counting the same point as a corner as we only look left and down from the current point
                            if dx >= 0 and dy >= 0:
                                if corner1 and corner2:
                                    print("Square found at:", (i, j), (x, y), corner1, corner2)
                                    tempSet = frozenset(((i, j), (x, y), corner1, corner2))
                                    if tempSet not in squares:
                                        squares.add(tempSet)
                            
print("total squares found", len(squares))