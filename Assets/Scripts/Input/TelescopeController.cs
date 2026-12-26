using UnityEngine;

public class TelescopeController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputHandler _inputHandler;
    [SerializeField] private Camera _telescopeCamera;
    [SerializeField] private Camera _mapCamera;

    [Header("Movement")]
    [SerializeField] private float _panSpeed = 10f;
    [SerializeField] private Vector2 _worldBounds = new Vector2(25f, 25f);

    [Header("Zoom Settings")]
    [SerializeField] private float[] _zoomOrthoSizes = { 10f, 6f, 3.5f, 2f };
    [SerializeField] private int _maxUnlockedZoom = 1;

    private int _currentZoomLevel = 1;
    private bool _isDragging;

    private void OnEnable()
    {
        _inputHandler.OnZoom += HandleZoom;
        _inputHandler.OnDragChanged += HandleDragChanged;
    }

    private void OnDisable()
    {
        _inputHandler.OnZoom -= HandleZoom;
        _inputHandler.OnDragChanged -= HandleDragChanged;
    }

    private void Start()
    {
        ApplyZoom(_currentZoomLevel);
    }

    private void Update()
    {
        HandleKeyboardPan();
        HandleMouseDragPan();
    }

    private void HandleKeyboardPan()
    {
        Vector2 panInput = _inputHandler.PanInput;
        if (panInput.sqrMagnitude < 0.001f) return;

        float zoomFactor = _telescopeCamera.orthographicSize / _zoomOrthoSizes[0];
        Vector3 move = new Vector3(panInput.x, panInput.y, 0f).normalized * (_panSpeed * zoomFactor * Time.deltaTime);
        MoveCamera(move);
    }

    private void HandleMouseDragPan()
    {
        if (!_isDragging) return;

        Vector2 delta = _inputHandler.PointerDelta;
        if (delta.sqrMagnitude < 0.001f) return;

        float unitsPerPixel = (_telescopeCamera.orthographicSize * 2f) / Screen.height;
        Vector3 move = new Vector3(-delta.x, -delta.y, 0f) * unitsPerPixel;
        MoveCamera(move);
    }

    private void HandleDragChanged(bool isDragging) => _isDragging = isDragging;

    private void HandleZoom(float scrollY)
    {
        int nextZoom = _currentZoomLevel + (scrollY > 0f ? 1 : -1);
        nextZoom = Mathf.Clamp(nextZoom, 1, Mathf.Min(_maxUnlockedZoom, _zoomOrthoSizes.Length));

        if (nextZoom != _currentZoomLevel)
        {
            ApplyZoom(nextZoom);
        }
    }

    private void MoveCamera(Vector3 delta)
    {
        Vector3 pos = transform.position + delta;
        pos.x = Mathf.Clamp(pos.x, -_worldBounds.x, _worldBounds.x);
        pos.y = Mathf.Clamp(pos.y, -_worldBounds.y, _worldBounds.y);
        transform.position = pos;
    }

    private void ApplyZoom(int zoomLevel)
    {
        _currentZoomLevel = zoomLevel;
        float orthoSize = _zoomOrthoSizes[zoomLevel - 1];

        _telescopeCamera.orthographicSize = orthoSize;
        _mapCamera.orthographicSize = orthoSize;

        GameEvents.RaiseZoomChanged(_currentZoomLevel, _maxUnlockedZoom);
    }

    public void UnlockNextZoom()
    {
        if (_maxUnlockedZoom < _zoomOrthoSizes.Length)
        {
            _maxUnlockedZoom++;
            GameEvents.RaiseZoomChanged(_currentZoomLevel, _maxUnlockedZoom);
        }
    }
}