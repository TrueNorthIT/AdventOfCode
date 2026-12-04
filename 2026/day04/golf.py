b=open("input.txt").read().split()
f=lambda b:next(s for s in range(1,len(b)+1)if all(len(set(b[i::s])-{"?"})<2 for i in range(s)))
print(sum(map(f,b)),f("".join(b)))