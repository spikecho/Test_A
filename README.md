# Unity 터널 자동차 주행 시뮬레이터

Unity 엔진을 사용한 3D 터널 자동차 주행 시뮬레이터 게임입니다. 프로시저럴하게 생성되는 무한 터널을 통과하며 장애물을 피하고 높은 점수를 획득하는 것이 목표입니다.

## 주요 기능

- **프로시저럴 터널 생성**: 무한하게 생성되는 터널 세그먼트
- **부드러운 자동차 제어**: WASD 또는 방향키를 사용한 직관적인 조작
- **동적 카메라**: 속도에 따라 FOV가 변하는 몰입감 있는 카메라
- **점수 시스템**: 거리, 생존 시간, 파워업 수집에 따른 점수 획득
- **장애물 시스템**: 다양한 유형의 장애물 (정적, 움직임, 회전)
- **파워업**: 속도 부스트, 점수 배율, 실드 등
- **게임 상태 관리**: 메뉴, 플레이, 일시정지, 게임오버 상태

## 프로젝트 구조

```
Test_A/
├── Assets/
│   ├── Scripts/
│   │   ├── CarController.cs       # 자동차 제어
│   │   ├── TunnelGenerator.cs     # 터널 생성
│   │   ├── CameraFollow.cs        # 카메라 추적
│   │   ├── GameManager.cs         # 게임 관리
│   │   ├── PowerUp.cs             # 파워업 아이템
│   │   └── Obstacle.cs            # 장애물
│   ├── Scenes/
│   ├── Materials/
│   ├── Prefabs/
│   └── Resources/
└── README.md
```

## 설치 및 설정

### 필요 조건

- Unity 2020.3 LTS 이상
- Unity Hub (권장)

### Unity 프로젝트 생성

1. Unity Hub를 실행합니다
2. "New Project" 클릭
3. "3D" 템플릿 선택
4. Project Name: "TunnelCarSimulator"
5. Location: 이 저장소의 경로 선택
6. "Create Project" 클릭

### 프로젝트 설정

프로젝트를 열었다면, 이미 생성된 스크립트 파일들을 사용할 수 있습니다.

## 씬 설정 가이드

### 1. 기본 씬 설정

1. **빈 씬 생성**
   - File > New Scene
   - Save As: `Assets/Scenes/MainGame.unity`

### 2. 게임 오브젝트 생성

#### GameManager 설정

1. 빈 게임 오브젝트 생성: `GameObject > Create Empty`
2. 이름을 "GameManager"로 변경
3. `GameManager.cs` 스크립트 추가

#### Player (자동차) 설정

1. 3D Object 생성: `GameObject > 3D Object > Cube` 또는 커스텀 자동차 모델
2. 이름을 "Player"로 변경
3. Tag를 "Player"로 설정
4. Transform 설정:
   - Position: (0, 0, 0)
   - Rotation: (0, 0, 0)
   - Scale: (1, 0.5, 2) - 자동차 형태
5. 컴포넌트 추가:
   - `CarController.cs` 스크립트 추가
   - Rigidbody 추가 (스크립트가 자동으로 추가하지만 수동 설정 가능)

#### Camera 설정

1. Main Camera 선택
2. `CameraFollow.cs` 스크립트 추가
3. Target 필드에 Player 오브젝트 드래그
4. 설정 조정:
   - Offset: (0, 2, -6)
   - Follow Speed: 10
   - Enable Shake: 체크

#### TunnelGenerator 설정

1. 빈 게임 오브젝트 생성
2. 이름을 "TunnelGenerator"로 변경
3. `TunnelGenerator.cs` 스크립트 추가
4. Player Transform 필드에 Player 오브젝트 드래그
5. 설정:
   - Active Segments: 10
   - Segment Length: 20
   - Tunnel Radius: 5

### 3. 프리팹 생성 (선택사항)

#### 터널 세그먼트 프리팹

1. 3D Object > Cylinder 생성
2. 회전: (0, 0, 90)
3. 스케일: (10, 10, 10)
4. Prefabs 폴더로 드래그하여 프리팹 생성
5. TunnelGenerator의 Tunnel Segment Prefab 필드에 할당

#### 장애물 프리팹

1. 3D Object > Cube/Sphere 생성
2. 스케일 조정 (예: (1, 1, 1))
3. 색상 변경 (빨간색)
4. `Obstacle.cs` 스크립트 추가
5. Tag를 "Obstacle"로 설정
6. Prefabs 폴더로 드래그
7. TunnelGenerator의 Obstacle Prefabs 배열에 추가

#### 파워업 프리팹

1. 3D Object > Sphere 생성
2. 스케일: (0.5, 0.5, 0.5)
3. `PowerUp.cs` 스크립트 추가
4. Tag를 "PowerUp"으로 설정
5. Prefabs 폴더로 드래그

## 게임 조작

### 기본 조작

- **W / ↑**: 가속
- **S / ↓**: 감속
- **A / ←**: 왼쪽 이동
- **D / →**: 오른쪽 이동
- **Space**: 게임 시작 (메뉴에서)
- **ESC**: 일시정지/재개
- **R**: 재시작

### 카메라 시점

- 카메라는 자동으로 자동차를 따라갑니다
- 속도가 빨라질수록 FOV가 증가하여 속도감을 제공합니다

## 스크립트 상세 설명

### CarController.cs

자동차의 움직임을 제어하는 메인 컨트롤러입니다.

**주요 기능:**
- 전진/후진 속도 조절
- 좌우/상하 움직임
- 터널 범위 내 위치 제한
- 기울임 효과 (시각적 피드백)
- 충돌 감지 및 처리

**주요 파라미터:**
- `forwardSpeed`: 기본 전진 속도 (기본값: 20)
- `maxForwardSpeed`: 최대 속도 (기본값: 40)
- `horizontalSpeed`: 좌우 이동 속도 (기본값: 10)
- `maxHorizontalOffset`: 최대 좌우 이동 범위 (기본값: 3)

### TunnelGenerator.cs

무한 터널을 프로시저럴하게 생성합니다.

**주요 기능:**
- 세그먼트 기반 터널 생성
- 동적 세그먼트 추가/제거
- 터널 커브 효과
- 장애물 자동 배치
- 시각적 터널 링 생성

**주요 파라미터:**
- `activeSegments`: 활성 세그먼트 수 (기본값: 10)
- `segmentLength`: 각 세그먼트 길이 (기본값: 20)
- `tunnelRadius`: 터널 반경 (기본값: 5)
- `enableCurves`: 터널 커브 활성화
- `obstacleSpawnChance`: 장애물 생성 확률 (0-1)

### CameraFollow.cs

플레이어를 부드럽게 따라가는 카메라 컨트롤러입니다.

**주요 기능:**
- 부드러운 위치 추적
- 부드러운 회전 추적
- 속도 기반 FOV 조정
- 카메라 흔들림 효과
- 자동 타겟 찾기

**주요 파라미터:**
- `offset`: 카메라 오프셋 (기본값: (0, 2, -6))
- `followSpeed`: 추적 속도 (기본값: 10)
- `dynamicFOV`: 동적 FOV 활성화
- `baseFOV`: 기본 FOV (기본값: 60)

### GameManager.cs

게임 전체 상태를 관리하는 싱글톤 매니저입니다.

**주요 기능:**
- 게임 상태 관리 (메뉴, 플레이, 일시정지, 게임오버)
- 점수 시스템
- 충돌 카운트
- 생존 시간 추적
- 난이도 조정
- 간단한 UI 표시

**게임 상태:**
- `Menu`: 게임 시작 대기
- `Playing`: 게임 진행 중
- `Paused`: 일시정지
- `GameOver`: 게임 종료

### PowerUp.cs

파워업 아이템 스크립트입니다.

**파워업 타입:**
- `SpeedBoost`: 속도 증가
- `ScoreMultiplier`: 점수 배율 증가
- `Shield`: 보호막 (구현 예정)

**주요 기능:**
- 회전 애니메이션
- 위아래 움직임 (bobbing)
- 발광 효과
- 수집 시 파티클 효과

### Obstacle.cs

장애물 스크립트입니다.

**장애물 타입:**
- `Static`: 정적 장애물
- `Moving`: 움직이는 장애물
- `Rotating`: 회전하는 장애물
- `Hazard`: 위험한 장애물 (움직임 + 회전)

**움직임 패턴:**
- `Oscillate`: 진동 움직임
- `Circular`: 원형 움직임
- `Random`: 랜덤 움직임 (Perlin Noise)

**주요 기능:**
- 다양한 움직임 패턴
- 회전 효과
- 경고 시스템 (플레이어 접근 시)
- 충돌 효과

## 게임플레이 팁

1. **속도 관리**: 너무 빠르면 제어가 어려우므로 적절한 속도 유지
2. **미리 보기**: 앞을 미리 보고 장애물 위치 파악
3. **부드러운 조작**: 급격한 방향 전환보다 부드러운 조작이 유리
4. **파워업 수집**: 파워업은 점수 획득의 주요 수단
5. **중앙 유지**: 가능한 터널 중앙에 위치하여 회피 공간 확보

## 커스터마이징

### 새로운 장애물 추가

1. 3D 모델 생성 또는 임포트
2. `Obstacle.cs` 스크립트 추가
3. Obstacle Type 설정
4. 프리팹으로 저장
5. TunnelGenerator의 Obstacle Prefabs에 추가

### 터널 모양 변경

`TunnelGenerator.cs`의 `CreateDefaultTunnelSegment()` 메서드를 수정하여 다양한 터널 형태 구현 가능:
- 사각형 터널
- 육각형 터널
- 불규칙한 형태의 터널

### 난이도 조정

`GameManager.cs`의 `UpdateDifficulty()` 메서드를 수정하여:
- 시간에 따른 속도 증가
- 장애물 밀도 증가
- 터널 반경 감소

## 개발 로드맵

### 완료된 기능
- [x] 기본 자동차 제어
- [x] 프로시저럴 터널 생성
- [x] 카메라 시스템
- [x] 점수 시스템
- [x] 장애물 시스템
- [x] 파워업 시스템

### 예정된 기능
- [ ] UI 시스템 (Canvas 기반)
- [ ] 사운드 시스템
- [ ] 파티클 효과 개선
- [ ] 멀티플레이어 모드
- [ ] 리더보드
- [ ] 다양한 자동차 모델
- [ ] 업적 시스템
- [ ] 모바일 지원

## 문제 해결

### 자동차가 터널을 통과하지 못함
- CarController의 `maxHorizontalOffset`과 `maxVerticalOffset` 값 조정
- TunnelGenerator의 `tunnelRadius` 값 확인

### 세그먼트가 제대로 생성되지 않음
- TunnelGenerator의 Player Transform이 할당되었는지 확인
- `segmentGenerationDistance` 값 조정

### 카메라가 이상하게 움직임
- CameraFollow의 `followSpeed`와 `rotationSpeed` 값 조정
- Target이 올바르게 할당되었는지 확인

### 충돌이 감지되지 않음
- Player와 Obstacle에 Collider가 있는지 확인
- Obstacle의 Collider가 Trigger로 설정되었는지 확인
- Tag가 올바르게 설정되었는지 확인

## 성능 최적화

### 권장 설정
- Active Segments: 10-15
- Object Pooling 사용 (고급 기능)
- LOD (Level of Detail) 적용
- 카메라 Culling Distance 설정

## 라이센스

MIT License - 자유롭게 사용, 수정, 배포 가능합니다.

## 기여

버그 리포트, 기능 제안, Pull Request를 환영합니다!

## 제작자

Unity 터널 자동차 주행 시뮬레이터
- 2025년 제작

## 참고 자료

- [Unity Documentation](https://docs.unity3d.com/)
- [Unity Scripting Reference](https://docs.unity3d.com/ScriptReference/)
- [Procedural Generation in Unity](https://unity.com/how-to/procedural-generation)

---

**즐거운 게임 개발 되세요!**
