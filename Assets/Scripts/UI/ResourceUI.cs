using TMPro;
using UnityEngine;

public class ResourceUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _wealthText;
    [SerializeField] private TMP_Text _credibilityText;
    [SerializeField] private TMP_Text _zoomText;

    private void OnEnable()
    {
        GameEvents.OnResourcesChanged += HandleResourcesChanged;
        GameEvents.OnZoomChanged += HandleZoomChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnResourcesChanged -= HandleResourcesChanged;
        GameEvents.OnZoomChanged -= HandleZoomChanged;
    }

    private void HandleResourcesChanged(int wealth, int credibility)
    {
        if (_wealthText != null) _wealthText.text = $"Wealth: {wealth}";
        if (_credibilityText != null) _credibilityText.text = $"Credibility: {credibility}";
    }

    private void HandleZoomChanged(int currentZoom, int maxUnlockedZoom)
    {
        if (_zoomText != null) _zoomText.text = $"Zoom: {currentZoom}x / {maxUnlockedZoom}x";
    }
}