using UnityEngine;

/// <summary>
/// 터널 내에서 자동차의 움직임을 제어하는 컨트롤러
/// </summary>
public class CarController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float forwardSpeed = 20f;
    [SerializeField] private float maxForwardSpeed = 40f;
    [SerializeField] private float acceleration = 5f;
    [SerializeField] private float deceleration = 10f;

    [Header("Steering Settings")]
    [SerializeField] private float horizontalSpeed = 10f;
    [SerializeField] private float maxHorizontalOffset = 3f;
    [SerializeField] private float verticalSpeed = 8f;
    [SerializeField] private float maxVerticalOffset = 2.5f;

    [Header("Visual Settings")]
    [SerializeField] private float tiltAmount = 15f;
    [SerializeField] private float tiltSpeed = 3f;

    private Rigidbody rb;
    private float currentSpeed;
    private float horizontalInput;
    private float verticalInput;
    private Vector3 initialPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }

        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        currentSpeed = forwardSpeed;
        initialPosition = transform.position;
    }

    void Update()
    {
        GetInput();
        HandleVisualTilt();
    }

    void FixedUpdate()
    {
        HandleMovement();
        LimitPosition();
    }

    /// <summary>
    /// 플레이어 입력 받기
    /// </summary>
    private void GetInput()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        // 가속/감속 처리
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            currentSpeed += acceleration * Time.deltaTime;
        }
        else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            currentSpeed -= deceleration * Time.deltaTime;
        }
        else
        {
            // 기본 속도로 서서히 복귀
            currentSpeed = Mathf.Lerp(currentSpeed, forwardSpeed, Time.deltaTime * 2f);
        }

        currentSpeed = Mathf.Clamp(currentSpeed, forwardSpeed * 0.3f, maxForwardSpeed);
    }

    /// <summary>
    /// 자동차 움직임 처리
    /// </summary>
    private void HandleMovement()
    {
        // 전진 움직임 (Z축)
        Vector3 forwardMovement = transform.forward * currentSpeed;

        // 좌우 움직임 (X축)
        Vector3 horizontalMovement = transform.right * horizontalInput * horizontalSpeed;

        // 상하 움직임 (Y축)
        Vector3 verticalMovement = transform.up * verticalInput * verticalSpeed;

        // 최종 속도 적용
        rb.velocity = forwardMovement + horizontalMovement + verticalMovement;
    }

    /// <summary>
    /// 터널 범위 내로 위치 제한
    /// </summary>
    private void LimitPosition()
    {
        Vector3 clampedPosition = transform.position;

        // 로컬 위치를 기준으로 제한
        Vector3 localPos = transform.localPosition;
        localPos.x = Mathf.Clamp(localPos.x, -maxHorizontalOffset, maxHorizontalOffset);
        localPos.y = Mathf.Clamp(localPos.y, -maxVerticalOffset, maxVerticalOffset);
        transform.localPosition = localPos;
    }

    /// <summary>
    /// 자동차 기울임 효과 (시각적 피드백)
    /// </summary>
    private void HandleVisualTilt()
    {
        float targetZRotation = -horizontalInput * tiltAmount;
        float targetXRotation = verticalInput * tiltAmount * 0.5f;

        Quaternion targetRotation = Quaternion.Euler(targetXRotation, 0f, targetZRotation);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRotation, Time.deltaTime * tiltSpeed);
    }

    /// <summary>
    /// 현재 속도 반환 (다른 스크립트에서 사용)
    /// </summary>
    public float GetCurrentSpeed()
    {
        return currentSpeed;
    }

    /// <summary>
    /// 속도 설정
    /// </summary>
    public void SetSpeed(float speed)
    {
        currentSpeed = Mathf.Clamp(speed, 0f, maxForwardSpeed);
    }

    /// <summary>
    /// 충돌 처리
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            HandleObstacleCollision(other);
        }
        else if (other.CompareTag("PowerUp"))
        {
            HandlePowerUpCollision(other);
        }
    }

    private void HandleObstacleCollision(Collider obstacle)
    {
        Debug.Log("Obstacle Hit! Reducing speed...");
        currentSpeed *= 0.5f;

        // GameManager에 충돌 이벤트 전달
        GameManager.Instance?.OnCarCrash();
    }

    private void HandlePowerUpCollision(Collider powerUp)
    {
        Debug.Log("PowerUp Collected!");
        Destroy(powerUp.gameObject);

        // 속도 증가 효과
        currentSpeed = Mathf.Min(currentSpeed * 1.2f, maxForwardSpeed);
    }
}
