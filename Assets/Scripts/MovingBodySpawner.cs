using System.Collections.Generic;
using UnityEngine;

public class MovingBodySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera _telescopeCamera;
    [SerializeField] private Transform _skyParent;
    [SerializeField] private MovingBody _cometPrefab;
    [SerializeField] private MovingBody _meteorPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float _minSpawnInterval = 6f;
    [SerializeField] private float _maxSpawnInterval = 12f;
    [SerializeField, Range(0f, 1f)] private float _meteorChance = 0.35f;

    [Header("Speeds")]
    [SerializeField] private float _cometSpeed = 1.8f;
    [SerializeField] private float _meteorSpeed = 5.5f;

    private readonly List<MovingBody> _activeBodies = new List<MovingBody>();
    private float _spawnTimer;
    private int _currentZoomLevel = 1;

    private void OnEnable() => GameEvents.OnZoomChanged += HandleZoomChanged;
    private void OnDisable() => GameEvents.OnZoomChanged -= HandleZoomChanged;

    private void Start()
    {
        ResetTimer();
    }

    private void HandleZoomChanged(int currentZoom, int maxUnlocked) => _currentZoomLevel = currentZoom;

    private void Update()
    {
        float dt = Time.deltaTime;

        // Aktif objeleri hareket ettir, süresi dolanları sil
        for (int i = _activeBodies.Count - 1; i >= 0; i--)
        {
            if (_activeBodies[i] == null || _activeBodies[i].Tick(dt))
            {
                if (_activeBodies[i] != null) Destroy(_activeBodies[i].gameObject);
                _activeBodies.RemoveAt(i);
            }
        }

        _spawnTimer -= dt;
        if (_spawnTimer <= 0f)
        {
            SpawnRandomBody();
            ResetTimer();
        }
    }

    private void ResetTimer() => _spawnTimer = Random.Range(_minSpawnInterval, _maxSpawnInterval);

    private void SpawnRandomBody()
    {
        bool isMeteor = Random.value < _meteorChance;
        BodyType type = isMeteor ? BodyType.Meteor : BodyType.Comet;
        MovingBody prefab = isMeteor ? _meteorPrefab : _cometPrefab;
        if (prefab == null) return;

        // Kameranın görüş dairesinin hemen dışından başlat, içinden geçir
        Vector2 camCenter = _telescopeCamera.transform.position;
        float viewRadius = _telescopeCamera.orthographicSize * 1.15f;

        Vector2 startDir = Random.insideUnitCircle.normalized;
        Vector2 spawnPos = camCenter + startDir * viewRadius;

        // Merkeze yakın rastgele bir noktaya doğru hedefle
        Vector2 targetOffset = Random.insideUnitCircle * (_telescopeCamera.orthographicSize * 0.4f);
        Vector2 moveDir = ((camCenter + targetOffset) - spawnPos).normalized;

        float zoomScale = _telescopeCamera.orthographicSize / 10f;
        float speed = (isMeteor ? _meteorSpeed : _cometSpeed) * zoomScale;
        float lifetime = (viewRadius * 2.5f) / Mathf.Max(0.1f, speed);
        MovingBody body = Instantiate(prefab, spawnPos, Quaternion.identity, _skyParent);
        int randomMinZoom = Random.Range(1, 5); // 1x ile 4x arası rastgele
        body.Init(type, moveDir * speed, randomMinZoom, _currentZoomLevel, lifetime);
        _activeBodies.Add(body);
    }

    public bool TryCatchAt(Vector2 worldPos, float searchRadius, int currentZoom, out BodyType caughtType, out Vector2 caughtPos)
    {
        caughtType = BodyType.Star;
        caughtPos = Vector2.zero;
        float radiusSqr = searchRadius * searchRadius;

        for (int i = _activeBodies.Count - 1; i >= 0; i--)
        {
            MovingBody body = _activeBodies[i];
            if (body == null || body.MinZoomLevel > currentZoom) continue;

            Vector2 pos = body.transform.position;
            if ((pos - worldPos).sqrMagnitude <= radiusSqr)
            {
                caughtType = body.Type;
                caughtPos = pos;

                Destroy(body.gameObject);
                _activeBodies.RemoveAt(i);
                return true;
            }
        }

        return false;
    }
}