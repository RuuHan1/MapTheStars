using UnityEngine;

public class TelescopeController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputHandler _inputHandler;
    [SerializeField] private Camera _telescopeCamera;
    [SerializeField] private Camera _mapCamera;
    [SerializeField] private TutorialManager _tutorialManager;

    [Header("Movement")]
    [SerializeField] private float _panSpeed = 10f;
    [SerializeField] private Vector2 _worldBounds = new Vector2(25f, 25f);

    [Header("Zoom Settings")]
    [SerializeField] private float[] _zoomOrthoSizes = { 10f, 6f, 3.5f, 2f };
    [SerializeField] private int _maxUnlockedZoom = 1;
    [Header("Drag Area")]
    [SerializeField] private RectTransform _telescopeRectTransform;
    [SerializeField] private Camera _uiCamera;
    private bool _isDraggingTelescope;
    private bool _wasRightClickHeld;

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

    private void HandleDragChanged(bool isDragging)
    {
        if (isDragging)
        {
            // Sadece teleskop dairesinin içindeyse sürüklemeyi başlat
            _isDragging = IsPointerOverTelescope(_inputHandler.PointerPosition);
        }
        else
        {
            _isDragging = false;
        }
    }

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
        _tutorialManager.CompleteStep(0,2f);//tutorial step 0 complete after 1 second delay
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
    private bool IsPointerOverTelescope(Vector2 screenPos)
    {
        if (_telescopeRectTransform == null) return true;

        if (!RectTransformUtility.RectangleContainsScreenPoint(_telescopeRectTransform, screenPos, _uiCamera))
            return false;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_telescopeRectTransform, screenPos, _uiCamera, out Vector2 localPoint))
            return false;

        Rect rect = _telescopeRectTransform.rect;
        float normX = (localPoint.x - rect.x) / rect.width;
        float normY = (localPoint.y - rect.y) / rect.height;

        Vector2 centered = new Vector2(normX - 0.5f, normY - 0.5f);
        return centered.sqrMagnitude <= 0.25f;
    }
}