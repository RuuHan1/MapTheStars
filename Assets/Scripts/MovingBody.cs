using UnityEngine;

public class MovingBody : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;

    public BodyType Type { get; private set; }
    public int MinZoomLevel { get; private set; }

    private Vector2 _velocity;
    private float _remainingLife;

    public void Init(BodyType type, Vector2 velocity, int minZoomLevel, int currentZoom, float lifetime)
    {
        Type = type;
        _velocity = velocity;
        MinZoomLevel = minZoomLevel;
        _remainingLife = lifetime;

        // Hareket yönüne doğru döndür (kuyruk görseli için)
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

    public bool Tick(float dt)
    {
        transform.position += (Vector3)(_velocity * dt);
        _remainingLife -= dt;
        return _remainingLife <= 0f;
    }
}