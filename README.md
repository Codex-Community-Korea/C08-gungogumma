# 군고굼마

**Campus War: AI Game Build** · 2026년 12월 20일 · 서울대학교 39동

| 조 | 팀 번호 | 팀명 |
|---|---|---|
| C조 | C08 | 군고굼마 |

## 룬 스매시 3D

마법에 면역인 청록색 코어를 구조물의 낙하 충격으로 깨는 미니어처 물리 퍼즐입니다. 성채를 한 바퀴 돌려 주황색 지붕을 받치는 기둥을 찾으세요. 같은 위치에 선을 그어도 카메라 각도에 따라 먼저 맞는 벽이 달라집니다.

### 실행

1. Unity Hub에서 이 저장소의 루트(`Assets`, `Packages`, `ProjectSettings`가 있는 폴더)를 추가합니다. 제작 버전은 **6000.7.1f1**입니다.
2. 패키지 임포트가 끝나면 `Assets/RuneSmash.unity`를 열고 Play를 누릅니다. 성채와 새총은 플레이 중 생성됩니다. 별도 MCP나 AI 플러그인은 필요하지 않습니다.
3. 화면을 클릭하거나 Space를 눌러 시작합니다. 첫 스테이지는 베기를 무제한으로 쓸 수 있습니다. 코어가 깨지면 Space로 다음 스테이지에 진입합니다.
4. Windows 실행 파일은 File → Build Profiles에서 Windows를 선택하고 현재 씬이 포함됐는지 확인한 뒤 Build로 만듭니다. 빌드 출력 폴더 전체를 함께 보관합니다.

### 조작

| 입력 | 동작 |
|---|---|
| 오른쪽 드래그 / 휠 | 디오라마 중심 자유 회전 / 확대·축소 |
| 왼쪽 드래그 | 눈앞의 구조물을 베기. 2단계부터 15마나 |
| 2단계부터 평평한 바닥을 0.5초 누른 후 당겨 놓기 | 그 자리에 새총을 세워 반대 방향으로 창을 발사합니다. 위력과 관계없이 20마나입니다. |
| 2단계부터 블록을 짧게 클릭 | 폭탄 설치 30마나. 같은 자리에서 최대 두 번 강화하며 각 15마나가 듭니다. 마지막 강화부터 3초 뒤에 터집니다. |
| Esc / R | 조준 취소 / 현재 스테이지 재시작 |

새총은 성벽 앞의 빈 잔디에 설치해 보세요. 화살표는 위력, 점선은 약한 중력을 받는 창의 경로, 십자선은 첫 충돌 블록의 예상 탄착점입니다. 당기지 않고 놓으면 마나를 쓰지 않습니다.

### 모델과 개발 검증

- [새총과 창의 3D 모델](Models/RuneFork.glb)은 완전히 당긴 자세입니다. `Assets/Resources/RuneFork.json`에는 프레임·창·주머니의 메시가 있습니다. 게임에서 고무줄은 두 갈래 끝점과 주머니를 연결해 매 프레임 변형합니다.
- 메시를 다시 만들 때만 Python과 NumPy가 필요합니다. 저장소 루트에서 `python Models/forge.py`를 실행합니다. 플레이와 빌드에는 필요하지 않습니다.
- Unity 에디터 실행 파일에 `-batchmode -projectPath "<저장소 절대 경로>" -executeMethod Studio.Smoke -logFile "<로그 절대 경로>"`를 넘겨 전용 테스트를 실행할 수 있습니다. 테스트는 기본 씬을 다시 생성하고 검증 후 에디터를 종료합니다. 수동 편집이 있는 경우 별도 사본에서 실행하세요.
- Codex로 오빗 카메라, 절단면 분할, 발사 궤적 예측과 실제 첫 충돌 비교, 고무줄 변형과 폭탄 타이머 검증을 구현했습니다.

### 사용 자료

성채와 새총은 직접 생성한 모델입니다. Unity 기본 도형과 PhysX는 [Unity Editor](https://unity.com/download)의 [Unity 이용 조건](https://unity.com/legal/terms-of-service)에 따라 사용합니다. [URP](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.7/manual/index.html)는 렌더링, [Input System](https://docs.unity3d.com/Packages/com.unity.inputsystem@latest)은 입력 패키지 의존성으로 포함됩니다. 두 패키지는 [Unity Companion License](https://unity.com/legal/licenses/unity-companion-license)를 따릅니다. 실제 마우스 판정에는 Unity 기본 Input API를 사용합니다. 모델 생성 도구는 [NumPy](https://numpy.org/)의 [BSD 3-Clause 라이선스](https://numpy.org/doc/stable/license.html)를 따르는 배열 연산을 사용합니다.
