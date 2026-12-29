# CyberSaver

시간을 멈추며 싸우는 **2D 탑다운 슈팅 게임**입니다. 두 스테이지를 지나 보스와 맞섭니다.

`Unity 6` `C#` `URP 2D` `Cinemachine` `2D`

![타이틀 화면](Screenshots/01-title.jpg)
![준비 구역](Screenshots/02-ready-room.jpg)
![Stage 1 전투](Screenshots/03-combat.jpg)
![시간 정지 중 사격](Screenshots/04-time-stop.jpg)

## 주요 기능

- **시간 정지 스킬**: 스태미나를 써서 시간을 멈춥니다. 스태미나가 없으면 체력을 대신 씁니다. 멈춘 동안 쏜 총알은 공중에 머뭅니다.
- **무기 3종**: 필드에서 얻어 숫자키로 바꿔 씁니다.
- **적 AI**: 대기, 추적, 공격 상태를 오가며 이동과 사격을 반복합니다.
- **보스전**: 플레이어를 향해 퍼지는 탄막
- NPC 대화, 카드키, 데미지 숫자 표시, 총구 화염 조명

## 조작

| 키 | 동작 |
|---|---|
| WASD / 방향키 | 이동 |
| 마우스 / 좌클릭 | 조준 / 발사 |
| 우클릭 | 시간 정지 |
| 1 / 2 / 3 | 무기 변경 |
| E | 아이템 획득, 대화 |
| F | 카드키로 상호작용 |
| Enter | 다음 대사 |
| Esc | 일시 정지 |

## 주요 스크립트 (`Assets/Scripts`)

| 파일 | 내용 |
|---|---|
| `Player.cs`, `GameState.cs` | 이동, 체력, 시간 정지 |
| `GunShot.cs`, `Bullet.cs`, `WeaponAim.cs` | 사격과 조준 |
| `Enemy.cs`, `Boss.cs`, `Bullet_Enemy.cs` | 적과 보스 |
| `TalkNPC.cs`, `DialogueUI.cs` | 대화 |

## 저장소 안내

이 저장소에는 **직접 작성한 코드와 프로젝트 설정**만 들어 있습니다. 씬, 프리팹, 모델, 텍스처, 사운드, 폰트는 외부 에셋의 라이선스 문제와 용량 때문에 제외했습니다. 그래서 내려받아 바로 플레이할 수는 없고, 코드 열람용입니다.

- Unity 버전: `6000.3.2f1`
- 사용 패키지: [`Packages/manifest.json`](Packages/manifest.json)
