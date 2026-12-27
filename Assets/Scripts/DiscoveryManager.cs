using UnityEngine;

public class DiscoveryManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SkyGenerator _skyGenerator;
    [SerializeField] private ResourceManager _resourceManager;
    [SerializeField] private Transform _mapParent;

    [Header("Prefabs (DiscoveredMap Layer)")]
    [SerializeField] private GameObject _discoveredStarPrefab;
    [SerializeField] private GameObject _markRingPrefab; // Tıklanan yerde kısa süre görünecek daire

    [Header("Discovery Settings")]
    [SerializeField] private float _baseSearchRadius = 1.2f; // 1x zoomdaki tıklama toleransı
    [SerializeField] private int _markCost = 10;
    [SerializeField] private int _starRewardWealth = 15;
    [SerializeField] private int _missCredibilityPenalty = 15;

    [SerializeField] private GameObject _discoveredCometPrefab;
    [SerializeField] private GameObject _discoveredMeteorPrefab;

    [SerializeField] private MovingBodySpawner _movingBodySpawner;
    [SerializeField] private GameObject _discoveredPlanetPrefab;

    [SerializeField] private int _planetRewardWealth = 40;
    [SerializeField] private int _cometRewardWealth = 35;
    [SerializeField] private int _meteorRewardWealth = 50;
    [SerializeField] private int _meteorRewardCredibility = 10;
    private int _currentZoomLevel = 1;

    private void OnEnable()
    {
        GameEvents.OnZoomChanged += HandleZoomChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnZoomChanged -= HandleZoomChanged;
    }
    private void Start()
    {
        RevealStarterStars();
    }

    private void HandleZoomChanged(int currentZoom, int maxUnlockedZoom)
    {
        _currentZoomLevel = currentZoom;
    }

    public void TryDiscoverAt(Vector2 worldPos)
    {
        if (!_resourceManager.CanAfford(_markCost)) return;

        // Zoom arttıkça arama yarıçapı ekran boyutuna orantılı daralır
        float searchRadius = _baseSearchRadius / _currentZoomLevel;
        float searchRadiusSqr = searchRadius * searchRadius;
        if (_movingBodySpawner != null && _movingBodySpawner.TryCatchAt(worldPos, searchRadius * 1.25f, _currentZoomLevel, _discoveredCometPrefab, _discoveredMeteorPrefab, out BodyType caughtType, out Vector2 caughtPos))
        {
            _resourceManager.ModifyWealth(-_markCost);
            SpawnFeedbackRing(caughtPos, searchRadius, Color.cyan);

            if (caughtType == BodyType.Comet)
            {
                _resourceManager.ModifyWealth(_cometRewardWealth);
                Debug.Log("Caught a Comet!");
                FloatingTextManager.Show($"+{_cometRewardWealth} W", Color.cyan);
            }
            else if (caughtType == BodyType.Meteor)
            {
                _resourceManager.ModifyWealth(_meteorRewardWealth);
                _resourceManager.ModifyCredibility(_meteorRewardCredibility);
                Debug.Log("Caught a Meteor!");
                FloatingTextManager.Show($"+{_meteorRewardWealth} W  +{_meteorRewardCredibility} C", Color.cyan);
            }
            GameSounds.Play(SfxType.DiscoverSpecial);
            return;
        }
        CelestialBodyData[] bodies = _skyGenerator.Bodies;
        int bestIndex = -1;
        float bestDistSqr = searchRadiusSqr;

        for (int i = 0; i < bodies.Length; i++)
        {
            if (bodies[i].IsDiscovered) continue;
            if (bodies[i].MinZoomLevel > _currentZoomLevel) continue;

            float distSqr = (bodies[i].Position - worldPos).sqrMagnitude;
            if (distSqr < bestDistSqr)
            {
                bestDistSqr = distSqr;
                bestIndex = i;
            }
        }

        _resourceManager.ModifyWealth(-_markCost);

        if (bestIndex != -1)
        {

            // Başarılı keşif
            bodies[bestIndex].IsDiscovered = true;
            CelestialBodyData discovered = bodies[bestIndex];

            GameObject mapPrefab = discovered.Type == BodyType.Planet ? _discoveredPlanetPrefab : _discoveredStarPrefab;
            Instantiate(mapPrefab, discovered.Position, Quaternion.identity, _mapParent);

            SpawnFeedbackRing(discovered.Position, searchRadius, Color.green);
            int reward = discovered.Type == BodyType.Planet ? _planetRewardWealth : _starRewardWealth;
            _resourceManager.ModifyWealth(reward);
            GameEvents.RaiseBodyDiscovered(discovered);
            Debug.Log($"Discovered Star #{discovered.Id} (Constellation: {discovered.ConstellationId})");
            FloatingTextManager.Show($"+{reward} W", Color.yellow);
        }
        else
        {
            // Boş tıklama
            SpawnFeedbackRing(worldPos, searchRadius, Color.red);
            _resourceManager.ModifyCredibility(-_missCredibilityPenalty);
            Debug.Log("Miss! Nothing there.");
            GameSounds.Play(SfxType.DiscoveryMiss);
            FloatingTextManager.Show($"-{_missCredibilityPenalty} C", Color.red);
        }
    }

    private void SpawnFeedbackRing(Vector2 pos, float radius, Color color)
    {
        if (_markRingPrefab == null) return;

        GameObject ring = Instantiate(_markRingPrefab, pos, Quaternion.identity, _mapParent);
        ring.transform.localScale = Vector3.one * (radius * 2f);

        if (ring.TryGetComponent(out SpriteRenderer sr))
        {
            sr.color = color;
        }

        Destroy(ring, 0.4f);
    }
    private void RevealStarterStars()
    {

        var constellations = _skyGenerator.Constellations;
        var bodies = _skyGenerator.Bodies;

        for (int i = 0; i < constellations.Count; i++)
        {
            if (constellations[i].StarIds.Count == 0) continue;

            int firstStarId = constellations[i].StarIds[0];
            if (bodies[firstStarId].MinZoomLevel > 1) continue; // Sadece 1x takımyıldızları

            bodies[firstStarId].IsDiscovered = true;
            Instantiate(_discoveredStarPrefab, bodies[firstStarId].Position, Quaternion.identity, _mapParent);
            Debug.Log($"Revealed Starter Star #{firstStarId} (Constellation: {constellations[i].Id})");
        }
    }
    public void UpgradeSearchRadius(float bonus)
    {
        _baseSearchRadius += bonus;
    }
}