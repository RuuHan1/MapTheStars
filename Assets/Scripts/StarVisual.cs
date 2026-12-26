using UnityEngine;

public class StarVisual : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    private int _minZoomLevel;
    private int _resolveZoomLevel;
    private Sprite _defaultSprite;
    private Sprite _resolvedSprite;
    public void Init(int minZoomLevel, float scale, Sprite defaultSprite = null, Sprite resolvedSprite = null, int resolveZoomLevel = 99)
    {
        _minZoomLevel = minZoomLevel;
        _resolveZoomLevel = resolveZoomLevel;
        _defaultSprite = defaultSprite != null ? defaultSprite : _spriteRenderer.sprite;
        _resolvedSprite = resolvedSprite;

        transform.localScale = Vector3.one * scale;
        UpdateVisibility(1);
    }

    private void OnEnable()
    {
        GameEvents.OnZoomChanged += HandleZoomChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnZoomChanged -= HandleZoomChanged;
    }

    private void HandleZoomChanged(int currentZoom, int maxUnlockedZoom)
    {
        UpdateVisibility(currentZoom);
    }

    private void UpdateVisibility(int currentZoom)
    {
        bool isVisible = currentZoom >= _minZoomLevel;
        _spriteRenderer.enabled = isVisible;

        if (!isVisible) return;

        if (_resolvedSprite != null && currentZoom >= _resolveZoomLevel)
            _spriteRenderer.sprite = _resolvedSprite;
        else
            _spriteRenderer.sprite = _defaultSprite;
    }
}