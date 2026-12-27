using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResourceUI : MonoBehaviour
{
    [Header("Fill Images")]
    [SerializeField] private Image _wealthFill;
    [SerializeField] private Image _credibilityFill;
    [SerializeField] private float _fillLerpSpeed = 8f;

    [Header("Max Values For Full Bar")]
    [SerializeField] private int _maxWealth = 300;
    [SerializeField] private int _maxCredibility = 100;

    [Header("Optional Texts")]
    [SerializeField] private TMP_Text _wealthText;
    [SerializeField] private TMP_Text _credibilityText;

    private float _targetWealthFill = 1f;
    private float _targetCredibilityFill = 1f;

    private void OnEnable() => GameEvents.OnResourcesChanged += HandleResourcesChanged;
    private void OnDisable() => GameEvents.OnResourcesChanged -= HandleResourcesChanged;

    private void HandleResourcesChanged(int wealth, int credibility)
    {
        _targetWealthFill = Mathf.Clamp01((float)wealth / _maxWealth);
        _targetCredibilityFill = Mathf.Clamp01((float)credibility / _maxCredibility);

        if (_wealthText != null) _wealthText.text = wealth.ToString();
        if (_credibilityText != null) _credibilityText.text = credibility.ToString();
    }

    private void Update()
    {
        if (_wealthFill != null)
            _wealthFill.fillAmount = Mathf.Lerp(_wealthFill.fillAmount, _targetWealthFill, _fillLerpSpeed * Time.deltaTime);

        if (_credibilityFill != null)
            _credibilityFill.fillAmount = Mathf.Lerp(_credibilityFill.fillAmount, _targetCredibilityFill, _fillLerpSpeed * Time.deltaTime);
    }
}