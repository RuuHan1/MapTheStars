using UnityEngine;

public class ZoomDialUI : MonoBehaviour
{
    [SerializeField] private RectTransform _zoomPivot;
    [Tooltip("1x, 2x, 3x, 4x için Z açıları (Inspector'dan pivotu döndürerek tam değerleri bul)")]
    [SerializeField] private float[] _zoomAngles = { -36f, -12f, 12f, 36f };
    [SerializeField] private float _rotateSpeed = 12f;

    private float _targetAngle;

    private void OnEnable() => GameEvents.OnZoomChanged += HandleZoomChanged;
    private void OnDisable() => GameEvents.OnZoomChanged -= HandleZoomChanged;

    private void Start()
    {
        if (_zoomAngles.Length > 0)
        {
            _targetAngle = _zoomAngles[0];
            if (_zoomPivot != null)
                _zoomPivot.localRotation = Quaternion.Euler(0f, 0f, _targetAngle);
        }
    }

    private void HandleZoomChanged(int currentZoom, int maxUnlockedZoom)
    {
        int index = Mathf.Clamp(currentZoom - 1, 0, _zoomAngles.Length - 1);
        _targetAngle = _zoomAngles[index];
    }

    private void Update()
    {
        if (_zoomPivot == null) return;

        float currentZ = _zoomPivot.localEulerAngles.z;
        float nextZ = Mathf.LerpAngle(currentZ, _targetAngle, _rotateSpeed * Time.deltaTime);
        _zoomPivot.localRotation = Quaternion.Euler(0f, 0f, nextZ);
    }
}