def part1():
    seed="qsjdpkmv"
    step=1
    targetstring=1457
    targetlength=16
    stepcode=seed
    while len(stepcode)<(targetstring+targetlength):
        endchars = stepcode[(step-1):(step-1)+step]
        print(endchars,"end")
        endchars=endchars[::-1]
        stepcode = stepcode+endchars
        step+=1
        print(stepcode)
    print(stepcode[targetstring-1:(targetstring+targetlength)-1])
part1()
