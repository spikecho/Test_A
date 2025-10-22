using UnityEngine;

/// <summary>
/// 터널 내 장애물 스크립트
/// </summary>
[RequireComponent(typeof(Collider))]
public class Obstacle : MonoBehaviour
{
    [Header("Obstacle Settings")]
    [SerializeField] private ObstacleType obstacleType = ObstacleType.Static;
    [SerializeField] private int damageAmount = 1;
    [SerializeField] private bool destroyOnHit = false;

    [Header("Movement Settings")]
    [SerializeField] private bool enableMovement = false;
    [SerializeField] private Vector3 movementRange = new Vector3(2f, 0f, 0f);
    [SerializeField] private float movementSpeed = 2f;
    [SerializeField] private MovementPattern movementPattern = MovementPattern.Oscillate;

    [Header("Rotation Settings")]
    [SerializeField] private bool enableRotation = true;
    [SerializeField] private Vector3 rotationAxis = Vector3.up;
    [SerializeField] private float rotationSpeed = 50f;

    [Header("Visual Settings")]
    [SerializeField] private Color obstacleColor = Color.red;
    [SerializeField] private bool enableWarning = true;
    [SerializeField] private float warningDistance = 10f;

    [Header("Audio")]
    [SerializeField] private AudioClip hitSound;

    private Vector3 startPosition;
    private float movementOffset;
    private Renderer objRenderer;
    private Material obstacleMaterial;
    private bool hasBeenHit = false;

    public enum ObstacleType
    {
        Static,
        Moving,
        Rotating,
        Hazard
    }

    public enum MovementPattern
    {
        Oscillate,
        Circular,
        Random
    }

    void Start()
    {
        startPosition = transform.position;
        movementOffset = Random.Range(0f, Mathf.PI * 2f);

        // 콜라이더 설정
        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            collider.isTrigger = true;
        }

        // 머티리얼 설정
        objRenderer = GetComponent<Renderer>();
        if (objRenderer != null)
        {
            SetupMaterial();
        }

        // 태그 설정
        if (string.IsNullOrEmpty(gameObject.tag))
        {
            gameObject.tag = "Obstacle";
        }
    }

    void Update()
    {
        if (enableRotation)
        {
            HandleRotation();
        }

        if (enableMovement)
        {
            HandleMovement();
        }

        if (enableWarning)
        {
            UpdateWarning();
        }
    }

    /// <summary>
    /// 머티리얼 설정
    /// </summary>
    private void SetupMaterial()
    {
        obstacleMaterial = new Material(objRenderer.material);
        obstacleMaterial.color = obstacleColor;
        objRenderer.material = obstacleMaterial;
    }

    /// <summary>
    /// 회전 처리
    /// </summary>
    private void HandleRotation()
    {
        transform.Rotate(rotationAxis.normalized, rotationSpeed * Time.deltaTime);
    }

    /// <summary>
    /// 움직임 처리
    /// </summary>
    private void HandleMovement()
    {
        switch (movementPattern)
        {
            case MovementPattern.Oscillate:
                MoveOscillate();
                break;
            case MovementPattern.Circular:
                MoveCircular();
                break;
            case MovementPattern.Random:
                MoveRandom();
                break;
        }
    }

    /// <summary>
    /// 진동 움직임
    /// </summary>
    private void MoveOscillate()
    {
        float xOffset = Mathf.Sin((Time.time + movementOffset) * movementSpeed) * movementRange.x;
        float yOffset = Mathf.Cos((Time.time + movementOffset) * movementSpeed) * movementRange.y;
        float zOffset = Mathf.Sin((Time.time + movementOffset) * movementSpeed * 0.5f) * movementRange.z;

        transform.position = startPosition + new Vector3(xOffset, yOffset, zOffset);
    }

    /// <summary>
    /// 원형 움직임
    /// </summary>
    private void MoveCircular()
    {
        float angle = (Time.time + movementOffset) * movementSpeed;
        float xOffset = Mathf.Cos(angle) * movementRange.x;
        float yOffset = Mathf.Sin(angle) * movementRange.y;

        transform.position = startPosition + new Vector3(xOffset, yOffset, 0f);
    }

    /// <summary>
    /// 랜덤 움직임
    /// </summary>
    private void MoveRandom()
    {
        // Perlin noise를 사용한 부드러운 랜덤 움직임
        float xNoise = Mathf.PerlinNoise(Time.time * movementSpeed, 0f) * 2f - 1f;
        float yNoise = Mathf.PerlinNoise(0f, Time.time * movementSpeed) * 2f - 1f;

        float xOffset = xNoise * movementRange.x;
        float yOffset = yNoise * movementRange.y;

        transform.position = Vector3.Lerp(
            transform.position,
            startPosition + new Vector3(xOffset, yOffset, 0f),
            Time.deltaTime * 2f
        );
    }

    /// <summary>
    /// 경고 표시 업데이트
    /// </summary>
    private void UpdateWarning()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null || obstacleMaterial == null)
            return;

        float distance = Vector3.Distance(transform.position, player.transform.position);

        if (distance < warningDistance)
        {
            // 거리에 따라 색상 강조
            float intensity = 1f - (distance / warningDistance);
            Color warningColor = Color.Lerp(obstacleColor, Color.white, intensity * 0.5f);
            obstacleMaterial.color = warningColor;

            // 발광 효과
            if (intensity > 0.5f)
            {
                obstacleMaterial.EnableKeyword("_EMISSION");
                obstacleMaterial.SetColor("_EmissionColor", obstacleColor * intensity);
            }
        }
        else
        {
            obstacleMaterial.color = obstacleColor;
        }
    }

    /// <summary>
    /// 충돌 처리
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasBeenHit)
        {
            HandleHit(other.gameObject);
        }
    }

    /// <summary>
    /// 충돌 처리
    /// </summary>
    private void HandleHit(GameObject player)
    {
        hasBeenHit = true;

        // 사운드 재생
        if (hitSound != null)
        {
            AudioSource.PlayClipAtPoint(hitSound, transform.position);
        }

        // 충돌 효과
        CreateHitEffect();

        // GameManager에 알림
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnCarCrash();
        }

        // CarController에 영향
        CarController carController = player.GetComponent<CarController>();
        if (carController != null)
        {
            float currentSpeed = carController.GetCurrentSpeed();
            carController.SetSpeed(currentSpeed * 0.5f);
        }

        // 파괴 여부
        if (destroyOnHit)
        {
            Destroy(gameObject, 0.1f);
        }
        else
        {
            // 일정 시간 후 다시 충돌 가능
            Invoke(nameof(ResetHit), 1f);
        }
    }

    /// <summary>
    /// 충돌 상태 초기화
    /// </summary>
    private void ResetHit()
    {
        hasBeenHit = false;
    }

    /// <summary>
    /// 충돌 이펙트 생성
    /// </summary>
    private void CreateHitEffect()
    {
        GameObject effectObj = new GameObject("HitEffect");
        effectObj.transform.position = transform.position;

        ParticleSystem ps = effectObj.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startColor = Color.red;
        main.startSize = 0.3f;
        main.startLifetime = 0.5f;
        main.startSpeed = 5f;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 15) });

        Destroy(effectObj, 2f);
    }

    /// <summary>
    /// 장애물 타입 설정
    /// </summary>
    public void SetObstacleType(ObstacleType type)
    {
        obstacleType = type;

        // 타입에 따라 설정 조정
        switch (type)
        {
            case ObstacleType.Static:
                enableMovement = false;
                enableRotation = false;
                break;
            case ObstacleType.Moving:
                enableMovement = true;
                enableRotation = false;
                break;
            case ObstacleType.Rotating:
                enableMovement = false;
                enableRotation = true;
                break;
            case ObstacleType.Hazard:
                enableMovement = true;
                enableRotation = true;
                obstacleColor = Color.magenta;
                break;
        }

        if (objRenderer != null)
        {
            SetupMaterial();
        }
    }

    void OnDrawGizmos()
    {
        // 에디터에서 장애물 범위 시각화
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.5f);

        if (enableMovement && Application.isPlaying)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(startPosition, movementRange * 2f);
        }

        if (enableWarning)
        {
            Gizmos.color = new Color(1f, 1f, 0f, 0.2f);
            Gizmos.DrawWireSphere(transform.position, warningDistance);
        }
    }
}
