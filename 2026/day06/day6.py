from setup import puzzleinput
def part1():
    pz=puzzleinput("input.txt")
    lines=pz.getLineByLine()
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
    
    print(connections)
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
    
        
            
        
        
print(part1())
