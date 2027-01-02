# (kor) Sengoku Jidai

Sengoku Jidai: Shadow of the Shogun (Steam) 비공식 한국어 패치입니다. 메뉴, 도움말, 부대, 인물과 지명, 시나리오와 캠페인 글을 번역했습니다(고유 문장 3,493개).

**[패치 내려받기 (v1.0)](SengokuJidai_Korean_Patch_v1.0.zip)** (열린 화면에서 "Download raw file"을 누르세요)

## 설치
1. 게임을 종료합니다.
2. Steam 라이브러리에서 게임 우클릭 > 관리 > "로컬 파일 탐색"으로 게임 폴더를 열고, 그곳에 압축을 풉니다.

   ![Steam 라이브러리에서 게임 우클릭 > 관리 > 로컬 파일 탐색](images/steam_sengoku_jidai.png)

3. `SengokuJidai_Korean_Patch.exe`를 실행하고 "한국어 패치 설치"를 누릅니다.

   ![한국어 패치 설치 프로그램](images/installer.png)

   "Windows의 PC 보호" 창이 뜨면 "추가 정보 > 실행"을 누릅니다. 서명이 없는 프로그램이라 나오는 경고입니다.
4. **게임을 실행하고 메인 메뉴의 언어(국기) 버튼에서 "Korean"을 고릅니다.** 다른 언어 자리를 빌리지 않으므로 Steam 언어 설정은 바꾸지 않아도 됩니다.

   ![메인 메뉴의 언어 버튼](images/main_menu.jpg)

   왼쪽 위의 언어 버튼. 한국어를 고른 뒤의 화면입니다.

## 백신이 자꾸 막을 때
일부 백신이 서명 없는 설치기를 오진해 막거나 지울 수 있습니다. 먼저 백신의 **보호 기록에서 이 파일을 "허용" 또는 "복원"**한 뒤 다시 실행해 보세요. 그래도 자꾸 막으면, 내려받은 **`SengokuJidai_Korean_Patch.exe` 파일 하나만** 예외로 둘 수 있습니다(**마지막 방법**). 백신 전체를 끄지는 마세요.

1. 검색에 **"Windows 보안"**을 쳐서 엽니다.
2. **"바이러스 및 위협 방지"**를 누르고, "바이러스 및 위협 방지 설정" 아래의 **"설정 관리"**를 누릅니다.
3. 맨 아래 **"제외"**에서 **"제외 추가 또는 제거"**를 누릅니다. "예"가 뜨면 누릅니다.
4. **"제외 추가 > 파일"**을 누르고, 내려받은 **`SengokuJidai_Korean_Patch.exe`**를 고릅니다.

설치기는 한 번만 실행하므로, 설치가 끝나면 이 예외는 지워도 됩니다. 설치기가 하는 일은 공개된 소스 [`tools/Installer.cs`](tools/Installer.cs)에 모두 적혀 있습니다.

> 예외로 둔 파일은 백신이 검사하지 않습니다. 백신 전체를 끄지는 마세요.

## exe가 걱정된다면
소스는 [`tools/Installer.cs`](tools/Installer.cs) 파일 하나이고, 배포한 exe가 그 소스에서 나왔는지 직접 확인할 수 있습니다.

| 코드 | 하는 일 |
|---|---|
| `Find()` | 압축을 푼 위치와 Steam 라이브러리에서 게임 폴더를 찾음 (레지스트리는 Steam 설치 경로를 **읽기만** 함) |
| `Install()` | 게임의 영어 텍스트를 읽어 한국어 파일(`*_KOR.txt`)을 새로 만들고, 한글 글꼴을 넣음 |
| `Restore()` | 패치가 만든 파일을 지우고, 원본에 더한 두 줄을 뺌 |

- 바뀌는 원본 파일은 `Core\LANG.TXT`와 `Data\Text\Text1.txt`뿐이며, 언어 목록에 한국어를 더하는 한 줄씩만 추가합니다. 복원하면 원본과 바이트까지 같아집니다.
- 인터넷 접속, 레지스트리 쓰기, 시작 프로그램 등록, 관리자 권한 요구가 없습니다.
- 게임 폴더에만 씁니다. 예외로, 명령줄(`/install`, `/restore`)로 실행해 실패하면 임시 폴더에 `sjko_error.txt`를 남깁니다.

### 받은 파일 확인하기
| 파일 | MD5 | SHA-256 |
|---|---|---|
| `SengokuJidai_Korean_Patch_v1.0.zip` | <!--zip:md5-->`df4cfda04729835c7ea2a801ddffa4ab`<!--/--> | <!--zip:sha256-->`507449042ffb35b7e58815fb93db75d3368d2e975c8191644365c56a6c14eb44`<!--/--> |
| `SengokuJidai_Korean_Patch.exe` | <!--exe:md5-->`6bbe32e3d84d0d2b7ce511b22be64b1e`<!--/--> | <!--exe:sha256-->`1d15edc97e157bcea3135e2afeff33a11f1ea5532365f380dd1e3c758812b064`<!--/--> |
| `work/payload.bin` | <!--payload:md5-->`1b482010fcfa70a2939dd08be3c84151`<!--/--> | <!--payload:sha256-->`63ddbb0f5164d0f615827c511fe429a45f52d2711725a4b520888e158898e3f7`<!--/--> |

### 직접 컴파일해서 비교하기
저장소를 내려받아 `compile.bat`을 실행하면 Windows에 들어 있는 C# 컴파일러로 `build\SengokuJidai_Korean_Patch.exe`를 만들고 해시를 보여 줍니다. 빌드 시각과 모듈 ID를 고정하므로 같은 컴파일러(14.8.10001.0)라면 값이 같습니다. 컴파일러 버전이 다르면 값은 다를 수 있지만 기능은 같습니다.

## 제거
설치기에서 "원본으로 복원"을 누릅니다. 그 전에 게임 언어를 영어로 바꿔 두면 좋습니다.

## 알아두기
- Steam판 1.4.0에서 만들었습니다. 게임이 업데이트되면 설치기를 다시 실행하세요. 바뀐 문장만 영어로 나옵니다.
- 설치와 복원은 파일 단위로 검증했고 메인 메뉴가 한국어로 나오는 것도 확인했습니다. **전투와 캠페인 등 나머지 화면은 아직 다 확인하지 못했습니다.** 잘리거나 어색한 글자는 Issues에 스크린샷으로 알려 주세요.
- 게임이 문장 조각과 이름을 이어 붙이는 곳이 많아 일부 문장은 어순이 딱딱합니다.
- 이 게임의 엔진은 한글을 직접 그리지 못합니다. 그래서 한글을 게임이 그릴 수 있는 다른 문자 자리로 옮긴 글꼴을 씁니다. 한국어 파일(`*_KOR.txt`)을 메모장으로 열면 이상한 글자로 보이지만 정상입니다.
- 채팅이나 이름 입력처럼 직접 입력한 한글은 표시되지 않습니다.
- 게임 시작 전에 뜨는 실행 창과 PDF 설명서는 번역하지 않았습니다.
- 번역은 Claude로 했으며 사람이 전체를 감수하지는 않았습니다.
- 게임 실행 파일은 수정하지 않습니다. 멀티플레이에서의 사용은 본인 판단에 따릅니다.

## 저장소 구성
- `GLOSSARY.md`: 용어집과 번역 지침
- `work/`: 번역문(`ko_*.json`), 용어 통일 규칙(`fix.json`), exe에 넣는 데이터(`payload.bin`). 영어 원문은 올리지 않으며, 번역문은 원문의 해시로만 연결됩니다.
- `tools/`: 빌드, 검수 도구와 설치기 소스
- `compile.bat`: exe를 직접 컴파일
- [`PROMPTS.md`](PROMPTS.md): 만든 방법과 다시 만드는 방법

## 글꼴과 권리
글꼴은 Noto Sans KR과 Noto Serif KR의 일부 글자입니다([SIL Open Font License 1.1](NOTO_LICENSE.txt)). 게임 원본 파일은 들어 있지 않으며 정품 게임이 필요합니다. Sengoku Jidai, Slitherine, Byzantine Games는 각 소유자의 상표이며 이 패치와 관련이 없습니다.

## 한국어 패치 목록
| 게임 | 한글 이름 | 공개한 날 | 최근 수정 |
|---|---|---|---|
| [Super Mega Baseball 4](https://github.com/moonhosang/kor-Super-Mega-Baseball-4) | 슈퍼 메가 베이스볼 4 | 2026-12-29 |  |
| [Field of Glory II](https://github.com/moonhosang/kor-Field-of-Glory-2) | 필드 오브 글로리 2 | 2026-12-30 |  |
| [Field of Glory II: Medieval](https://github.com/moonhosang/kor-Field-of-Glory-2-Medieval) | 필드 오브 글로리 2: 미디블 | 2026-12-30 |  |
| [Sengoku Jidai](https://github.com/moonhosang/kor-Sengoku-Jidai) | 전국시대 - 필드 오브 글로리 | 2026-12-30 |  |
| [Sonic Adventure DX](https://github.com/moonhosang/kor-Sonic-Adventure-DX) | 소닉 어드벤처 DX | 2026-12-30 |  |
| [Wizardry 8](https://github.com/moonhosang/kor-Wizardry-8) | 위저드리 8 | 2026-12-31 |  |
| [Stranger of Sword City](https://github.com/moonhosang/kor-Stranger-of-Sword-City) | 스트레인저 오브 소드 시티 | 2026-12-31 |  |
| [Mordheim: City of the Damned](https://github.com/moonhosang/kor-Mordheim) | 모드하임: 저주받은 자들의 도시 | 2026-12-31 |  |
| [METAL GEAR SOLID V: THE PHANTOM PAIN](https://github.com/moonhosang/kor-Metal-Gear-Solid-V) | 메탈기어 솔리드 V: 더 팬텀 페인 | 2026-12-31 | 2027-01-01 (v1.1) |
| [Warhammer: Vermintide 2](https://github.com/moonhosang/kor-Warhammer-Vermintide-2) | 워해머: 버민타이드 2 | 2026-12-31 | 2027-01-02 (v1.2.12) |
| [Heroes of Might & Magic III - HD Edition](https://github.com/moonhosang/kor-Heroes-3-HD) | 히어로즈 오브 마이트 앤 매직 3 HD | 2027-01-01 |  |
| [Mary Skelter Finale](https://github.com/moonhosang/kor-Mary-Skelter-Finale) | 신옥탑 메리스켈터 Finale | 2027-01-02 |  |
| [XenoShyft](https://github.com/moonhosang/kor-XenoShyft) | 제노쉬프트 | 2027-01-02 |  |
| [Heroes of Might and Magic III](https://github.com/moonhosang/kor-Heroes-of-Might-and-Magic-III) | 히어로즈 오브 마이트 앤 매직 III | 2027-01-02 |  |
| [Fell Seal: Arbiter's Mark](https://github.com/moonhosang/kor-Fell-Seal-Arbiters-Mark) | 펠 씰: 아비터의 표식 | 2027-01-03 |  |
| [The Witcher Adventure Game](https://github.com/moonhosang/kor-The-Witcher-Adventure-Game) | 위쳐 어드벤처 게임 | 2027-01-03 |  |
