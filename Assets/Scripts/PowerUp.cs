using UnityEngine;

/// <summary>
/// 파워업 아이템 스크립트
/// </summary>
[RequireComponent(typeof(Collider))]
public class PowerUp : MonoBehaviour
{
    [Header("PowerUp Settings")]
    [SerializeField] private PowerUpType powerUpType = PowerUpType.SpeedBoost;
    [SerializeField] private float rotationSpeed = 100f;
    [SerializeField] private float bobSpeed = 2f;
    [SerializeField] private float bobHeight = 0.3f;

    [Header("Visual Effects")]
    [SerializeField] private bool enableGlow = true;
    [SerializeField] private Color glowColor = Color.yellow;
    [SerializeField] private float glowIntensity = 2f;

    [Header("Audio")]
    [SerializeField] private AudioClip collectSound;

    private Vector3 startPosition;
    private float bobOffset;
    private Renderer objRenderer;
    private Material glowMaterial;

    void Start()
    {
        startPosition = transform.position;
        bobOffset = Random.Range(0f, Mathf.PI * 2f);

        // 콜라이더를 트리거로 설정
        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            collider.isTrigger = true;
        }

        // 머티리얼 설정
        objRenderer = GetComponent<Renderer>();
        if (objRenderer != null && enableGlow)
        {
            SetupGlowMaterial();
        }

        // 타입에 따른 색상 설정
        SetColorByType();
    }

    void Update()
    {
        // 회전 애니메이션
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);

        // 위아래 움직임 애니메이션
        float newY = startPosition.y + Mathf.Sin((Time.time + bobOffset) * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        // 발광 효과 펄스
        if (enableGlow && glowMaterial != null)
        {
            float pulse = 1f + Mathf.Sin(Time.time * 3f) * 0.3f;
            glowMaterial.SetColor("_EmissionColor", glowColor * glowIntensity * pulse);
        }
    }

    /// <summary>
    /// 발광 머티리얼 설정
    /// </summary>
    private void SetupGlowMaterial()
    {
        glowMaterial = new Material(objRenderer.material);
        glowMaterial.EnableKeyword("_EMISSION");
        glowMaterial.SetColor("_EmissionColor", glowColor * glowIntensity);
        objRenderer.material = glowMaterial;
    }

    /// <summary>
    /// 파워업 타입에 따른 색상 설정
    /// </summary>
    private void SetColorByType()
    {
        switch (powerUpType)
        {
            case PowerUpType.SpeedBoost:
                glowColor = Color.cyan;
                break;
            case PowerUpType.ScoreMultiplier:
                glowColor = Color.yellow;
                break;
            case PowerUpType.Shield:
                glowColor = Color.green;
                break;
        }

        if (objRenderer != null)
        {
            objRenderer.material.color = glowColor;
        }
    }

    /// <summary>
    /// 충돌 처리
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CollectPowerUp();
        }
    }

    /// <summary>
    /// 파워업 수집
    /// </summary>
    private void CollectPowerUp()
    {
        // GameManager에 알림
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPowerUpCollected(powerUpType);
        }

        // 사운드 재생
        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position);
        }

        // 파티클 효과 (있다면)
        CreateCollectEffect();

        // 오브젝트 제거
        Destroy(gameObject);
    }

    /// <summary>
    /// 수집 시 이펙트 생성
    /// </summary>
    private void CreateCollectEffect()
    {
        // 간단한 파티클 효과 생성
        GameObject effectObj = new GameObject("CollectEffect");
        effectObj.transform.position = transform.position;

        ParticleSystem ps = effectObj.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startColor = glowColor;
        main.startSize = 0.5f;
        main.startLifetime = 0.5f;
        main.startSpeed = 3f;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 20) });

        Destroy(effectObj, 2f);
    }

    /// <summary>
    /// 파워업 타입 설정
    /// </summary>
    public void SetPowerUpType(PowerUpType type)
    {
        powerUpType = type;
        SetColorByType();
    }

    /// <summary>
    /// 파워업 타입 반환
    /// </summary>
    public PowerUpType GetPowerUpType()
    {
        return powerUpType;
    }

    void OnDrawGizmos()
    {
        // 에디터에서 파워업 범위 시각화
        Gizmos.color = glowColor;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}
