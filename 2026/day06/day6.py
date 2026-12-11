from setup import puzzleinput
def part1():
    pz=puzzleinput("input.txt")
    lines=pz.getLineByLine()
    connections = getconnections(lines)
    #removing vertices
    fulldict=connections
    while True:
        outer={}
        inner={}
        if len(fulldict)<=1:
            return fulldict
        for key in fulldict:
            value = fulldict[key]
            if len(value)==4:
                inner[key]=value
            else:
                outer[key]=value
        for outerkey in outer:
            outervalue=outer[outerkey]
            for number in outervalue:
                innerval=inner.get(number,"N")
                if innerval=="N":
                    continue
                if outerkey in innerval:
                    inner[number].remove(outerkey)
        fulldict = inner
def part2():
    pz=puzzleinput("input.txt")
    lines=pz.getLineByLine()
    connections = getconnections(lines)
    paths=[]
    for i in range(1,4):
        path=getpath(connections,[i],0,str(i),[],1000000000)
        print(path)
        paths.append(path)
    print(paths)

def getpath(connections,alreadytouched,distance,start,path,bestdistance):
    touching = connections.get(start,"N")
    if touching =="N":
        return path,distance
    bestpath=[]
    for vertex in touching:
        singlevertexarray=[]
        singlevertexarray.append(vertex)
        if distance>bestdistance:
            return path,distance
        if vertex in alreadytouched:
            continue
        if vertex=="2026":
            return path+singlevertexarray,distance+1

        val = getpath(connections,list(set(singlevertexarray+alreadytouched)),distance+1,vertex,path+singlevertexarray,bestdistance)
        if "2026" in val[0]:
            if val[1]<bestdistance:
                bestdistance=val[1]
                bestpath=val[0]
                print(bestdistance,"best distance")
        if distance>bestdistance:
            return path,distance
    return path,distance,bestpath,bestdistance
    
            
       
        
        
        
def getconnections(lines):        
    connections={}
    #getting all connections
    for line in lines:
        separator=line.split("-")
        vertexid=separator[0]
        edgesstring=separator[1]
        edges = edgesstring.split(",")
        vertexconnections=connections.get(vertexid,"N")
        if vertexconnections == "N":
            connections[vertexid]=list(edges)
        else:
            connections[vertexid]=list(set(vertexconnections+edges))
        for edge in edges:
            edgeconnections=connections.get(edge,"N")
            if edgeconnections == "N":
                singlevertexarray=[]
                singlevertexarray.append(vertexid)
                connections[edge]=singlevertexarray
            else:
                singlevertexarray=[]
                singlevertexarray.append(vertexid)
                togetherset=set(singlevertexarray+edgeconnections)
                concatenated =list(togetherset)
                connections[edge]=concatenated
    return connections
        
        
part2()
