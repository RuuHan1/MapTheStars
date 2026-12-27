using UnityEngine;

public class MovingBody : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    public int Id { get; private set; }
    public BodyType Type { get; private set; }
    public int MinZoomLevel { get; private set; }
    public bool IsDiscovered { get; private set; }

    private Vector2 _velocity;
    private Vector2 _worldBounds;
    private float _remainingLife;
    private TrailRenderer _trailRenderer;

    private void Awake()
    {
        _trailRenderer = GetComponent<TrailRenderer>();

    }
    public void Init(int id, BodyType type, Vector2 velocity, int minZoomLevel, int currentZoom, Vector2 worldBounds)
    {
        Id = id;
        Type = type;
        _velocity = velocity;
        MinZoomLevel = minZoomLevel;
        _worldBounds = worldBounds;
        IsDiscovered = false;

        float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
        UpdateVisibility(currentZoom);
    }

    private void OnEnable() => GameEvents.OnZoomChanged += HandleZoomChanged;
    private void OnDisable() => GameEvents.OnZoomChanged -= HandleZoomChanged;

    private void HandleZoomChanged(int currentZoom, int maxUnlocked) => UpdateVisibility(currentZoom);

    private void UpdateVisibility(int currentZoom)
    {
        if (_spriteRenderer != null)
            _spriteRenderer.enabled = currentZoom >= MinZoomLevel;
    }

    public void Tick(float dt)
    {
        Vector3 pos = transform.position + (Vector3)(_velocity * dt);
        bool wrapped = false;

        if (pos.x > _worldBounds.x)
        {
            pos.x = -_worldBounds.x;
            wrapped = true;
        }
        else if (pos.x < -_worldBounds.x)
        {
            pos.x = _worldBounds.x;
            wrapped = true;
        }

        if (pos.y > _worldBounds.y)
        {
            pos.y = -_worldBounds.y;
            wrapped = true;
        }
        else if (pos.y < -_worldBounds.y)
        {
            pos.y = _worldBounds.y;
            wrapped = true;
        }

        transform.position = pos;

        if (wrapped && _trailRenderer != null)
            _trailRenderer.Clear();
    }
    public void MarkDiscovered(GameObject mapIconPrefab)
    {
        if (IsDiscovered) return;
        IsDiscovered = true;

        if (mapIconPrefab != null)
        {
            // Child olarak oluşturulduğu için cisimle birlikte hareket eder
            Instantiate(mapIconPrefab, transform.position, transform.rotation, transform);
        }
    }
}