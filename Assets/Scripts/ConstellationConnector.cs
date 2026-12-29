using System.Collections.Generic;
using UnityEngine;

public class ConstellationConnector : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputHandler _inputHandler;
    [SerializeField] private MapInputHandler _mapInputHandler;
    [SerializeField] private SkyGenerator _skyGenerator;
    [SerializeField] private DiscoveryManager _discoveryManager;
    [SerializeField] private ResourceManager _resourceManager;
    [SerializeField] private Transform _mapParent;
    [SerializeField] private TutorialManager _tutorialManager;
    [Header("Line Visuals (DiscoveredMap Layer)")]
    [SerializeField] private LineRenderer _previewLine;
    [SerializeField] private LineRenderer _permanentLinePrefab;
    [SerializeField] private ConstellationFlyEffect _flyEffect;

    [Header("Settings")]
    [SerializeField] private float _baseGrabRadius = 0.8f;
    [SerializeField] private int _wrongConnectionPenalty = 10;
    [SerializeField] private int _constellationRewardWealth = 60;
    [SerializeField] private int _constellationRewardCredibility = 25;

    private int _currentZoomLevel = 1;
    private int _startStarId = -1;
    private int _completedCount;

    private void OnEnable()
    {
        _mapInputHandler.OnMapPointerDown += HandlePointerDown;
        _mapInputHandler.OnMapPointerUp += HandlePointerUp;
        GameEvents.OnZoomChanged += HandleZoomChanged;
    }

    private void OnDisable()
    {
        _mapInputHandler.OnMapPointerDown -= HandlePointerDown;
        _mapInputHandler.OnMapPointerUp -= HandlePointerUp;
        GameEvents.OnZoomChanged -= HandleZoomChanged;
    }

    private void Start()
    {
        GameEvents.RaiseConstellationProgressChanged(0, _skyGenerator.Constellations.Count);
        if (_previewLine != null) _previewLine.enabled = false;
    }

    private void Update()
    {
        if (_startStarId == -1 || _previewLine == null) return;

        if (_mapInputHandler.TryScreenToMapWorld(_inputHandler.PointerPosition, out Vector2 currentWorld))
        {
            _previewLine.SetPosition(1, new Vector3(currentWorld.x, currentWorld.y, 0f));
        }
    }

    private void HandleZoomChanged(int currentZoom, int maxUnlocked) => _currentZoomLevel = currentZoom;

    private void HandlePointerDown(Vector2 worldPos)
    {
        int hitStarId = FindDiscoveredStarAt(worldPos);

        if (hitStarId != -1)
        {
            // Keşfedilmiş yıldıza tıklandı -> Çizgi çekmeye başla
            _startStarId = hitStarId;
            Vector2 startPos = _skyGenerator.Bodies[_startStarId].Position;

            _previewLine.enabled = true;
            _previewLine.SetPosition(0, new Vector3(startPos.x, startPos.y, 0f));
            _previewLine.SetPosition(1, new Vector3(startPos.x, startPos.y, 0f));
        }
        else
        {
            // Boş yere tıklandı -> Keşif yap
            _discoveryManager.TryDiscoverAt(worldPos);
        }
    }

    private void HandlePointerUp(Vector2 worldPos)
    {
        if (_startStarId == -1) return;

        _previewLine.enabled = false;
        int endStarId = FindDiscoveredStarAt(worldPos);

        if (endStarId != -1 && endStarId != _startStarId)
        {
            TryConnectStars(_startStarId, endStarId);
        }

        _startStarId = -1;
    }

    private int FindDiscoveredStarAt(Vector2 worldPos)
    {
        float radius = _baseGrabRadius / _currentZoomLevel;
        float bestDistSqr = radius * radius;
        int bestId = -1;

        CelestialBodyData[] bodies = _skyGenerator.Bodies;
        for (int i = 0; i < bodies.Length; i++)
        {
            if (!bodies[i].IsDiscovered) continue;

            float distSqr = (bodies[i].Position - worldPos).sqrMagnitude;
            if (distSqr < bestDistSqr)
            {
                bestDistSqr = distSqr;
                bestId = bodies[i].Id;
            }
        }

        return bestId;
    }

    private void TryConnectStars(int idA, int idB)
    {
        CelestialBodyData starA = _skyGenerator.Bodies[idA];
        CelestialBodyData starB = _skyGenerator.Bodies[idB];

        // Aynı takımyıldızında değillerse veya takımyıldızına ait değillerse yanlış bağlantı
        if (starA.ConstellationId == -1 || starA.ConstellationId != starB.ConstellationId)
        {
            FailConnection();
            return;
        }

        ConstellationData constellation = _skyGenerator.Constellations[starA.ConstellationId];

        bool isRequired = false;
        for (int i = 0; i < constellation.RequiredEdges.Count; i++)
        {
            var edge = constellation.RequiredEdges[i];
            if ((edge.a == idA && edge.b == idB) || (edge.a == idB && edge.b == idA))
            {
                isRequired = true;
                break;
            }
        }

        if (!isRequired)
        {
            FailConnection();
            return;
        }

        // Zaten bağlanmış mı kontrol et
        for (int i = 0; i < constellation.ConnectedEdges.Count; i++)
        {
            var edge = constellation.ConnectedEdges[i];
            if ((edge.a == idA && edge.b == idB) || (edge.a == idB && edge.b == idA))
                return;
        }

        // Geçerli yeni bağlantı
        constellation.ConnectedEdges.Add((idA, idB));
        SpawnPermanentLine(starA.Position, starB.Position);
        float pitch = Mathf.Clamp(1f + (constellation.ConnectedEdges.Count - 1) * 0.08f, 1f, 1.5f);
        GameSounds.PlayPitched(SfxType.LinkConnect, pitch);
        _tutorialManager.CompleteStep(2, 0.5f);
        if (!constellation.IsCompleted && constellation.ConnectedEdges.Count >= constellation.RequiredEdges.Count)
        {
            constellation.IsCompleted = true;
            var starPositions = new List<Vector2>();
            for (int i = 0; i < constellation.StarIds.Count; i++)
                starPositions.Add(_skyGenerator.Bodies[constellation.StarIds[i]].Position);

            var edgePositions = new List<(Vector2 a, Vector2 b)>();
            for (int i = 0; i < constellation.ConnectedEdges.Count; i++)
            {
                var edge = constellation.ConnectedEdges[i];
                edgePositions.Add((_skyGenerator.Bodies[edge.a].Position, _skyGenerator.Bodies[edge.b].Position));
            }
            _flyEffect.Play(starPositions, edgePositions);
            _completedCount++;

            _resourceManager.ModifyWealth(_constellationRewardWealth);
            _resourceManager.ModifyCredibility(_constellationRewardCredibility);

            int total = _skyGenerator.Constellations.Count;
            GameEvents.RaiseConstellationProgressChanged(_completedCount, total);
            FloatingTextManager.Show($"+{_constellationRewardWealth} W  +{_constellationRewardCredibility} C", Color.green);
            if (_completedCount >= total)
            {
                GameEvents.RaiseGameWon();
            }
        }
    }

    private void FailConnection()
    {
        _resourceManager.ModifyCredibility(-_wrongConnectionPenalty);
        GameSounds.Play(SfxType.LinkFail);
        FloatingTextManager.Show($"-{_wrongConnectionPenalty} C", Color.red);
        Debug.Log("Wrong connection! Credibility lost.");
    }

    private void SpawnPermanentLine(Vector2 posA, Vector2 posB)
    {
        LineRenderer line = Instantiate(_permanentLinePrefab, Vector3.zero, Quaternion.identity, _mapParent);
        line.positionCount = 2;
        line.SetPosition(0, new Vector3(posA.x, posA.y, 0f));
        line.SetPosition(1, new Vector3(posB.x, posB.y, 0f));
    }
}