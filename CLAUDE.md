# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 프로젝트 개요

- Unity 프로젝트 `OneMoreHit` (`ProjectSettings/ProjectSettings.asset`의 productName).
- 에디터 버전: **Unity 6000.3.22f1** (`ProjectSettings/ProjectVersion.txt`).
- 렌더 파이프라인: URP 2D (`Assets/Settings/UniversalRP.asset`, `Assets/Settings/Renderer2D.asset`, `com.unity.render-pipelines.universal` 17.3.0).
- 입력: `activeInputHandler: 1` → 새 Input System 패키지(`com.unity.inputsystem` 1.20.0)만 사용. 프로젝트 전역 액션 에셋은 `Assets/Settings/InputSystem_Actions.inputactions`이며 `Player`(Move, Look, Attack, Interact, Crouch, Jump, Previous, Next, Sprint)와 `UI` 맵이 있다.
- UI 텍스트: TextMesh Pro. TMP 에셋은 `Assets/99_ThirdParty/TextMesh Pro/`에 있다.
- 기본 해상도 설정: 1920×1080. 웹 해상도는 따로 있다(`defaultScreenWidthWeb`, `defaultScreenHeightWeb`).
- 웹 빌드의 페이지는 `Assets/WebGLTemplates/OneMoreHit`이다. 웹 해상도의 비율을 지키면서 게임을 창 크기에 맞춘다.

## 빌드 · 린트 · 테스트

- 빌드용 스크립트는 없다. 린트는 `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`으로 돌리며, 규칙은 `.editorconfig`에 있고 `Assets/01_Scripts/`에만 적용된다.
- `com.unity.test-framework` 1.6.0이 manifest에 들어 있지만 테스트 어셈블리(asmdef)나 테스트 코드는 없다.
- `Tools/Lint/Lint.csproj`는 린트 전용이라 빌드에 쓰지 않는다. `*.csproj` 무시 규칙의 예외로 커밋되어 있고, `Tools/Lint/obj/`와 `Tools/Lint/bin/`은 무시된다.
- `*.csproj`, `*.sln`은 Unity가 생성하는 파일이고 git에서 제외된다.

## 에셋 구조

`Assets/` 최상위 폴더는 번호 접두사를 쓴다: `00_Scenes`, `01_Scripts`, `02_Prefabs`, `03_Sprites`, `04_Animations`, `05_Audio`, `06_Fonts`, `99_ThirdParty`, 그리고 URP/Input 설정용 `Settings`. `WebGLTemplates`는 Unity가 정한 이름이라 바꾸지 않는다.

- 폰트는 `06_Fonts`에 있다(`MamongPop-Regular` TTF와 TMP 폰트 에셋).
- `.gitignore` 하단의 재배포 비허용 에셋 예시 경로는 `/Assets/99.ThirdParty/...`(점)인데 실제 폴더는 `99_ThirdParty`(밑줄)이다. 이 목록에 경로를 추가할 때는 실제 폴더명을 써야 한다.
- 빈 폴더도 `.meta` 파일은 git에 커밋되어 있다.

## 스크립트 구조

`Assets/01_Scripts/`는 InGame과 OutGame을 구분한다. 새 스크립트도 이 기준에 맞춰 넣는다.

- `InGame/`: 필드에서 플레이하는 동안의 로직(Looty, Mamong, 보따리, 아이템, 골드, 게임 흐름).
- `OutGame/`: 필드 밖의 로직(강화, 도감, 스킬, 환생, 계정, 타이틀). 인증은 `IAuthService` 뒤에 두고 `AccountManager`로만 쓴다. 구현은 `ServerAuthService`다.
- `UI/InGame/`: HUD. `UI/OutGame/`: 강화, 도감, 환생(스킬 트리), 로그인 화면 같은 메뉴 화면.
- `Core/`: 양쪽에서 함께 쓰는 기반 코드.

## 소리

- 효과음은 `SfxManager.Play(SfxType)`, 배경음악은 `BgmManager.Play(BgmType)`로 튼다. 둘은 `02_Prefabs/Audio/AudioManager` 프리팹에 있고, 세 씬에 모두 놓여 있어 어느 씬을 바로 재생해도 소리가 난다. 씬이 바뀌어도 하나만 남는다. 멀리서 들리는 발소리(`DangerRumble`)만 자기 `AudioSource`를 쓴다.
- 클립, 볼륨, 재생 간격, 높낮이 폭은 `08_Data/Audio/SoundTable`에서 조정한다. MP3는 앞의 0.048초가 비어 있어 효과음의 `StartTime`으로 건너뛴다.
- 소리를 추가하려면 `SfxType`이나 `BgmType`의 맨 뒤에 넣고 `SoundTable`에 행을 만든다. 순서를 숫자로 저장하므로 바꾸지 않는다. 클립이 빈 행은 소리를 내지 않는다. `MamongCry`(크게 우는 소리)는 아직 클립이 없다.
- `MamongWhimper`, `RivetHit`, `RivetHitVoice`의 클립은 재배포할 수 없어 git에서 제외한 `99_ThirdParty/Audio`에 있다. 다른 PC에는 `.meta`까지 함께 복사해야 `SoundTable`의 연결이 유지되고, 없으면 그 소리만 나지 않는다.
- 효과음과 배경음악은 `forceToMono`와 정규화를 켜고 볼륨은 표에서 줄인다. 이 설정을 끄거나 켜면 크기가 달라지므로 볼륨도 다시 맞춘다. 배경음악은 `CompressedInMemory`로 둔다.
- 반복하는 배경음악은 WAV로 넣는다. MP3는 앞뒤에 무음이 붙어 반복할 때마다 끊긴다. 웹 빌드는 AAC로 압축되어 WAV도 10~28ms가 빈다. `OMH_Main`은 받은 파일이 MP3뿐이다.
- 새 버튼에는 `UI_ButtonSound`를 붙이고 타이틀, 메인, 환생 중 맞는 소리를 고른다.
- 타이틀과 환생 씬의 음악은 `SceneBgm`, `GameScene`의 음악은 `FieldBgm`이 고른다. 위험 3단계에서는 `DangerMeter.ImminentProgress`만큼 불길한 음악을 섞는다.

## 서버 데이터

- 서버는 별도 저장소 `OneMoreHit-Server`(FastAPI)이고, 계정과 데이터는 Supabase에 있다. Unity는 Supabase를 직접 부르지 않고 `Core/Server/ServerClient`로 이 서버만 부른다. 주소는 `TitleScene`의 `AccountManager` 오브젝트에 붙은 `ServerClient`에 있고, 에디터는 `_editorUrl`(로컬 서버), 빌드는 `_buildUrl`(배포한 서버, https)을 쓴다. 웹 빌드를 올리는 도메인이 바뀌면 서버 `main.py`의 CORS 출처도 고친다.
- 로그인하면 `PlayerDataManager`가 기획 데이터(`GameData`)와 진행도(`PlayerProgress`)를 받아 두고, 각 매니저가 `Awake`에서 가져간다. `GameScene`을 바로 재생하면 둘 다 `null`이라 `08_Data`의 SO와 씬에 적힌 값을 쓰고 저장하지 않는다.
- 진행도는 30초마다, 강화를 살 때, 도감 보상을 받을 때, 스킬을 살 때, 게임이 끝날 때, 환생할 때, 로그아웃하거나 게임을 끌 때 저장한다. 저장할 값을 늘리려면 `PlayerProgress`와 서버의 `schemas.py`, `players` 테이블(컬럼과 update 권한)을 함께 고친다.
- 새로 시작하기는 DB 함수 `restart_player`가 한다. `players`의 진행도를 기본값으로 되돌리고, `play_runs`의 기록을 `play_run_archives`로 옮긴다. `players`에 진행도 컬럼을 추가하면 이 함수에도 넣고, `play_runs`에 컬럼을 추가하면 `play_run_archives`에도 추가한다. 조작 안내를 봤는지(`is_guide_seen`)는 진행도가 아니라서 되돌리지 않는다.
- 도감 기록은 `players.codex`(아이템별 `CodexRecord` 목록)에 있다. 기록이 있으면 발견한 아이템이고, 발견 여부와 최초 획득 보상 수령은 모든 회차가 공유한다. 획득 횟수는 아이템을 팔 때 센다. 획득 횟수와 나머지 보상 수령은 회차마다 초기화한다(`CodexManager.ResetRun()`).
- 도감 보상은 `codex_rewards` 테이블에서 조정한다. `required_count`가 1인 행이 최초 획득 보상이다.
- 기획 수치의 원본은 Supabase 테이블이다. SO만 고치면 로그인한 게임에는 반영되지 않는다.
- 제한 시간은 `game_settings`의 `farming_time_limit`, `boss_time_limit`, 마왕의 수치는 `boss_status`(행 하나)와 `boss_patterns`(패턴마다 한 행)에서 조정한다. 서버가 마왕 데이터를 보내지 않으면 `08_Data/Boss/BossTable`과 씬의 값을 쓴다.
- `players.run_time`은 이번 회차에 파밍한 시간, `run_count`는 회차다. 환생하면 `run_time`을 0으로 되돌리고 `run_count`를 늘린다. `play_time`과 `total_`로 시작하는 값은 모든 회차를 더한다.
- 환생과 스킬 트리의 규칙은 `Assets/07_Docs/SkillTreeSpec.md`에 있다. 스킬의 비용과 수치는 `skill_specs` 테이블, 노드의 위치·앞 스킬·아이콘은 `08_Data/Skill/SkillTreeLayout`에서 조정한다. `value`는 그 레벨의 총 수치라 레벨끼리 더하지 않는다.
- 환생 포인트는 `skill_point`다. 마왕에게 지면 `RebirthManager.Settle()`이 포인트를 정산하고 `is_rebirthing`을 켠다. 켜진 계정은 로그인하면 `RebirthScene`으로 간다. 회차마다 초기화할 값을 늘리면 `RebirthManager.StartNextRun()`에도 넣는다.
- 스킬을 추가하려면 `SkillType`(맨 뒤에), `SkillText`, `SkillTreeLayout`, `SkillSpecTable`, 서버의 `SkillType`, DB의 `skill_type`과 `skill_specs`를 함께 고친다. `players.skills`에 enum 순서를 숫자로 저장하므로 순서를 바꾸지 않는다. DB에는 enum → 서버 배포 → `skill_specs` 행 순서로 넣는다. 행이 없는 스킬은 트리에 보이지 않는다.
- 말풍선 대사는 `rivet_speeches`(대장장이 리벳)와 `goddess_speeches`(환생 화면의 여신) 테이블에서 조정한다. 대사 하나가 한 행이고, 고치면 빌드 없이 다음 로그인부터 반영된다. 서버가 대사를 보내지 않거나 테이블이 비어 있으면 `RivetSpeechTable`과 `GoddessSpeechTable`(SO)을 쓴다. 말풍선은 `UI_SpeechBubble`을 함께 쓴다.
- 말하는 상황을 추가하려면 `RivetSituation`이나 `GoddessSituation`(맨 뒤에), 서버의 같은 이름 enum, DB의 `rivet_situation`이나 `goddess_situation`을 함께 고치고 `Say()`를 부른다. DB에는 enum → 서버 배포 → 대사 행 순서로 넣는다. 예전 서버는 모르는 상황의 행이 있으면 `/game-data`가 실패한다.
- 플레이 기록은 동의한 계정만 `play_runs`에 회차마다 한 행씩 저장한다. 규칙과 조회 SQL은 `Assets/07_Docs/PlayLogSpec.md`에 있다. `PlayLogManager`가 동의와 기록을 들고 있고, `GameScene`의 `PlayRunRecorder`가 적으며, 진행도를 저장할 때 함께 보낸다.
- 플레이 기록에 항목을 늘리려면 `PlayRun`, 서버의 `schemas.py`, `play_runs`(컬럼과 insert·update 권한)를 함께 고치고, 동의 문구에 없는 항목이면 문구도 고쳐 `PlayLogConsent.CurrentVersion`을 올린다. DB → 서버 배포 → 클라이언트 순서로 넣는다.
- `BundleGrade`, `UpgradeType`, `UpgradeEffect`, `UpgradeCombatEffect`, `BossPatternType`, `SkillType`, `PlayRunResult`, `RivetSituation`, `GoddessSituation`은 이름과 순서가 서버의 enum, DB의 enum과 같아야 한다.
- 강화 종류를 추가하려면 `UpgradeType`(맨 뒤에), `PlayerProgress`와 `UpgradeManager`의 `ReadFrom`·`WriteTo`, `UpgradeText`, `UpgradeSpriteTable`, 서버의 `schemas.py`, `players`의 `*_upgrades` 컬럼을 함께 고친다. DB에는 enum과 컬럼 → 서버 배포 → `upgrade_specs` 행 순서로 넣는다. 예전 서버는 모르는 종류의 행이 있으면 `/game-data`가 실패한다.

## 씬

- Build Settings에는 `TitleScene`(0번), `GameScene`(1번), `RebirthScene`(2번) 순서로 들어 있어 게임은 타이틀에서 시작한다. 씬을 추가하면 여기에도 등록한다.
- `Assets/00_Scenes/TitleScene.unity`: 타이틀과 로그인. `TitleBackground`(움직이는 배경 레이어 22개), `---Manager---` 아래 `AccountManager`(`ServerClient`, `PlayerDataManager`, `PlayLogManager`도 함께 붙어 있다), `---UI---/Canvas` 아래 `UI_TitleLogo`와 `UI_AuthScreen` 프리팹이 있다. 로그인하면 `GameScene`으로 넘어가고, 플레이 기록 동의에 아직 답하지 않은 계정은 그 전에 `UI_PlayLogConsentScreen`으로 묻는다.
- `Assets/00_Scenes/GameScene.unity`: 플레이 씬. 오브젝트는 `Looty`, `Mamong`(각각 SpriteRenderer + Animator), 정사영 `Main Camera`(size 5), `Global Light 2D`, `EventSystem`이 있고, 매니저는 `---Manager---`, UI는 `---UI---` 아래에 둔다.
- `Assets/00_Scenes/RebirthScene.unity`: 환생 화면. `UI_RebirthScreen` 프리팹(배경, 여신, 스킬 트리, 확인 팝업)과, `GameScene`과 같은 매니저 중 진행도를 다루는 것들이 있다. 환생하면 `GameScene`으로 돌아간다.
- 파밍 시간이 다 되면 `BossBattleDirector`가 암전 뒤에 `_farmingObjects`를 끄고 `_battleObjects`(`Mawang`, `Battle_Canvas`)를 켠다. 파밍 중에만 보일 오브젝트를 추가하면 `_farmingObjects`에도 넣는다. 위험 연출은 모두 `DangerMeter`의 값을 따른다.
- 화면의 시간(`UI_GameTimer`)은 남은 시간이라 0으로 줄어들지만, `GameFlowManager.FarmingTimer`와 `players.run_time`, 플레이 기록은 모두 파밍한 시간이라 0에서 늘어난다. 남은 시간은 `FarmingTimeLeft`로 읽는다.
- 마왕 호출 버튼(`UI_BossCallButton`)은 확인 팝업(`UI_BossCallConfirm`)에서 확인하면 `GameFlowManager.CallBoss()`로 파밍 시간을 제한 시간으로 건너뛰고 상태를 `BossCall`로 바꾼다. 누적 플레이 시간(`play_time`)은 건드리지 않는다. 연출은 `BossCallDirector`가 하고, 끝나면 `StartBossIntro()`로 평소의 마왕 등장 연출에 이어 붙인다. 이때 때리는 것은 `ClickType.BossCall`이라 눈물 게이지를 채우지 않는다.
- `GameScene`의 ESC는 일시 정지 화면(`UI_PauseScreen`)이 가장 먼저 받는다. ESC로 닫는 메뉴를 추가하면 `GameFlowManager.IsPlaying`일 때만 열고 `Pause()`를 부른다. 그래야 메뉴를 닫은 ESC가 일시 정지 화면까지 열지 않는다.
- `AccountManager` 오브젝트는 씬이 바뀌어도 남는다. `GameScene`을 바로 재생하면 없으므로 거기 붙은 매니저들의 `Instance`가 `null`일 수 있다.

## 캐릭터 · 애니메이션

| 오브젝트 | 스프라이트 시트 (`03_Sprites`) | 컨트롤러 (`04_Animations`) | 클립 |
|---|---|---|---|
| Looty | `hero_idle_4dir`, `hero_walk_4dir`, `hero_attack_4dir` | `Looty/Looty.controller` | `Looty{Idle,Walk,Attack}{U,D,L,R}` (12개) |
| Mamong | `chibi_demon_idle`, `chibi_demon_hit`, `chibi_demon_cry` | `Mamong/Mamong.controller` | `Mamong{Idle,Hit,Cry,Wail,Bawl}` |
| Mawang | `Mawang/Maou_{idle,walk,Attack}_4dir`, `Mawang/Maou_{Stomp,Breaker}_{Left,Right,Up,Down}`, `Mawang/Maou_MeteorPull_{Left,Right,Up,Down}_WithFX`, `Mawang/Maou_{Nova,GroundSlam,Groggy}_Cast`, `Mawang/Maou_Retreat_WithFX` | `Mawang/Mawang.controller` | `Mawang{Idle,Walk,Attack,Stomp,MeteorPull,Breaker,Retreat}{U,D,L,R}` (28개), `MawangNova`, `MawangShockWave`, `MawangGroggy{Collapse,Loop,Recover}` |

- 스프라이트는 모두 Multiple 모드(`spriteMode: 2`)로 슬라이스되어 있고 PPU 100이다. 마왕은 그림이 커서 `idle`, `walk`, `Stomp`가 PPU 400, `MeteorPull`과 `Breaker`가 PPU 200이다(`Attack`, `Retreat`과 `_Cast`로 끝나는 시트는 100).
- 방향별로 나뉜 마왕 시트 12장은 `Mawang/MawangPatterns.spriteatlasv2`로 묶어 여백만큼 메모리를 줄인다. 처음 묶거나 플랫폼을 바꾸면 1분쯤 걸린다. 발악의 그림 두 장(`Maou_Nova_Cast`, `FX/Nova/Maou_Nova_Beam`)은 이 아틀라스를 다시 묶지 않도록 `MawangNova.spriteatlasv2`로, 충격파와 그로기의 그림 여섯 장은 `MawangShockWave.spriteatlasv2`로, 백스텝 투사체의 그림 네 장은 `MawangRetreat.spriteatlasv2`로 따로 묶었다.
- 마왕 아틀라스 네 개는 `Mawang/BlockAlignedAtlasPacker`(코드는 `Core/Editor/BlockAlignedAtlasPacker.cs`)로 배치한다. 텍스처 압축은 4×4픽셀 칸 단위라, 칸이 원본 시트와 어긋나면 비슷한 프레임도 서로 다르게 압축되어 빌드 파일이 커진다. 마왕 아틀라스를 새로 만들면 Inspector의 `Scriptable Packer`에 이 에셋을 넣는다.
- 크기는 루트의 `localScale`로 조정한다(`Looty`와 `Mamong` 0.8, `Mawang` 프리팹 1.25). 바꾸면 `LootyMove._battleArea`(몸 중심)와 `MawangController._moveArea`(발밑)를 발이 닿는 바닥이 같도록 함께 고친다.
- 마왕전의 피격 연출은 `MawangHitFeedback`과 `LootyHitFeedback`에서 조정한다. 번쩍임은 `SpriteTint`가 `Settings/Shaders/Sprite-Lit-Flash` 머티리얼로 그린다. 마왕 그림의 위치와 크기는 `Recoil`(밀림)과 `Visual`(뛰는 높이, 배율)이 나눠 쓴다.
- 마왕전의 앞뒤는 `MawangController.IsBehind()`(발끝에서 `_footDepth` 위로 넘어갔는지)로 정한다. `Looty` 레이어에서 Looty 0, Looty 그림자 -1, 마왕 2 또는 -2, 마왕 그림자 -4이고, 마왕 뒤에 떨어진 운석은 마왕 바로 뒤 번호를 쓴다. 그 밖의 운석은 `Effect` 레이어에서 모두의 앞에 그린다.
- `Time.timeScale`은 `GameFlowManager`(게임 오버, 일시 정지)와 `HitStop`(역경직)만 바꾼다.
- 마왕의 상태 전환은 Animator가 아니라 `MawangController`가 한다. 패턴을 추가하려면 `BossPatternType`(서버와 DB의 enum 포함)과 `boss_patterns`에 넣고, `MawangPatternState`를 상속한 상태를 `_patternStates`에 등록한다. 때리는 시점과 소리를 내는 시점(`Sounds`)은 각 상태에 프레임 번호로 적혀 있다. 체력이 줄어야 쓰는 패턴은 `boss_patterns`의 `health_threshold`(남은 체력 비율, 0이면 처음부터)로 정한다.
- 발악(`Nova`)의 빔은 `Mawang` 프리팹의 `Visual/NovaBeam`이고, `MawangNova` 클립이 마왕의 몸과 빔의 그림·위치·회전을 함께 움직인다. 이름이나 위치를 바꾸면 클립이 찾지 못한다. `HitRange`는 빔의 길이이고 두께도 같은 비율로 바뀐다. 이 패턴만 `GroundArea`가 아니라 보이는 빔(`NovaBeam.Contains`)으로 맞았는지 가린다.
- 충격파(`ShockWave`)의 바닥 그림과 피해는 `02_Prefabs/Boss/ShockWave` 프리팹이 맡는다. 원본은 세로 비율이 0.82인 타원이라 `GroundArea.HeightRatio`에 맞춰 눕혀 그린다. 기를 모으는 동안 `break_hits`만큼 맞으면 `MawangController.Stagger()`로 끊고 `MawangGroggyState`로 넘어간다. 0이면 끊기지 않는다.
- 백스텝 투사체(`RetreatShot`)는 Looty가 `max_range` 안에 `close_duration`초 붙어 있으면 가중치와 상관없이 먼저 고른다. 시간은 `MawangController.TrackCloseness()`가 세고, 그로기 동안은 세지 않는다. `close_duration`이 있는 다른 패턴도 같은 규칙을 따른다.
- 마법탄은 `02_Prefabs/Boss/MagicVolley` 프리팹이 날리고 맞힌다. 탄의 수, 각도, 속도, 맞는 거리는 여기서, 날아가는 거리는 `HitRange`로 조정한다. 전장의 세로가 좁아 위쪽(`U`) 그림은 몸을 낮추는 동안에만 쓰고, 뛸 때는 옆으로 돌린다.
- 마왕의 몸 앞에 겹치는 효과(손의 기운, 그로기의 파편과 별)는 `Visual/FrontEffect`이고, 몸과 어긋나지 않게 같은 클립이 그림을 바꾼다. 언제나 마왕 바로 앞 번호로 그린다. 이 경로를 쓰지 않는 상태에서는 Animator의 Write Defaults가 비우므로 끄지 않는다.
- 두 Animator Controller 모두 **파라미터와 트랜지션이 하나도 없다**. 상태만 있고 기본 상태는 `LootyIdleL`, `MamongIdle`이다. 상태 전환 로직은 아직 구현되지 않았다.

## Git

- 작업은 `main` 브랜치에서 바로 한다. 사용자가 따로 요청하지 않으면 새 브랜치나 워크트리를 만들지 않는다.
- `.gitattributes`: `* text=auto`(LF 정규화).
- `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/`, `Build(s)/`, `.idea/`, `.vscode/`는 무시된다.
- 커밋 메시지와 PR 본문에 Claude를 협력자로 표시하지 않는다. `Co-Authored-By: Claude ...`, `Generated with Claude Code` 같은 문구를 넣지 말 것.
- 커밋 메시지는 `type: 설명` 형식으로 쓴다(`feat`, `fix`, `asset`, `chore`, `docs`, `refactor` 등). 허용하는 type은 `.husky/commit-msg`에 있다.
