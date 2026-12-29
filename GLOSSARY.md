# Sengoku Jidai 한글화 용어집 / 규칙 (모든 번역의 기준)

## 문체
- 동아시아 전쟁사 책을 읽는 듯 자연스러운 한국어. 직역투/번역투 금지. 기계 번역이나 스크립트 치환 금지, 문장마다 직접 번역.
- 설명, 도움말, 시나리오 해설, 역사 서술: 합니다체. 메뉴, 버튼, 제목, 능력치, 부대 이름: 명사형(마침표 없음). 확인 질문: "~하시겠습니까?"
- 같은 엔진의 Field of Glory II 한국어 패치와 말투, 용어를 맞춘다.
- 부하가 지휘관에게 말하는 대사(my lord 등): "장군님, ~합니다!"
- "당신"은 쓰지 말고 생략하거나 "아군", "플레이어".
- 화면 폭이 좁으니 메뉴/버튼/부대명은 원문보다 길지 않게.

## 기술 규칙 (어기면 게임이 깨짐)
- %d %s %1 같은 변수, <...> 태그(예: <img = left_mouse.dds>)는 글자 그대로, 같은 개수. 변수(%d, %s) 순서도 바꾸지 말 것. 단순한 % 기호(50%)는 그대로 둔다.
- "<img = left_mouse.dds>ing on X" 는 "X에서 <img = left_mouse.dds> 클릭" 처럼.
- `~` 는 줄바꿈. `~~`(문단)는 유지. 한 문장 중간을 끊는 `~`는 한국어 길이에 맞게 자연스러운 띄어쓰기 자리로 옮긴다. 목록 앞의 `~`는 유지.
- 원문 앞뒤 공백 유지. 큰따옴표(")와 탭, 줄바꿈 금지. 인용은 작은따옴표(').
- 특수문자는 ASCII와 "..." 만. 가운뎃점, 「」, 전각 기호, 화살표, 한자 금지. 악센트 라틴 문자(ō, ū 등)도 금지.
- **글자 수 제한**: 이 게임은 한글을 모두 합쳐 약 1,050가지 음절만 표시할 수 있다. 흔한 음절을 쓰고 드문 음절(뺐, 훑, 쫓, 굶, 흩, 몫 등)이 드는 낱말은 흔한 말로 바꿔 쓴다(쫓다 -> 추격하다).
- 조각 문장: 게임이 "부대명 + 조각 + 부대명"처럼 이어 붙인다. usage 주석을 보고 이어 붙였을 때 뜻이 통하게 번역한다. 부대명 뒤에 바로 오는 조각은 조사를 피해 "- 근접전 패배, 상대:" 처럼 어떤 이름과도 맞게 쓴다.

## 이름 (전부 한글로 옮긴다. 영어를 남기지 않는다)
- 일본: 외래어 표기법. 장음(ō, ū, ou)은 적지 않는다. 어두의 k/t/ch는 ㄱ/ㄷ/지, 어중은 ㅋ/ㅌ/치. 도요토미 히데요시, 도쿠가와 이에야스, 오다 노부나가, 다케다 신겐, 다케다 가쓰요리, 우에스기 겐신, 이마가와 요시모토, 아사쿠라, 아자이(Asai), 아카이, 아오이, 호조, 잇코잇키, 이시다 미쓰나리, 아케치 미쓰히데, 가토 기요마사, 고니시 유키나가, 구로다 나가마사, 고바야카와 다카카게, 우키타 히데이에, 아시카가 요시아키, 마쓰다이라 모토야스, 미나모토 요리토모, 다이라 기요모리, 후지와라, 고시라카와 법황, 안토쿠 천황, 모치히토왕, 오케하자마, 아네가와, 미카타가하라, 나가시노, 야마자키, 세키가하라, 오사카, 교토, 우지, 단노우라. "Minamoto no"는 "미나모토노". 막부, 쇼군, 천황, 다이묘, 호겐의 난, 헤이지의 난, 겐페이 전쟁, 겐코의 난, 덴카후부.
- 한국: 실제 이름과 역사 용어. Joseon/Korea 조선(고려 시기는 고려), Hanyang/Seoul 한양, Imjin War 임진왜란, Byeongja Horan 병자호란, King Seonjo 선조, Shin Rip 신립, Yi Il 이일, Yi Sun-shin 이순신, Kwon Yul 권율, Kim Shi-min 김시민, Kwak Jae-u 곽재우, Chungju 충주(탄금대), Sangju 상주, Busan 부산(진), Dongnae 동래, Pyeongyang 평양, Byeokjegwan 벽제관, Haengju 행주, Jinju 진주, Chiksan 직산, Ulsan 울산, Sacheon 사천, Kaesong 개성, Hamheung 함흥, Uiju 의주, Chilsong/Potong Gates 칠성문/보통문, Righteous Army 의병.
- 중국과 만주(근대 이전): 우리 한자음. 명, 청, 원, 북경, 남경, 산해관, 이여송(Li Rusong), 마귀(Ma Gui), 양원(Yang Yuan), 조승훈(Zu Chengxun), 오삼계(Wu Sangui), 경정충(Geng Jimao/Jingzhong은 원문의 인물에 맞게: Geng Jimao 경계무), 상가희, 이자성, 장헌충, 원숭환, 조대수(Zu Dashou), 홍승주, 정성공(Koxinga), 정씨 왕조(Zheng), 강희제, 숭정제, 삼번(의 난), 누르하치, 홍타이지, 도르곤, 도도, 만주, 여진, 팔기, 녹영, 준가르, 갈단, 왜구(Wokou). 인명 조각(Bangrong 등)도 한자음으로(방영). 확실하지 않으면 가장 흔한 한자음.
- 몽골, 만주, 티베트 인명은 소리대로(갈단, 오이라트, 텐진, 소남, 롭상).
- 성과 이름 조각(IDS_GIVENNAMEA + IDS_GIVENNAMEB)은 게임이 이어 붙여 일본 이름이 된다(Haru + hide -> 하루히데). A는 어두 표기(Tada 다다, Katsu 가쓰, Kiyo 기요, Chika 지카), B는 어중 표기(tada 타다, katsu 카쓰, kiyo 키요, chika 치카)로 쓴다. 한국 이름의 붙임표는 뺀다(Bok-nam 복남).
- 지명 목록(IDS_PROVINCE_NAME)도 한글. 지어낸 일본식 지명은 소리대로(Midorihara 미도리하라).
- 게임/확장팩 제목: 본문 속 게임 이름 Sengoku Jidai는 영어 그대로, 시대 이름이면 "전국시대". 캠페인 이름은 번역: Tenka Fubu 천하포무, Mandate of Heaven 천명, Imjin War 임진왜란, Ming Crisis 명의 위기, Northern Border Crisis 북방의 위기, Shattered Throne 부서진 옥좌, Three Feudatories 삼번의 난, Dzungar 준가르, Genko 겐코, Gempei 겐페이. Slitherine 등 회사명, 파일명, 키 이름(CTRL, SPACE)은 영어.
- 연도: "Oda 1591-1599" -> "오다 1591-1599년". "Akai Before 1560" -> "아카이 1560년 이전". "1604 Onwards" -> "1604년 이후". Spring 1592 -> 1592년 봄.

## 부대 이름
- 일본: Samurai 사무라이 / Ashigaru 아시가루 / Yumi 유미 / Yari 야리 / Naginata 나기나타 / Teppō 뎃포 / Hatamoto 하타모토 / Rōnin 로닌 / Sōhei 승병 / Ikkō-Ikki Warriors 잇코잇키 전사 / Honjin 본진(혼진) / Taihō 대포(大砲의 뜻) / Mounted 기마
- 중국(병종은 한자음): Bubing 보병 / Kuijia 갑주 / Kuijia Qibing 갑주 기병 / Qibing 기병 / Nubing 노병(弩兵, 설명문은 쇠뇌) / Gongbing 궁병 / Chongbing 총병 / Shouchongbing 수총병 / (Shouchong) (수총) / Yuanyang Zhen 원앙진 / Qiang 창 / Dao 도 / Gong 활 / Niao Chong 조총 / Hu Dun Pao 호준포 / Huojian Che 화전차 / Da Jiang Jun Pao 대장군포 / Wudi Da Jiang Jun Pao 무적대장군포 / Fu Lang Ji 불랑기포 / Hong Yi Pao 홍이포 / Tieren 철인군 / Tengpaibing 등패병 / RG(연대포) -> 연대포
- 한국: Jang-gab Gibyeong 장갑 기병 / Gibyeong 기병 / Bobyeong 보병 / Gungbyeong 궁병 / Chongbyeong 총병 / Uibyeong 의병 / Sungbyeong 승병 / Hwangja, Jija, Cheonja Chongtong 황자, 지자, 천자총통 / Hwacha 화차
- 기타: Bannermen 팔기병 / Armoured Bannermen 갑주 팔기병 / Green Standard 녹영 / Garrison 수비대 / Tribal Warriors 부족 전사 / Tribesmen 부족민 / Limbers 견인마(포차) / Commanded Shot 분견 총병 / Determined Horse 결사 기병 / Cavaliers 왕당 기병 / Gendarmes 장다름 / Koxinga 정성공군
- 이름의 Light/Heavy/Early/Later: 경/중(뒤 낱말이 외래어면 "경장", "중장")/초기/후기. 예: Heavy Yari Samurai 중장 야리 사무라이, Early Teppō Ashigaru 초기 뎃포 아시가루.

## 용어 (이 게임에서 더 쓰는 것)
arquebus 아퀘버스 / matchlock 화승총 / musket 머스킷 / carbine 카빈 / pistol 권총 / handgun 수총 / bayonet 총검 / regimental guns 연대포 / limber, unlimber 견인 상태로, 방열 / squadron, battery 등은 문맥대로 / division 사단이 아닌 "지휘대" / duel 결투, duelling skill 결투 기량 / superior warriors 우수한 전사 / common foot soldiers 일반 보병 / bodyguards 호위대 / province 영지(중국, 몽골 무대는 지방) / clan 가문 / warlord 군벌 / Righteous 의로운 / attrition 소모 / Pot Luck 무작위 지형 / ukiyo-e tiles 우키요에 타일 / castle 성 / siege 공성 / recruit 모집 / Loyalty 충성도 / Supply 보급 / raid 습격 / muster 소집

## 용어
unit 부대 / army 군대(군) / side 진영 / battle group 전투단 / general 장군 / C-in-C 총사령관 / sub-general 부장 / ally general 동맹군 장군 / command (지휘받는 무리) 지휘대 / command range 지휘 범위 / line of command 지휘 계통 / troops 병력 / men 병사 / scout 정찰 / camp 진영지 / baggage 보급대
infantry, foot 보병 / heavy foot 중보병 / medium foot 중형 보병 / light foot 경보병 / warband 워밴드 / mob 폭도 / mounted 기마 / cavalry 기병 / light horse 경기병 / camelry 낙타병 / cataphracts 카타프락트 / knights 기사 / elephants 코끼리 / heavy chariots 중전차 / light chariots 경전차 / scythed chariots 낫전차 / artillery 포병 / battle wagon 전투 마차
bow 활 / bowmen, archers 궁병 / massed archers 밀집 궁병 / horse archers 궁기병 / crossbow 석궁 / sling, slingers 투석병 / javelins 투창 / javelinmen 투창병 / light spear 경창 / spearmen 창병 / offensive spearmen 공격 창병 / defensive spearmen 방어 창병 / pike 장창 / pikemen 장창병 / swordsmen 검병 / impact foot 돌격 보병 / determined foot 결사 보병 / lancers 창기병 / heavy weapon 중병기 / hoplites 호플리테스 / phalanx 팔랑크스 / legionaries 군단병 / legion 군단 / auxilia 아욱실리아 / veteran 고참 / levies 징집병 / raw 신병 / guard 근위대 / dismounted 하마 / undrilled 미훈련 / drilled 훈련된 / manoeuvrable 기동성
quality 질: Elite 정예 / Highly Superior 최우수 / Superior 우수 / Above Average 평균 이상 / Average 평균 / Below Average 평균 이하 / Poor 열등 / Raw 신병 / Very Poor 최하
armour 방호: Fully Armoured 완전 중장갑 / Heavily Armoured 중장갑 / Well Armoured 우수 장갑 / Armoured 장갑 / Some Armour 부분 장갑 / Protected 방호 / Lightly Protected 경방호 / Unprotected 무방호
cohesion 응집력 / cohesion test 응집력 판정 / Steady 견고 / Disrupted 동요 / Fragmented 와해 / Routed, Broken 패주 / Routing 패주 중 / Autobreak 자동 붕괴 / rally 재집결 / bolster 사기 진작 / drop cohesion 응집력 하락 / disorder (지형) 혼란: Slightly 약간 / Moderately 중간 / Severely 심한 / morale 사기 / modifier 보정
charge 돌격 / impact 충돌 / melee 백병전 / close combat 근접전 / shooting 사격 / evade 회피 / pursue 추격 / fall back 후퇴 / push back 밀어내기 / flank 측면 / flank attack 측면 공격 / flank march 측면 우회 / rear 후방 / facing 방향 / turn (돌기) 회전 / Turn (차례) 턴 / ZOC, Zone of Control 통제 구역(ZOC) / POA (그대로) / overlap 겹침 / threatened flank 위협받는 측면 / Action Points (AP) 행동력(AP) / square 칸 / form square 방진 형성 / deep formation 종심 대형 / support 지원 / ambush 매복 / reinforcements 증원군 / casualties 사상자 / losses 손실 / rout 패주시키다 / undo 되돌리기 / end turn 턴 종료 / deployment 배치 / line of sight 시야
terrain 지형: Open 개활지 / Not Open 비개활지 / Rough 거친 지형 / Difficult 험지 / hill 언덕 / steep 가파른 / stream 개울 / river 강 / ford 여울 / marsh 습지 / swamp 늪 / woods 숲 / light woods 성긴 숲 / forest 삼림 / scrub 덤불 / rough ground 거친 땅 / field 밭 / vineyard 포도밭 / olive grove 올리브밭 / gully 도랑 / fortification 방어 시설 / obstacle 장애물 / palisade 목책 / ditch 해자 / steppe 초원 / desert 사막 / coast 해안
menu: Battles 전투 / Epic Battles 대전투 / Quick Battles 빠른 전투 / Custom Battle 사용자 지정 전투 / Skirmish 소규모 전투(모드명) / Campaign 캠페인 / Sandbox Campaign 샌드박스 캠페인 / Multiplayer 멀티플레이 / Tutorial 튜토리얼 / Difficulty 난이도 / Army List 군대 목록 / Force Selection 병력 선택 / Options 옵션 / Achievements 도전 과제 / mod 모드 / Deity 등 난이도명: Recruit 신병, Centurion 백부장, Tribune 천부장, Legate 군단장, General 장군, Emperor 황제, Deity 신
Potted battle 표현: Decisive victory 결정적 승리 / Major 대 / Minor 소 / Draw 무승부 / Victory 승리 / Defeat 패배
