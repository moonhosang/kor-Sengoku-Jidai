"""검수: python qa.py [묶음번호...]   work/src/src_NN.tsv 와 work/raw/ko_NN.tsv(번호<TAB>번역) 비교."""
import re,sys,os,glob,collections
P=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TAG=re.compile(r'<img[^>]*>|%[0-9.]*[dsxfci](?![A-Za-z])')
KS={bytes([a,b]).decode('euc-kr') for a in range(0xB0,0xC9) for b in range(0xA1,0xFF)}
import json
F=json.load(open(P+'/work/fix.json',encoding='utf-8'))
ns=[int(a) for a in sys.argv[1:] if a.isdigit()] or range(1,len(glob.glob(P+'/work/src/src_*.tsv'))+1);tot=0
for n in ns:
    S={int(l.split('\t')[0]):l.rstrip('\n').split('\t') for l in open(f'{P}/work/src/src_{n:02}.tsv',encoding='utf-8')}
    K={};E=[]
    for q in sorted(glob.glob(f'{P}/work/raw/ko_{n:02}*.tsv')):
        for i,l in enumerate(open(q,encoding='utf-8-sig'),1):
            l=l.rstrip('\r\n')
            if not l:continue
            a=l.split('\t')
            if len(a)!=2 or not a[0].isdigit():E.append(f'{os.path.basename(q)}:{i} 형식');continue
            if int(a[0]) in K:E.append(f'{a[0]} 중복')
            K[int(a[0])]=a[1]
    for k in K:
        for a,b in F['terms']:K[k]=K[k].replace(a,b)
        K[k]=F['lines'].get(f'{n}:{k}',K[k])
    miss=[k for k in S if k not in K]
    E+=[f'{k} 없는 번호' for k in K if k not in S]
    for k,v in K.items():
        if k not in S:continue
        e=S[k][3]
        if TAG.findall(e)!=TAG.findall(v) and sorted(TAG.findall(e))!=sorted(TAG.findall(v)):E.append(f'{k} 태그 {TAG.findall(e)} / {TAG.findall(v)}')
        if [t for t in TAG.findall(e) if t[0]=='%']!=[t for t in TAG.findall(v) if t[0]=='%']:E.append(f'{k} 변수 순서')
        if '"' in v:E.append(f'{k} 큰따옴표')
        if e.count('~~')!=v.count('~~'):E.append(f'{k} 문단 ~~ {e.count("~~")}/{v.count("~~")}')
        if (e[:1]==' ')!=(v[:1]==' ') or (e[-1:]==' ')!=(v[-1:]==' '):E.append(f'{k} 앞뒤 공백')
        bad={c for c in v if ord(c)>126 and c not in KS}
        if bad:E.append(f'{k} 문자 {"".join(bad)}')
        if '당신' in v:E.append(f'{k} 당신')
        if len(e)>150 and len(v)<len(e)*.28:E.append(f'{k} 너무 짧음(내용 누락?) {len(v)}/{len(e)}')
        if re.search('[A-Za-z]{2}',e) and not re.search('[가-힣]',v) and v==e and len(e)>3:E.append(f'{k} 미번역(영어 그대로) {v[:30]}')
    print(f'[{n}] {len(K)}/{len(S)} 누락 {len(miss)} {miss[:15]} 오류 {len(E)}');print('\n'.join(E[:40]));tot+=len(miss)+len(E)
U=collections.Counter(c for f in glob.glob(P+'/work/raw/ko_*.tsv') for c in open(f,encoding='utf-8-sig').read() if '가'<=c<='힣')
print('쓰인 음절',len(U),'한 번만 쓰인 음절',''.join(c for c in sorted(U) if U[c]==1));sys.exit(tot>0)
