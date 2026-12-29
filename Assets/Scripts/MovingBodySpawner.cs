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
    [SerializeField] private Vector2 _worldBounds = new Vector2(25f, 25f);
    [SerializeField] private int _maxActiveBodies = 6;
    [SerializeField] private float _minSpawnInterval = 6f;
    [SerializeField] private float _maxSpawnInterval = 12f;
    [SerializeField, Range(0f, 1f)] private float _meteorChance = 0.35f;

    [Header("Speeds")]
    [SerializeField] private float _cometSpeed = 1.8f;
    [SerializeField] private float _meteorSpeed = 5.5f;

    private readonly Queue<MovingBody> _discoveredBodies = new Queue<MovingBody>();
    private readonly List<MovingBody> _activeBodies = new List<MovingBody>();
    private float _spawnTimer;
    private int _currentZoomLevel = 1;
    private int _maxUnlockedZoom = 1;
    private int _nextId = 1;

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

        for (int i = 0; i < _activeBodies.Count; i++)
        {
            if (_activeBodies[i] != null)
                _activeBodies[i].Tick(dt);
        }

        if (_activeBodies.Count >= _maxActiveBodies) return;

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

        Vector2 camCenter = _telescopeCamera.transform.position;
        float viewRadius = _telescopeCamera.orthographicSize * 1.15f;

        Vector2 startDir = Random.insideUnitCircle.normalized;
        Vector2 spawnPos = camCenter + startDir * viewRadius;
        Vector2 targetOffset = Random.insideUnitCircle * (_telescopeCamera.orthographicSize * 0.4f);
        Vector2 moveDir = ((camCenter + targetOffset) - spawnPos).normalized;

        float speed = isMeteor ? _meteorSpeed : _cometSpeed;
        int randomMinZoom = Random.Range(1, _maxUnlockedZoom + 1);

        MovingBody body = Instantiate(prefab, spawnPos, Quaternion.identity, _skyParent);
        body.Init(_nextId++, type, moveDir * speed, randomMinZoom, _currentZoomLevel, _worldBounds);
        _activeBodies.Add(body);
    }

    public bool TryCatchAt(Vector2 worldPos, float searchRadius, int currentZoom, GameObject cometMapIcon, GameObject meteorMapIcon, out BodyType caughtType, out Vector2 caughtPos)
    {
        caughtType = BodyType.Star;
        caughtPos = Vector2.zero;
        float radiusSqr = searchRadius * searchRadius;

        for (int i = 0; i < _activeBodies.Count; i++)
        {
            MovingBody body = _activeBodies[i];
            if (body == null || body.IsDiscovered || body.MinZoomLevel > currentZoom) continue;

            Vector2 pos = body.transform.position;
            if ((pos - worldPos).sqrMagnitude <= radiusSqr)
            {
                caughtType = body.Type;
                caughtPos = pos;

                GameObject icon = body.Type == BodyType.Meteor ? meteorMapIcon : cometMapIcon;
                body.MarkDiscovered(icon);
                _discoveredBodies.Enqueue(body);

                // 8 tanesi de keşfedildiyse ilkini silip yerine keşfedilmemiş yeni bir tane üret
                if (_discoveredBodies.Count >= _maxActiveBodies)
                {
                    MovingBody oldest = _discoveredBodies.Dequeue();
                    if (oldest != null)
                    {
                        _activeBodies.Remove(oldest);
                        Destroy(oldest.gameObject);
                    }
                    SpawnRandomBody();
                }

                return true;
            }
        }

        return false;
    }

    public MovingBody FindDiscoveredAt(Vector2 worldPos, float radius)
    {
        float bestDistSqr = radius * radius;
        MovingBody best = null;

        for (int i = 0; i < _activeBodies.Count; i++)
        {
            MovingBody body = _activeBodies[i];
            if (body == null || !body.IsDiscovered) continue;

            float distSqr = ((Vector2)body.transform.position - worldPos).sqrMagnitude;
            if (distSqr < bestDistSqr)
            {
                bestDistSqr = distSqr;
                best = body;
            }
        }

        return best;
    }
}