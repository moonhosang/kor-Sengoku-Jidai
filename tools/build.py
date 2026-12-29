"""번역문(work/ko_*.json)과 글꼴을 work/payload.bin 하나로 묶는다. 게임 파일은 필요 없다.
이 게임의 엔진은 문자 코드 0~0x51D 만 화면용 글꼴로 만든다(한글 U+AC00~ 은 네모로 나온다).
그래서 번역에 쓰인 한글 음절을 게임이 쓰지 않는 0x100~0x51D 자리에 하나씩 옮기고, 글꼴도 같은 자리에 한글 모양을 넣는다.
글꼴 원본: fonts/NotoSansKR-VF.ttf, fonts/NotoSerifKR-VF.ttf (없으면 Windows 글꼴 폴더에서 찾음)"""
import glob,io,json,os,struct,zlib
from fontTools.ttLib import TTFont
from fontTools.varLib import instancer
from fontTools import subset
R=os.path.dirname(os.path.dirname(os.path.abspath(__file__)));os.chdir(R)
LIMIT=0x51E
T={}
for f in sorted(glob.glob('work/ko_*.json')):T.update(json.load(open(f,encoding='utf-8')))
T['language']='한국어'
used={c for v in T.values() for c in v};han=sorted(c for c in used if '가'<=c<='힣')
keep=set(range(0x20,0x7f))|set(range(0xa0,0x100))|{0x14c,0x14d,0x16a,0x16b} # 영문, 라틴 문자, 원문 일본 이름의 장음
bad=used-set(han)-{chr(c) for c in keep};assert not bad,bad
slots=[c for c in range(0x100,LIMIT) if c not in keep]
print('음절',len(han),'자리',len(slots));assert len(han)<=len(slots),'음절이 너무 많다'
M=dict(zip(han,slots));tr=str.maketrans({k:chr(v) for k,v in M.items()})
def src(n):
    for d in('fonts','C:/Windows/Fonts'):
        if os.path.exists(f'{d}/{n}'):return f'{d}/{n}'
    raise SystemExit('글꼴이 없습니다: '+n)
files={}
for name,vf,w in(('KRSans','NotoSansKR-VF.ttf',500),('KRSerif','NotoSerifKR-VF.ttf',700)):
    t=TTFont(src(vf),recalcTimestamp=False)
    o=subset.Options();o.layout_features=[];o.hinting=False;o.name_IDs=['*']
    s=subset.Subsetter(o);s.populate(unicodes=keep|{ord(c) for c in han});s.subset(t)
    t=instancer.instantiateVariableFont(t,{'wght':w})
    c=t.getBestCmap();assert all(ord(h) in c for h in han)
    new={k:g for k,g in c.items() if k in keep};new.update({M[h]:c[ord(h)] for h in han})
    tb=[x for x in t['cmap'].tables if x.platformID==3 and x.platEncID==1][:1];tb[0].cmap=new;t['cmap'].tables=tb
    u=t['head'].unitsPerEm;a,d=round(u*.95),round(u*.32) # 원래 글꼴(FONT2_ITAL)과 같은 줄 높이
    h=t['hhea'];h.ascent,h.descent,h.lineGap=a,-d,0
    q=t['OS/2'];q.sTypoAscender,q.sTypoDescender,q.sTypoLineGap,q.usWinAscent,q.usWinDescent=a,-d,0,a,d
    b=io.BytesIO();t.save(b);files[f'Core/{name}.ttf']=b.getvalue()
o=io.BytesIO();S=lambda b:o.write(struct.pack('<i',len(b))+b)
o.write(struct.pack('<i',len(files)))
for p in sorted(files):S(p.encode());S(files[p])
o.write(struct.pack('<i',len(T)))
for h in sorted(T):S(h.encode());S(T[h].translate(tr).encode('utf-8'))
z=zlib.compressobj(9,zlib.DEFLATED,-15);d=z.compress(o.getvalue())+z.flush()
open('work/payload.bin','wb').write(d);print('번역',len(T)-1,'payload',len(d))
