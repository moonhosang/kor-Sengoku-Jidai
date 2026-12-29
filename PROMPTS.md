# 이 패치를 만든 방법

Claude Code(Claude Opus 5.6)로 만들었습니다.

## A. 번역문으로 다시 만들기
1. Python 3.12에서 `pip install -r requirements.txt`
2. `NotoSansKR-VF.ttf`, `NotoSerifKR-VF.ttf`를 `fonts/`에 넣습니다(Windows 글꼴 폴더에 있으면 생략).
3. `python -X utf8 tools/build.py` 로 `work/payload.bin`을 만듭니다.
4. `compile.bat` 으로 exe를 만듭니다.

번역을 고치려면 `work/ko_*.json`의 문장을 바꾸고 3번부터 다시 하세요.

## B. 처음부터 번역하기
1. 저장소를 게임 폴더 안에 두고 `tools/split.py`를 실행하면, 게임의 영어 텍스트에서 중복을 뺀 문장을 3개 묶음(`work/src/`)으로 나눕니다. 같은 엔진을 쓰는 [Field of Glory II 한국어 패치](https://github.com/moonhosang/kor-Field-of-Glory-2)에 이미 있는 문장은 `--reuse <그 패치의 work 폴더>`로 빼서 가져오고, 이 게임에 맞지 않는 것만 고쳤습니다.
2. 묶음마다 작업자 하나씩, 3개를 동시에 번역합니다. 지시 내용:
   > GLOSSARY.md를 먼저 끝까지 읽고 반드시 따른다. 모든 줄을 직접, 빠짐없이 자연스러운 한국어로 번역한다. 요약, 문장 누락, 기계 번역, 스크립트 치환은 금지. ID와 앞뒤 줄, 주석을 문맥으로 쓴다. 결과는 `번호<TAB>번역`으로 `work/raw/`에 쓰고, `tools/qa.py`가 누락 0, 오류 0이 될 때까지 고친다.
3. 묶음끼리 갈린 표기를 `work/fix.json`에 적습니다.
4. `tools/qa.py`로 누락, 태그, 변수, 문단, 쓸 수 없는 글자를 검사하고 `tools/merge.py`로 `work/ko_*.json`을 만듭니다.

## 기술 메모
- `Core/LANG.TXT`에 `[KOR]`을 더하면 엔진이 `System/font_KOR.txt`와 `TEXTn_KOR.txt`를 읽습니다. 파일이 없으면 영어를 씁니다. 언어 버튼의 태극기 그림(`lang_kor.dds`)은 게임에 원래 들어 있습니다.
- `font_KOR.txt`의 `name X`는 `Core/X.ttf`가 있으면 그 파일을 씁니다.
- **한글이 네모로 나오는 이유:** 엔진은 글꼴 텍스처를 만들 때 문자 코드 0부터 0x51D까지만 올립니다. 한글(0xAC00~)은 글꼴에 있어도 올라가지 않습니다. Field of Glory II의 `EXTENDED` 기능은 이 게임에 없습니다.
- **해결:** `tools/build.py`가 번역에 쓰인 음절을 0x100~0x51D의 빈자리 1,050개에 하나씩 배정하고, 번역문과 글꼴에 같은 배정을 적용합니다. 실행 파일은 건드리지 않습니다. 대신 번역 전체에서 쓸 수 있는 음절이 1,050가지로 제한됩니다.
