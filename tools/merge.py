"""work/raw 의 번역을 용어 통일(fix.json) 후 work/ko_NN.json {원문 SHA-1 앞 16자리: 번역} 으로 저장. 영어 원문은 저장하지 않는다."""
import glob,hashlib,json,os
R=os.path.dirname(os.path.dirname(os.path.abspath(__file__)));os.chdir(R)
F=json.load(open('work/fix.json',encoding='utf-8'))
key=lambda s:hashlib.sha1(s.encode('utf-16-le')).hexdigest()[:16]
seen=set();tot=0
def fix(v):
    for a,b in F['terms']:v=v.replace(a,b)
    return v
def save(n,rows):
    global tot
    o={}
    for e,k in rows:
        h=key(e)
        if h in seen:continue
        seen.add(h);o[h]=k
    tot+=len(o)
    open(f'work/ko_{n:02}.json','w',encoding='utf-8',newline='\n').write(json.dumps(o,ensure_ascii=False,indent=0)+'\n')
# 같은 엔진 게임(Field of Glory II)의 한국어 패치에서 가져온 번역 + 이 게임에 맞게 고친 것(reuse_fix.tsv)
X=dict(l.rstrip('\n').split('\t') for l in open('work/raw/reuse_fix.tsv',encoding='utf-8-sig') if l.strip()) if os.path.exists('work/raw/reuse_fix.tsv') else {}
B=[l.rstrip('\n').split('\t')[:2] for l in open('work/reuse_src.tsv',encoding='utf-8')];assert set(X)<={e for e,_ in B},set(X)-{e for e,_ in B}
save(0,[(e,X.get(e,fix(k))) for e,k in B])
for n in range(1,len(glob.glob('work/src/src_*.tsv'))+1):
    S={a[0]:a[3] for a in(l.rstrip('\n').split('\t') for l in open(f'work/src/src_{n:02}.tsv',encoding='utf-8'))};K={}
    for f in sorted(glob.glob(f'work/raw/ko_{n:02}*.tsv')):
        for l in open(f,encoding='utf-8-sig'):
            a=l.rstrip('\r\n').split('\t')
            if len(a)==2:K[a[0]]=a[1]
    for i in K:K[i]=F['lines'].get(f'{n}:{i}',fix(K[i]))
    assert set(K)==set(S)
    save(n,[(S[i],K[i]) for i in S])
print('번역',tot)
