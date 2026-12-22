# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 프로젝트 개요

- Unity 프로젝트 `OneMoreHit` (`ProjectSettings/ProjectSettings.asset`의 productName).
- 에디터 버전: **Unity 6000.3.22f1** (`ProjectSettings/ProjectVersion.txt`).
- 렌더 파이프라인: URP 2D (`Assets/Settings/UniversalRP.asset`, `Assets/Settings/Renderer2D.asset`, `com.unity.render-pipelines.universal` 17.3.0).
- 입력: `activeInputHandler: 1` → 새 Input System 패키지(`com.unity.inputsystem` 1.20.0)만 사용. 프로젝트 전역 액션 에셋은 `Assets/Settings/InputSystem_Actions.inputactions`이며 `Player`(Move, Look, Attack, Interact, Crouch, Jump, Previous, Next, Sprint)와 `UI` 맵이 있다.
- UI 텍스트: TextMesh Pro. TMP 에셋은 `Assets/99_ThirdParty/TextMesh Pro/`에 있다.
- 기본 해상도 설정: 1920×1080.

## 빌드 · 린트 · 테스트

- 빌드용 스크립트는 없다. 린트는 `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`으로 돌리며, 규칙은 `.editorconfig`에 있고 `Assets/01_Scripts/`에만 적용된다.
- `com.unity.test-framework` 1.6.0이 manifest에 들어 있지만 테스트 어셈블리(asmdef)나 테스트 코드는 없다.
- `Tools/Lint/Lint.csproj`는 린트 전용이라 빌드에 쓰지 않는다. `*.csproj` 무시 규칙의 예외로 커밋되어 있고, `Tools/Lint/obj/`와 `Tools/Lint/bin/`은 무시된다.
- `*.csproj`, `*.sln`은 Unity가 생성하는 파일이고 git에서 제외된다.

## 에셋 구조

`Assets/` 최상위 폴더는 번호 접두사를 쓴다: `00_Scenes`, `01_Scripts`, `02_Prefabs`, `03_Sprites`, `04_Animations`, `05_Audio`, `06_Font`, `06_Fonts`, `99_ThirdParty`, 그리고 URP/Input 설정용 `Settings`.

- 폰트는 `06_Fonts`에 있다(`MamongPop-Regular` TTF와 TMP 폰트 에셋). 이름이 비슷한 `06_Font`는 비어 있으므로 쓰지 않는다.
- `.gitignore` 하단의 재배포 비허용 에셋 예시 경로는 `/Assets/99.ThirdParty/...`(점)인데 실제 폴더는 `99_ThirdParty`(밑줄)이다. 이 목록에 경로를 추가할 때는 실제 폴더명을 써야 한다.
- 빈 폴더도 `.meta` 파일은 git에 커밋되어 있다.

## 스크립트 구조

`Assets/01_Scripts/`는 InGame과 OutGame을 구분한다. 새 스크립트도 이 기준에 맞춰 넣는다.

- `InGame/`: 필드에서 플레이하는 동안의 로직(Looty, Mamong, 보따리, 아이템, 골드, 게임 흐름).
- `OutGame/`: 필드 밖의 로직(강화, 계정, 타이틀). 인증은 `IAuthService` 뒤에 두고 `AccountManager`로만 쓴다. 지금은 `LocalAuthService`이고, 서버를 붙일 때 `SetAuthService`로 교체한다.
- `UI/InGame/`: HUD. `UI/OutGame/`: 강화, 로그인 화면 같은 메뉴 화면.
- `Core/`: 양쪽에서 함께 쓰는 기반 코드.

## 씬

- Build Settings에는 `TitleScene`(0번), `GameScene`(1번) 순서로 들어 있어 게임은 타이틀에서 시작한다. 씬을 추가하면 여기에도 등록한다.
- `Assets/00_Scenes/TitleScene.unity`: 타이틀과 로그인. `TitleBackground`(움직이는 배경 레이어 22개), `---Manager---` 아래 `AccountManager`, `---UI---/Canvas` 아래 `UI_TitleLogo`와 `UI_AuthScreen` 프리팹이 있다. 로그인하면 `GameScene`으로 넘어간다.
- `Assets/00_Scenes/GameScene.unity`: 플레이 씬. 오브젝트는 `Looty`, `Mamong`(각각 SpriteRenderer + Animator), 정사영 `Main Camera`(size 5), `Global Light 2D`, `EventSystem`이 있고, 매니저는 `---Manager---`, UI는 `---UI---` 아래에 둔다.
- `AccountManager`는 씬이 바뀌어도 남는다. `GameScene`을 바로 재생하면 없으므로 `Instance`가 `null`일 수 있다.

## 캐릭터 · 애니메이션

| 오브젝트 | 스프라이트 시트 (`03_Sprites`) | 컨트롤러 (`04_Animations`) | 클립 |
|---|---|---|---|
| Looty | `hero_idle_4dir`, `hero_walk_4dir`, `hero_attack_4dir` | `Looty/Looty.controller` | `Looty{Idle,Walk,Attack}{U,D,L,R}` (12개) |
| Mamong | `chibi_demon_idle`, `chibi_demon_hit`, `chibi_demon_cry` | `Mamong/Mamong.controller` | `Mamong{Idle,Hit,Cry}` |

- 스프라이트는 모두 Multiple 모드(`spriteMode: 2`)로 슬라이스되어 있고 PPU 100이다.
- 두 Animator Controller 모두 **파라미터와 트랜지션이 하나도 없다**. 상태만 있고 기본 상태는 `LootyIdleL`, `MamongIdle`이다. 상태 전환 로직은 아직 구현되지 않았다.

## Git

- `.gitattributes`: `* text=auto`(LF 정규화).
- `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/`, `Build(s)/`, `.idea/`, `.vscode/`는 무시된다.
- 커밋 메시지와 PR 본문에 Claude를 협력자로 표시하지 않는다. `Co-Authored-By: Claude ...`, `Generated with Claude Code` 같은 문구를 넣지 말 것.
- 커밋 메시지는 `type: 설명` 형식으로 쓴다(`feat`, `fix`, `asset`, `chore`, `docs`, `refactor` 등). 허용하는 type은 `.husky/commit-msg`에 있다.
