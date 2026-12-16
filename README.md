# 물뷰 (WaterView)

만화 보기에 맞춘 이미지 뷰어입니다. 오픈소스 [NeeView](https://github.com/neelabo/NeeView) (MIT, © Ito Mitsuhiro) 를 기반으로, 조작과 화면 구성을 단순한 만화 뷰어 스타일로 바꾼 포크입니다.

<p align="center"><img src="docs/waterview/hero.png" alt="물뷰" width="760"></p>

## 미리보기
<p align="center">
  <img src="docs/waterview/reading.png" alt="편하게 넘기기" width="48%">
  <img src="docs/waterview/toolbar.png" alt="상단 도구 줄" width="48%">
  <img src="docs/waterview/slideshow.png" alt="슬라이드쇼 간격" width="48%">
  <img src="docs/waterview/theme.png" alt="테마와 색 편집" width="48%">
  <img src="docs/waterview/explorer.png" alt="탐색기 우클릭" width="48%">
  <img src="docs/waterview/no-install.png" alt="설치 없이 실행" width="48%">
</p>

기능 소개 전체는 [소개글](docs/waterview/intro.ko.md) 을 참고하세요.

## 바뀐 점
- 기본 읽기 방향: 왼쪽 → 오른쪽, 휠/방향키/Space/PageDown 으로 쪽 넘김
- 화면 왼쪽을 클릭하면 왼쪽 방향으로, 오른쪽을 클릭하면 오른쪽 방향으로 넘어감 (읽는 방향이 오른쪽 → 왼쪽이면 왼쪽 클릭이 다음 쪽)
- 아래쪽 쪽 이동 막대는 평소에는 보이고 전체화면일 때만 숨김. 손잡이(동그라미)는 작게
- 읽는 방향(왼→오 / 오→왼), 한 쪽/두 쪽 보기, 정렬, 하위 폴더 포함, 자동 회전, 배율 등은 책마다 기억하지 않고, 마지막에 정한 설정이 모든 책에 그대로 적용됨 (읽던 쪽 이어보기는 유지)
- 시작할 때 마지막에 보던 책을 이어서 열기 (기본 켜짐). 이미 떠 있는 창에 파일을 열면 새 책이 뜬 뒤에 창을 앞으로 가져옴
- 하나만 실행 / 여러 개 실행 선택 (F5 설정, 기본은 하나만)
- 도움말의 '프로그램 정보'는 없앰 (`메뉴 > 업데이트 확인...` 으로 대신)
- 지원 형식 안내는 제목 표시줄 아래 대신 `도움말 > 지원 형식` 에서 봄. `도움말 > 물뷰 소개` 는 GitHub 소개글을 브라우저로 연다
- 간단 설정(F5)의 `책 소개` 버튼과 `도움말 > 책 소개` 는 만든이의 책 「자유로의 초대」 소개 페이지를 브라우저로 연다
- 우클릭 메뉴와 단축키 구성 변경 (열기 F2, 닫기 F4, 파일 정보 Tab, 설정 F5 등). 다음 권/이전 권은 `]` / `[`, 위/아래 방향키는 비워 둠
- 제목 표시줄의 현재/전체 쪽 수를 제목 앞에 표시해 긴 제목에서도 페이지 수를 바로 확인할 수 있음
- 읽는 방향을 오른쪽 → 왼쪽(일본 만화식)으로 하면 쪽 이동 막대와 좌우 방향키도 같이 뒤집힘 (왼쪽 키가 다음 쪽)
- 슬라이드쇼는 페이드 없이 바로 전환. 열어 둔 패널(북마크 등)은 쪽을 넘겨도 닫히지 않고, 메뉴나 단축키로 닫을 때만 닫힘
- 하나만 실행 상태에서 다른 책을 열 때 6초 걸리던 지연 수정
- Enter: "이미지 선택" 창 (미리보기 + 파일 목록 + 정렬). 방향키, PageUp/PageDown, Home/End 로 쪽을 고를 수 있음
- 어두운 회색 배경, 패널/주소창 기본 숨김 (쪽 이동 막대는 전체화면일 때만 숨김)
- 상단 아이콘 도구 줄 (EXIF, 보기 모드, 슬라이드쇼, 책갈피, 편집, 항상 위에 표시, 메뉴)
- 간단 설정(F5)의 `파일 확장자 연결 > 확장자 선택...` 버튼: 체크박스 목록에서 물뷰로 열 확장자를 골라 지금 위치의 물뷰로 (다시) 등록하고, 체크를 끄면 해제. 폴더를 옮긴 뒤 열어서 확인만 눌러도 경로가 갱신됨 (이미 물뷰를 기본 앱으로 지정한 확장자는 그대로 이어지고, 처음 연결하는 확장자는 Windows 의 '연결 프로그램'에서 물뷰를 한 번 골라야 함)
- 앱 이름 "물뷰", 새 아이콘(물방울). 책이 없을 때는 지원 형식과 파일 열기 방법을 안내
- EPUB 열기: 본문 순서대로 장마다 한 장으로 보여 줌. WebView2 로 그리며, 종이색 배경과 읽기 폭(760px)으로 맞추고 책의 고정 픽셀 크기는 풂
- EPUB 쪽 넘김: PageDown·PageUp·스페이스·오른쪽 키·휠은 장 안에서 한 화면씩 스크롤하고, 장 끝(또는 시작)에 닿으면 다음(앞) 장으로 넘어감. 앞 장으로 넘어가면 그 장의 끝에서 시작함. 책 목차 이동, 장 제목 표시, 읽기 설정은 아직 없음

## 지원 형식
기본 화면과 상단 표시줄에서 현재 지원하는 형식을 바로 확인할 수 있습니다.

- 이미지: JPG, JPEG, PNG, GIF, WEBP, BMP, TIFF, SVG 등
- 압축파일·만화: ZIP, RAR, 7Z, LZH, CBZ, CBR, CB7, CBT
- 문서·텍스트: PDF, TXT, EPUB (EPUB 은 장 안을 스크롤하고 장 끝에서 다음 장으로 넘어가며, WebView2 런타임이 필요합니다)
- 동영상: MP4, MKV, AVI, MOV, WMV, ASF
- 음악: MP3

동영상과 음악은 Windows 또는 VLC의 코덱·재생 환경에 따라 지원 범위가 달라질 수 있습니다.

## 로드맵
- 안드로이드용 올인원 뷰어 개발: 이미지·압축 만화·PDF·텍스트·동영상·음악을 한 앱에서 볼 수 있도록 확장

## 폴더 구성
배포 zip 을 풀면 겉에는 `WaterView.exe` 하나만 보이고, 프로그램 본체와 라이브러리는 `app` 폴더 안에 있습니다. `WaterView.exe` 는 `WaterViewLauncher` 프로젝트로 만든 작은 실행기이며 `app\WaterView.exe` 를 시작합니다.

## 설정
`F5` 는 자주 쓰는 항목(테마, 배경색, 읽는 방향, 슬라이드쇼 간격, 이어보기, 여러 개 실행, 자동 업데이트, 우클릭 메뉴 등록)만 모은 간단한 설정 창이고, 나머지 모든 설정은 `상세 설정...` 에서 바꿉니다.
간단 설정의 테마는 어두운 테마 / 밝은 테마 / 시스템 설정 따르기 중에서, 배경색은 검정 / 흰색 / 청색 중에서 고릅니다. 다른 테마와 배경색은 옆의 `편집...` 이나 메뉴에서 씁니다.

## 업데이트
시작할 때 하루 한 번 GitHub 의 최신 릴리스를 확인하고, 새 버전이 있으면 업데이트할지 물어봅니다. (`F5` 설정에서 끄거나 `메뉴 > 업데이트 확인...` 으로 직접 확인할 수 있습니다.)
업데이트는 `WaterView.zip` 을 내려받아 체크섬을 확인한 뒤, 물뷰를 종료하고 파일을 교체한 다음 새 버전을 실행합니다. 설정과 기록(`app\Profile`)은 그대로 유지되며, 실패하면 이전 버전이 그대로 남습니다.
릴리스 파일 이름에는 버전이 들어 있지 않아(`WaterView.zip`) 직접 받아 덮어써도 폴더 이름이 달라지지 않습니다.

## 실행 환경
Windows 10/11 x64. `.NET 10 데스크톱 런타임`이 필요하며, 없으면 `WaterView.exe` 가 처음 실행할 때 내려받아 설치할지 물어봅니다. ([직접 설치](https://dotnet.microsoft.com/download/dotnet/10.0))
EPUB 을 보려면 `Microsoft Edge WebView2 런타임`이 필요합니다. Windows 11 과 대부분의 Windows 10 에는 이미 설치되어 있고, 없으면 [WebView2 설치 안내](https://developer.microsoft.com/microsoft-edge/webview2/) 를 참고하세요.

## 빌드
```
git clone --recurse-submodules https://github.com/iamtalker/WaterView.git
cd WaterView
dotnet build NeeView\NeeView.csproj -c Release
```

배포용(미리 컴파일되어 시작이 더 빠른 빌드)은 `dotnet publish` 로 만듭니다.
```
dotnet publish NeeView\NeeView.csproj -c Release -r win-x64 --self-contained false -o publish
```
겉의 `WaterView.exe` 실행기는 `WaterViewLauncher` 프로젝트(`dotnet build -c Release`)로 만들고, 위 `publish` 폴더 내용을 `app` 폴더에 넣어 함께 묶습니다.

위 과정을 한 번에 해 주는 스크립트가 있습니다. 저장소 맨 위에 `WaterView.exe` + `app\` (릴리스와 같은 모습)를 만들고 `WaterView.zip` 까지 묶습니다.
```
powershell -ExecutionPolicy Bypass -File tools\make-package.ps1
```
아이콘(`NeeView\Resources\App.ico`)은 `tools\make-icon.ps1` 로 다시 그릴 수 있습니다.
작업 메모는 [CLAUDE.md](CLAUDE.md) 에 있습니다.

## 라이선스
MIT License (NeeView 의 `LICENSE.md` 를 그대로 유지합니다). 서드파티 라이선스는 `THIRDPARTY_LICENSES.md` 를 참고하세요.
이 프로젝트는 특정 상용 뷰어와 무관하며, 다른 프로그램의 코드·아이콘·이미지를 사용하지 않았습니다. 화면 구성은 일반적인 만화 뷰어의 사용 방식을 참고했습니다.

---

# <img src="docs/assets/images/AppIcon.png" align="absmiddle"/>  NeeView

**[NeeView Portal Site (English/日本語)](https://neelabo.github.io/NeeView)**

> [!WARNING]
> The only official NeeView website is `neelabo.github.io/NeeView`.  
> Any other sites featuring NeeView as their main content may be imposters and are dangerous.

### Screenshot
![Screenshot](docs/assets/images/NeeView42.en-us.jpg)

## Notice

> [!IMPORTANT]
> Installer version: The installation type has been changed to Per-User.

Starting with v45.0, the installation type changes to Per-User, eliminating the need for administrator privileges.
Per-Machine installations from v44.1 or earlier cannot coexist and must be uninstalled first. If the new installer detects a v44.1 or earlier installation, it will display a dialog prompting uninstallation and halt the installation process. User data will be carried over.

## Description

An image viewer that allows you to browse images in folders and compressed files like a book.
Powerful customization is available.

- Supported image format (bmp, jpg, gif, tiff, png, webp, ico, WIC images)
- Compressed file support (zip, rar, 7z, lzh, cbr, cbz, cb7, ...)
- Recursive compressed file support
- PDF support
- Video play support
- Touch operation supported
- Mouse gesture supported
- Key customization, gesture setting
- Movement, rotation, scaling by dragging
- Loupe mode
- Facing mode
- Full screen mode
- Slide show
- Susie plugin support
- Image drop from web browser
- Command extension by scripts

### System Requirements

* Windows 10 64bit or higher

## Download

- [GitHub Releases](https://github.com/neelabo/NeeView/releases)
- [Microsoft Store](https://www.microsoft.com/store/apps/9p24z53hc1jr)
- [Vector](https://www.vector.co.jp/soft/winnt/art/se512262.html)

## Development Environment

* VisualStudio 2026
    -  .NET Desktop Development
    - Desktop development in C++

## Development of Language Files

- [Development of Language Files](NeeView/Languages)

## Branching Strategy

### master

This is the main development branch. Basically, pull requests are accepted here.

### version-XX

Branches of each major version.
When development of the next major version begins on the master branch, a branch is created to maintain the current major version.

### feature-XX

Branches for feature development.
It will be removed when merged into the master branch.
These branches are working branches and are not guaranteed in any way.

## Versioning Strategy

> MAJOR  . MINOR . BUILD

Update the MAJOR version with any feature additions or changes.

If there are no changes in functionality, such as bug fixes, the MINOR version will be updated.

The BUILD version is automatically assigned the number of commits up to that revision. It is internal and not public.
