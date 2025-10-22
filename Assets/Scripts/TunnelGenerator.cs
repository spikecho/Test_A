using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 무한 터널을 프로시저럴하게 생성하는 제너레이터
/// </summary>
public class TunnelGenerator : MonoBehaviour
{
    [Header("Tunnel Settings")]
    [SerializeField] private GameObject tunnelSegmentPrefab;
    [SerializeField] private int activeSegments = 10;
    [SerializeField] private float segmentLength = 20f;
    [SerializeField] private float tunnelRadius = 5f;

    [Header("Generation Settings")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float segmentGenerationDistance = 100f;

    [Header("Tunnel Variation")]
    [SerializeField] private bool enableCurves = true;
    [SerializeField] private float curveAmount = 0.5f;
    [SerializeField] private float curveFrequency = 0.1f;

    [Header("Obstacle Settings")]
    [SerializeField] private GameObject[] obstaclePrefabs;
    [SerializeField] private float obstacleSpawnChance = 0.3f;
    [SerializeField] private int minObstaclesPerSegment = 0;
    [SerializeField] private int maxObstaclesPerSegment = 3;

    private Queue<GameObject> tunnelSegments = new Queue<GameObject>();
    private float nextSegmentZ = 0f;
    private int segmentCount = 0;

    void Start()
    {
        // 플레이어 참조가 없으면 자동으로 찾기
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        // 초기 터널 세그먼트 생성
        GenerateInitialTunnel();
    }

    void Update()
    {
        if (playerTransform != null)
        {
            // 플레이어가 앞으로 이동하면 새로운 세그먼트 생성
            if (playerTransform.position.z + segmentGenerationDistance > nextSegmentZ)
            {
                GenerateNextSegment();
                RemoveOldSegment();
            }
        }
    }

    /// <summary>
    /// 초기 터널 생성
    /// </summary>
    private void GenerateInitialTunnel()
    {
        for (int i = 0; i < activeSegments; i++)
        {
            GenerateNextSegment();
        }
    }

    /// <summary>
    /// 다음 터널 세그먼트 생성
    /// </summary>
    private void GenerateNextSegment()
    {
        GameObject segment;

        if (tunnelSegmentPrefab != null)
        {
            segment = Instantiate(tunnelSegmentPrefab, transform);
        }
        else
        {
            // 프리팹이 없으면 기본 터널 세그먼트 생성
            segment = CreateDefaultTunnelSegment();
        }

        // 세그먼트 위치 설정
        Vector3 segmentPosition = CalculateSegmentPosition();
        segment.transform.position = segmentPosition;

        // 터널 커브 적용
        if (enableCurves)
        {
            ApplyCurveToSegment(segment.transform);
        }

        // 장애물 생성
        SpawnObstaclesInSegment(segment.transform);

        tunnelSegments.Enqueue(segment);
        nextSegmentZ += segmentLength;
        segmentCount++;
    }

    /// <summary>
    /// 세그먼트 위치 계산
    /// </summary>
    private Vector3 CalculateSegmentPosition()
    {
        Vector3 position = new Vector3(0f, 0f, nextSegmentZ);

        // 커브 효과 적용
        if (enableCurves)
        {
            float curveOffset = Mathf.Sin(segmentCount * curveFrequency) * curveAmount;
            position.x += curveOffset;
        }

        return position;
    }

    /// <summary>
    /// 세그먼트에 커브 적용
    /// </summary>
    private void ApplyCurveToSegment(Transform segment)
    {
        float rotation = Mathf.Sin(segmentCount * curveFrequency) * curveAmount * 5f;
        segment.rotation = Quaternion.Euler(0f, rotation, 0f);
    }

    /// <summary>
    /// 기본 터널 세그먼트 생성 (프리팹이 없을 경우)
    /// </summary>
    private GameObject CreateDefaultTunnelSegment()
    {
        GameObject segment = new GameObject("TunnelSegment_" + segmentCount);
        segment.transform.parent = transform;

        // 터널 벽 생성 (실린더 형태)
        GameObject tunnelWall = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        tunnelWall.transform.parent = segment.transform;
        tunnelWall.transform.localPosition = Vector3.zero;
        tunnelWall.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        tunnelWall.transform.localScale = new Vector3(tunnelRadius * 2, segmentLength / 2, tunnelRadius * 2);

        // 머티리얼 설정
        Renderer renderer = tunnelWall.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = new Color(0.2f, 0.2f, 0.25f);
        }

        // 내부를 뚫기 위해 콜라이더 제거 또는 조정
        Collider collider = tunnelWall.GetComponent<Collider>();
        if (collider != null)
        {
            Destroy(collider);
        }

        // 터널 링 생성 (시각적 가이드)
        CreateTunnelRings(segment.transform);

        return segment;
    }

    /// <summary>
    /// 터널 링 생성 (시각적 요소)
    /// </summary>
    private void CreateTunnelRings(Transform parent)
    {
        int ringCount = Mathf.RoundToInt(segmentLength / 4f);
        for (int i = 0; i < ringCount; i++)
        {
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = "Ring_" + i;
            ring.transform.parent = parent;
            ring.transform.localPosition = new Vector3(0f, 0f, (i * 4f) - segmentLength / 2);
            ring.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            ring.transform.localScale = new Vector3(tunnelRadius * 0.1f, 0.2f, tunnelRadius * 0.1f);

            Renderer renderer = ring.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = new Color(0.3f, 0.6f, 1f, 0.8f);
            }

            Collider collider = ring.GetComponent<Collider>();
            if (collider != null)
            {
                Destroy(collider);
            }
        }
    }

    /// <summary>
    /// 세그먼트 내 장애물 생성
    /// </summary>
    private void SpawnObstaclesInSegment(Transform segment)
    {
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0)
            return;

        if (Random.value > obstacleSpawnChance)
            return;

        int obstacleCount = Random.Range(minObstaclesPerSegment, maxObstaclesPerSegment + 1);

        for (int i = 0; i < obstacleCount; i++)
        {
            GameObject obstaclePrefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
            GameObject obstacle = Instantiate(obstaclePrefab, segment);

            // 랜덤 위치 설정 (터널 내부)
            float randomX = Random.Range(-tunnelRadius * 0.6f, tunnelRadius * 0.6f);
            float randomY = Random.Range(-tunnelRadius * 0.6f, tunnelRadius * 0.6f);
            float randomZ = Random.Range(-segmentLength * 0.4f, segmentLength * 0.4f);

            obstacle.transform.localPosition = new Vector3(randomX, randomY, randomZ);
            obstacle.tag = "Obstacle";
        }
    }

    /// <summary>
    /// 오래된 세그먼트 제거
    /// </summary>
    private void RemoveOldSegment()
    {
        if (tunnelSegments.Count > activeSegments)
        {
            GameObject oldSegment = tunnelSegments.Dequeue();
            Destroy(oldSegment);
        }
    }

    /// <summary>
    /// 터널 반경 반환
    /// </summary>
    public float GetTunnelRadius()
    {
        return tunnelRadius;
    }

    /// <summary>
    /// 세그먼트 길이 반환
    /// </summary>
    public float GetSegmentLength()
    {
        return segmentLength;
    }

    void OnDrawGizmos()
    {
        // 에디터에서 터널 경로 시각화
        Gizmos.color = Color.cyan;
        for (int i = 0; i < activeSegments; i++)
        {
            Vector3 position = new Vector3(0f, 0f, i * segmentLength);
            Gizmos.DrawWireSphere(position, tunnelRadius);
        }
    }
}
