"""게임의 영어 텍스트에서 중복을 뺀 문장을 work/src/src_NN.tsv (번호, ID, 파일, 원문, 주석) 로 나눈다.
--reuse 폴더: 같은 엔진 게임의 번역(ko_*.json)에 이미 있는 문장은 work/reuse_src.tsv 로 뺀다."""
import os,re,glob,json,hashlib,sys
P=os.path.dirname(os.path.dirname(os.path.abspath(__file__)));G=os.path.dirname(P);N=3
R=re.compile(r'^\s*([A-Za-z0-9_\-]+)\s*,\s*"(.*?)"\s*,?\s*(?://\s*(.*))?')
key=lambda s:hashlib.sha1(s.encode('utf-16-le')).hexdigest()[:16]
K={}
if '--reuse' in sys.argv:
    for f in glob.glob(sys.argv[sys.argv.index('--reuse')+1]+'/ko_*.json'):K.update(json.load(open(f,encoding='utf-8')))
seen=set();A=[];B=[];U=[]
for r in('Data/Text','Campaigns','Multiplayer'):
    for d,ds,fs in os.walk(f'{G}/{r}'):
        ds.sort(key=str.lower)
        for f in sorted(fs,key=str.lower):
            if not re.fullmatch(r'text\d+\.txt',f,re.I):continue
            for l in open(os.path.join(d,f),encoding='utf-16'):
                m=R.match(l)
                if not m or m[2] in seen or not re.search('[A-Za-z]',m[2]):continue
                seen.add(m[2]);rel=os.path.relpath(os.path.join(d,f),G).replace('\\','/').replace('Data/Text/','').replace('Campaigns/','C/').replace('Multiplayer/','M/')
                if key(m[2]) in K:U.append((m[2],K[key(m[2])],m[1]));continue
                (B if f.lower() in('text6.txt','text9.txt') else A).append((m[1],rel,m[2],(m[3] or '').strip()))
os.makedirs(P+'/work/src',exist_ok=True)
open(P+'/work/reuse_src.tsv','w',encoding='utf-8',newline='\n').write(''.join('\t'.join(x)+'\n' for x in U))
rows=A+B;w=lambda r:len(r[2])+14;tot=sum(map(w,rows));c=0;b=[[] for _ in range(N)]
for r in rows:b[min(N-1,c*N//tot)].append(r);c+=w(r)
for i,x in enumerate(b,1):
    open(f'{P}/work/src/src_{i:02}.tsv','w',encoding='utf-8',newline='\n').write(''.join((f'{n}\t'+'\t'.join(r)).rstrip('\t')+'\n' for n,r in enumerate(x,1)))
    print(i,len(x),sum(len(r[2]) for r in x),x[0][:2],x[-1][:2])
print('재사용',len(U))
