using TMPro;
using UnityEngine;

public class StarTooltip : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputHandler _inputHandler;
    [SerializeField] private MapInputHandler _mapInputHandler;
    [SerializeField] private SkyGenerator _skyGenerator;

    [Header("UI")]
    [SerializeField] private RectTransform _tooltipPanel;
    [SerializeField] private TMP_Text _tooltipText;
    [SerializeField] private Vector2 _screenOffset = new Vector2(15f, -15f);
    //[SerializeField] private Vector2 _offset = new Vector2(0f, 24f);

    [Header("Settings")]
    [SerializeField] private float _baseHoverRadius = 0.8f;
    
    [SerializeField]
    private MovingBodySpawner _movingBodySpawner;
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
        _tooltipPanel.gameObject.SetActive(false);
    }

    private void HandleZoomChanged(int currentZoom, int maxUnlocked) => _currentZoomLevel = currentZoom;

    private void Update()
    {
        Vector2 screenPos = _inputHandler.PointerPosition;

        if (!_mapInputHandler.TryScreenToMapWorld(screenPos, out Vector2 worldPos))
        {
            Hide();
            return;
        }
        float hoverRadius = _baseHoverRadius / _currentZoomLevel;
        if (_movingBodySpawner != null)
        {
            MovingBody moving = _movingBodySpawner.FindDiscoveredAt(worldPos, hoverRadius);
            if (moving != null)
            {
                _tooltipText.text = moving.Type == BodyType.Meteor
                    ? $"Meteor #{moving.Id}\nFast-Moving Object"
                    : $"Comet #{moving.Id}\nOrbital Object";
                _tooltipPanel.gameObject.SetActive(true);
                _tooltipPanel.position = screenPos + _screenOffset;
                //_tooltipPanel.position = _inputHandler.PointerPosition + _offset;
                return;
            }
        }
        int hoveredId = FindDiscoveredStarAt(worldPos);
        if (hoveredId == -1)
        {
            Hide();
            return;
        }

        ShowTooltip(hoveredId, screenPos);
    }

    private int FindDiscoveredStarAt(Vector2 worldPos)
    {
        float radius = _baseHoverRadius / _currentZoomLevel;
        float bestDistSqr = radius * radius;
        int bestId = -1;

        var bodies = _skyGenerator.Bodies;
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

    private void ShowTooltip(int starId, Vector2 screenPos)
    {
        CelestialBodyData body = _skyGenerator.Bodies[starId];

        if (body.Type == BodyType.Planet)
        {
            _tooltipText.text = $"Planet #{starId}\nHigh-Value Discovery";
        }
        else if (body.ConstellationId == -1)
        {
            _tooltipText.text = $"Star #{starId}\nIndependent Star";
        }
        else
        {
            ConstellationData c = _skyGenerator.Constellations[body.ConstellationId];
            int requiredLinks = CountLinksForStar(c.RequiredEdges, starId);
            int currentLinks = CountLinksForStar(c.ConnectedEdges, starId);

            _tooltipText.text = $"Constellation #{c.Id + 1}\nLinks: {currentLinks}/{requiredLinks}";
        }
        _tooltipPanel.gameObject.SetActive(true);
        _tooltipPanel.position = screenPos + _screenOffset;
    }

    private int CountLinksForStar(System.Collections.Generic.List<(int a, int b)> edges, int starId)
    {
        int count = 0;
        for (int i = 0; i < edges.Count; i++)
        {
            if (edges[i].a == starId || edges[i].b == starId) count++;
        }
        return count;
    }

    private void Hide()
    {
        if (_tooltipPanel.gameObject.activeSelf)
            _tooltipPanel.gameObject.SetActive(false);
    }
}