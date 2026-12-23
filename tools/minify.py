import sys,re
src=open(sys.argv[1]).read().split('\n')
out=[]
def strip(line):
    res=[];i=0;ins=False;ch=False
    while i<len(line):
        c=line[i]
        if ins:
            res.append(c)
            if c=='\\': res.append(line[i+1]); i+=2; continue
            if c=='"': ins=False
        elif ch:
            res.append(c)
            if c=='\\': res.append(line[i+1]); i+=2; continue
            if c=="'": ch=False
        else:
            if line.startswith('//',i): break
            if c=='"': ins=True
            elif c=="'": ch=True
            res.append(c)
        i+=1
    return ''.join(res).strip()
for l in src:
    s=strip(l)
    if s: out.append(s)
hdr=open(sys.argv[2]).read()
open(sys.argv[3],'w').write(hdr+'\n'.join(out)+'\n')
