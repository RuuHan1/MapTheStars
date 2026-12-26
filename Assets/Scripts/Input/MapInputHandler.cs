using System;
using UnityEngine;

public class MapInputHandler : MonoBehaviour
{
    [SerializeField] private InputHandler _inputHandler;
    [SerializeField] private Camera _mapCamera;
    [SerializeField] private Camera _uiCamera; // Canvas Overlay ise boş bırak
    [SerializeField] private RectTransform _mapRectTransform;


    public event Action<Vector2> OnMapPointerDown;
    public event Action<Vector2> OnMapPointerUp;
    private void OnEnable()
    {
        _inputHandler.OnClick += HandleClick;
        _inputHandler.OnLeftDown += HandleLeftDown;
        _inputHandler.OnLeftUp += HandleLeftUp;
    }

    private void OnDisable()
    {
        _inputHandler.OnClick -= HandleClick;
        _inputHandler.OnLeftDown -= HandleLeftDown;
        _inputHandler.OnLeftUp -= HandleLeftUp;
    }

    private void HandleClick(Vector2 screenPos)
    {
        if (!RectTransformUtility.RectangleContainsScreenPoint(_mapRectTransform, screenPos, _uiCamera))
            return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _mapRectTransform,
            screenPos,
            _uiCamera,
            out Vector2 localPoint))
        {
            return;
        }

        Rect rect = _mapRectTransform.rect;
        float normalizedX = (localPoint.x - rect.x) / rect.width;
        float normalizedY = (localPoint.y - rect.y) / rect.height;
        Vector2 centered = new Vector2(normalizedX - 0.5f, normalizedY - 0.5f);
        if (centered.sqrMagnitude > 0.25f) return; // Yarıçapı 0.5 olan dairenin dışındaysa yoksay
        Vector3 viewportPoint = new Vector3(normalizedX, normalizedY, -_mapCamera.transform.position.z);
        Vector3 worldPoint = _mapCamera.ViewportToWorldPoint(viewportPoint);

        Vector2 worldPos2D = new Vector2(worldPoint.x, worldPoint.y);
        Debug.Log($"Map Clicked -> World Pos: {worldPos2D}");
        GameEvents.RaiseMapClicked(worldPos2D);
    }
    private void HandleLeftDown(Vector2 screenPos)
    {
        if (TryScreenToMapWorld(screenPos, out Vector2 worldPos))
            OnMapPointerDown?.Invoke(worldPos);
    }

    private void HandleLeftUp(Vector2 screenPos)
    {
        TryScreenToMapWorld(screenPos, out Vector2 worldPos);
        OnMapPointerUp?.Invoke(worldPos);
    }

    public bool TryScreenToMapWorld(Vector2 screenPos, out Vector2 worldPos)
    {
        worldPos = Vector2.zero;
        if (_mapRectTransform == null || !_mapRectTransform.gameObject.activeInHierarchy)
            return false;

        if (!RectTransformUtility.RectangleContainsScreenPoint(_mapRectTransform, screenPos, _uiCamera))
            return false;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_mapRectTransform, screenPos, _uiCamera, out Vector2 localPoint))
            return false;

        Rect rect = _mapRectTransform.rect;
        float normX = (localPoint.x - rect.x) / rect.width;
        float normY = (localPoint.y - rect.y) / rect.height;

        Vector2 centered = new Vector2(normX - 0.5f, normY - 0.5f);
        if (centered.sqrMagnitude > 0.25f) return false;

        Vector3 viewportPoint = new Vector3(normX, normY, -_mapCamera.transform.position.z);
        Vector3 worldPoint = _mapCamera.ViewportToWorldPoint(viewportPoint);
        worldPos = new Vector2(worldPoint.x, worldPoint.y);
        return true;
    }
}