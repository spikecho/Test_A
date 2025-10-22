using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 게임 전체 상태를 관리하는 싱글톤 매니저
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    [SerializeField] private float gameSpeed = 1f;
    [SerializeField] private bool isPaused = false;

    [Header("Score System")]
    [SerializeField] private float score = 0f;
    [SerializeField] private float scoreMultiplier = 1f;
    [SerializeField] private float distanceScore = 0f;
    [SerializeField] private int crashCount = 0;

    [Header("Game State")]
    [SerializeField] private GameState currentState = GameState.Menu;
    [SerializeField] private float survivalTime = 0f;

    [Header("References")]
    [SerializeField] private CarController carController;
    [SerializeField] private TunnelGenerator tunnelGenerator;
    [SerializeField] private CameraFollow cameraFollow;

    // 이벤트
    public delegate void GameStateChanged(GameState newState);
    public event GameStateChanged OnGameStateChanged;

    public delegate void ScoreChanged(float newScore);
    public event ScoreChanged OnScoreChanged;

    public enum GameState
    {
        Menu,
        Playing,
        Paused,
        GameOver
    }

    void Awake()
    {
        // 싱글톤 패턴 구현
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        InitializeGame();
    }

    void Update()
    {
        if (currentState == GameState.Playing)
        {
            UpdateGameplay();
        }

        HandleInput();
    }

    /// <summary>
    /// 게임 초기화
    /// </summary>
    private void InitializeGame()
    {
        // 컴포넌트 자동 찾기
        if (carController == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                carController = player.GetComponent<CarController>();
            }
        }

        if (tunnelGenerator == null)
        {
            tunnelGenerator = FindObjectOfType<TunnelGenerator>();
        }

        if (cameraFollow == null)
        {
            cameraFollow = Camera.main?.GetComponent<CameraFollow>();
        }

        ResetGameStats();
    }

    /// <summary>
    /// 게임플레이 업데이트
    /// </summary>
    private void UpdateGameplay()
    {
        survivalTime += Time.deltaTime;

        // 거리에 따른 점수 증가
        if (carController != null)
        {
            float distance = carController.GetCurrentSpeed() * Time.deltaTime;
            distanceScore += distance;
            AddScore(distance * scoreMultiplier * 0.1f);
        }

        // 시간이 지날수록 난이도 증가 (선택적)
        UpdateDifficulty();
    }

    /// <summary>
    /// 난이도 조정
    /// </summary>
    private void UpdateDifficulty()
    {
        // 시간에 따라 점수 배율 증가
        scoreMultiplier = 1f + (survivalTime / 60f) * 0.5f;
    }

    /// <summary>
    /// 입력 처리
    /// </summary>
    private void HandleInput()
    {
        // ESC 키로 일시정지/재개
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (currentState == GameState.Playing)
            {
                PauseGame();
            }
            else if (currentState == GameState.Paused)
            {
                ResumeGame();
            }
        }

        // R 키로 재시작
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }

        // 스페이스바로 게임 시작
        if (Input.GetKeyDown(KeyCode.Space) && currentState == GameState.Menu)
        {
            StartGame();
        }
    }

    /// <summary>
    /// 게임 시작
    /// </summary>
    public void StartGame()
    {
        ChangeGameState(GameState.Playing);
        ResetGameStats();
        Time.timeScale = gameSpeed;

        Debug.Log("Game Started!");
    }

    /// <summary>
    /// 게임 일시정지
    /// </summary>
    public void PauseGame()
    {
        ChangeGameState(GameState.Paused);
        Time.timeScale = 0f;
        isPaused = true;

        Debug.Log("Game Paused");
    }

    /// <summary>
    /// 게임 재개
    /// </summary>
    public void ResumeGame()
    {
        ChangeGameState(GameState.Playing);
        Time.timeScale = gameSpeed;
        isPaused = false;

        Debug.Log("Game Resumed");
    }

    /// <summary>
    /// 게임 오버
    /// </summary>
    public void GameOver()
    {
        ChangeGameState(GameState.GameOver);
        Time.timeScale = 0f;

        Debug.Log($"Game Over! Final Score: {score:F0}, Survival Time: {survivalTime:F1}s, Crashes: {crashCount}");
    }

    /// <summary>
    /// 게임 재시작
    /// </summary>
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        StartGame();
    }

    /// <summary>
    /// 게임 상태 변경
    /// </summary>
    private void ChangeGameState(GameState newState)
    {
        currentState = newState;
        OnGameStateChanged?.Invoke(newState);
    }

    /// <summary>
    /// 게임 통계 초기화
    /// </summary>
    private void ResetGameStats()
    {
        score = 0f;
        distanceScore = 0f;
        scoreMultiplier = 1f;
        survivalTime = 0f;
        crashCount = 0;
    }

    /// <summary>
    /// 점수 추가
    /// </summary>
    public void AddScore(float points)
    {
        score += points;
        OnScoreChanged?.Invoke(score);
    }

    /// <summary>
    /// 충돌 이벤트 처리
    /// </summary>
    public void OnCarCrash()
    {
        crashCount++;

        // 카메라 흔들림 효과
        if (cameraFollow != null)
        {
            cameraFollow.TriggerShake(0.5f, 0.3f);
        }

        // 점수 감점
        AddScore(-50f);

        Debug.Log($"Crash #{crashCount}! Score penalty: -50");

        // 3번 충돌 시 게임 오버 (선택적)
        if (crashCount >= 3)
        {
            GameOver();
        }
    }

    /// <summary>
    /// 파워업 획득
    /// </summary>
    public void OnPowerUpCollected(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.SpeedBoost:
                AddScore(100f);
                break;
            case PowerUpType.ScoreMultiplier:
                scoreMultiplier += 0.5f;
                AddScore(50f);
                break;
            case PowerUpType.Shield:
                AddScore(75f);
                break;
        }

        Debug.Log($"PowerUp Collected: {type}");
    }

    // Getter 메서드들
    public float GetScore() => score;
    public float GetSurvivalTime() => survivalTime;
    public int GetCrashCount() => crashCount;
    public GameState GetCurrentState() => currentState;
    public bool IsPaused() => isPaused;
    public float GetScoreMultiplier() => scoreMultiplier;
    public float GetDistanceScore() => distanceScore;

    void OnGUI()
    {
        // 간단한 UI 표시 (디버그/테스트용)
        if (currentState == GameState.Playing || currentState == GameState.Paused)
        {
            GUI.Label(new Rect(10, 10, 300, 30), $"Score: {score:F0}");
            GUI.Label(new Rect(10, 40, 300, 30), $"Distance: {distanceScore:F1}m");
            GUI.Label(new Rect(10, 70, 300, 30), $"Time: {survivalTime:F1}s");
            GUI.Label(new Rect(10, 100, 300, 30), $"Multiplier: x{scoreMultiplier:F1}");
            GUI.Label(new Rect(10, 130, 300, 30), $"Crashes: {crashCount}");

            if (isPaused)
            {
                GUI.Label(new Rect(Screen.width / 2 - 50, Screen.height / 2, 100, 30), "PAUSED");
            }
        }
        else if (currentState == GameState.Menu)
        {
            GUI.Label(new Rect(Screen.width / 2 - 100, Screen.height / 2 - 50, 200, 30), "Press SPACE to Start");
            GUI.Label(new Rect(Screen.width / 2 - 100, Screen.height / 2, 200, 30), "WASD/Arrows to Move");
        }
        else if (currentState == GameState.GameOver)
        {
            GUI.Label(new Rect(Screen.width / 2 - 100, Screen.height / 2 - 80, 200, 30), "GAME OVER");
            GUI.Label(new Rect(Screen.width / 2 - 100, Screen.height / 2 - 50, 200, 30), $"Final Score: {score:F0}");
            GUI.Label(new Rect(Screen.width / 2 - 100, Screen.height / 2 - 20, 200, 30), $"Time: {survivalTime:F1}s");
            GUI.Label(new Rect(Screen.width / 2 - 100, Screen.height / 2 + 10, 200, 30), "Press R to Restart");
        }
    }
}

/// <summary>
/// 파워업 타입 열거형
/// </summary>
public enum PowerUpType
{
    SpeedBoost,
    ScoreMultiplier,
    Shield
}
