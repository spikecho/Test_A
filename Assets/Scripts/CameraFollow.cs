using UnityEngine;

/// <summary>
/// 플레이어 자동차를 부드럽게 따라가는 카메라 컨트롤러
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Target Settings")]
    [SerializeField] private Transform target;
    [SerializeField] private bool autoFindTarget = true;

    [Header("Camera Position")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 2f, -6f);
    [SerializeField] private float followSpeed = 10f;
    [SerializeField] private float rotationSpeed = 5f;

    [Header("Look Settings")]
    [SerializeField] private Vector3 lookAtOffset = new Vector3(0f, 0f, 3f);
    [SerializeField] private bool smoothLookAt = true;

    [Header("Camera Shake")]
    [SerializeField] private bool enableShake = true;
    [SerializeField] private float shakeIntensity = 0.1f;
    [SerializeField] private float shakeSpeed = 1f;

    [Header("Dynamic Camera")]
    [SerializeField] private bool dynamicFOV = true;
    [SerializeField] private float baseFOV = 60f;
    [SerializeField] private float maxFOV = 80f;
    [SerializeField] private float fovSpeed = 2f;

    private Camera cam;
    private Vector3 currentVelocity;
    private CarController carController;
    private float shakeOffset;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            cam = gameObject.AddComponent<Camera>();
        }

        // 타겟 자동 찾기
        if (autoFindTarget && target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
                carController = player.GetComponent<CarController>();
            }
        }
        else if (target != null)
        {
            carController = target.GetComponent<CarController>();
        }

        if (target == null)
        {
            Debug.LogWarning("CameraFollow: No target assigned or found!");
        }
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        UpdateCameraPosition();
        UpdateCameraRotation();
        UpdateDynamicFOV();
    }

    /// <summary>
    /// 카메라 위치 업데이트
    /// </summary>
    private void UpdateCameraPosition()
    {
        // 목표 위치 계산 (타겟의 로컬 좌표계 기준)
        Vector3 desiredPosition = target.position + target.TransformDirection(offset);

        // 카메라 흔들림 효과
        if (enableShake && carController != null)
        {
            float speedFactor = carController.GetCurrentSpeed() / 40f;
            shakeOffset += Time.deltaTime * shakeSpeed;

            Vector3 shake = new Vector3(
                Mathf.Sin(shakeOffset * 1.3f) * shakeIntensity * speedFactor,
                Mathf.Sin(shakeOffset * 1.7f) * shakeIntensity * speedFactor,
                0f
            );

            desiredPosition += shake;
        }

        // 부드러운 이동
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref currentVelocity,
            1f / followSpeed
        );
    }

    /// <summary>
    /// 카메라 회전 업데이트
    /// </summary>
    private void UpdateCameraRotation()
    {
        // 바라볼 위치 계산
        Vector3 lookAtPosition = target.position + target.TransformDirection(lookAtOffset);

        if (smoothLookAt)
        {
            // 부드러운 회전
            Quaternion targetRotation = Quaternion.LookRotation(lookAtPosition - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
        }
        else
        {
            // 즉시 회전
            transform.LookAt(lookAtPosition);
        }
    }

    /// <summary>
    /// 속도에 따른 동적 FOV 조정
    /// </summary>
    private void UpdateDynamicFOV()
    {
        if (!dynamicFOV || carController == null || cam == null)
            return;

        // 현재 속도에 따라 FOV 조정
        float speedFactor = carController.GetCurrentSpeed() / 40f;
        float targetFOV = Mathf.Lerp(baseFOV, maxFOV, speedFactor);

        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, Time.deltaTime * fovSpeed);
    }

    /// <summary>
    /// 카메라 흔들림 트리거 (충돌 시 사용)
    /// </summary>
    public void TriggerShake(float intensity = 1f, float duration = 0.3f)
    {
        StartCoroutine(ShakeCoroutine(intensity, duration));
    }

    private System.Collections.IEnumerator ShakeCoroutine(float intensity, float duration)
    {
        float elapsed = 0f;
        Vector3 originalOffset = offset;

        while (elapsed < duration)
        {
            float strength = intensity * (1f - elapsed / duration);
            offset = originalOffset + Random.insideUnitSphere * strength;

            elapsed += Time.deltaTime;
            yield return null;
        }

        offset = originalOffset;
    }

    /// <summary>
    /// 타겟 설정
    /// </summary>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        if (target != null)
        {
            carController = target.GetComponent<CarController>();
        }
    }

    /// <summary>
    /// 오프셋 설정
    /// </summary>
    public void SetOffset(Vector3 newOffset)
    {
        offset = newOffset;
    }

    /// <summary>
    /// 카메라 위치 즉시 설정 (씬 전환 시 유용)
    /// </summary>
    public void SnapToTarget()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = target.position + target.TransformDirection(offset);
        transform.position = desiredPosition;

        Vector3 lookAtPosition = target.position + target.TransformDirection(lookAtOffset);
        transform.LookAt(lookAtPosition);
    }

    void OnDrawGizmosSelected()
    {
        if (target == null)
            return;

        // 카메라 오프셋 위치 시각화
        Gizmos.color = Color.yellow;
        Vector3 targetPosition = target.position + target.TransformDirection(offset);
        Gizmos.DrawWireSphere(targetPosition, 0.3f);
        Gizmos.DrawLine(target.position, targetPosition);

        // LookAt 위치 시각화
        Gizmos.color = Color.red;
        Vector3 lookPosition = target.position + target.TransformDirection(lookAtOffset);
        Gizmos.DrawWireSphere(lookPosition, 0.2f);
        Gizmos.DrawLine(targetPosition, lookPosition);
    }
}
