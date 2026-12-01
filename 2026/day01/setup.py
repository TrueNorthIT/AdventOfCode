class puzzleinput:
    def __init__(self,filename):
        self.filename=filename
        self.file= open(self.filename,"r")

    def getLineByLine(self):
        return self.stripslashn(self.file.readlines())
    def getFullFile(self):
        return self.file.read();
    def getFrid(self):
        lines=self.getLineByLine()
        grid=[]
        linenumber=0
        for line in lines:
            splitline = line.split(" ")
            for part in splitline:
                grid[linenumber].append(part)
            linenumber+=1
        return grid
    
    def stripslashn(self,array):
        newarray=[]
        for item in array:
            newarray.append(item.strip("\n"))
        return newarray
    def converttoint(self,array):
        newarray=[]
        for val in array:
            newarray.append(int(val))
        return newarray
