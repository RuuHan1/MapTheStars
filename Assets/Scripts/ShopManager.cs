using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ResourceManager _resourceManager;
    [SerializeField] private TelescopeController _telescopeController;
    [SerializeField] private DiscoveryManager _discoveryManager;

    [Header("Zoom Upgrade")]
    [SerializeField] private Button _zoomUpgradeBtn;
    [SerializeField] private TMP_Text _zoomUpgradeText;
    [SerializeField] private int[] _zoomUpgradeCosts = { 80, 150, 250 }; // 2x, 3x, 4x fiyatları

    [Header("Radius Upgrade")]
    [SerializeField] private Button _radiusUpgradeBtn;
    [SerializeField] private TMP_Text _radiusUpgradeText;
    [SerializeField] private int[] _radiusUpgradeCosts = { 60, 120, 200 };
    [SerializeField] private float _radiusBonusPerLevel = 0.25f;

    [Header("Restore Credibility")]
    [SerializeField] private Button _credibilityBtn;
    [SerializeField] private TMP_Text _credibilityBtnText;
    [SerializeField] private int _credibilityCost = 50;
    [SerializeField] private int _credibilityRestoreAmount = 25;

    private int _zoomLevelIndex;
    private int _radiusLevelIndex;

    private void OnEnable()
    {
        GameEvents.OnResourcesChanged += HandleResourcesChanged;

        _zoomUpgradeBtn.onClick.AddListener(BuyZoomUpgrade);
        _radiusUpgradeBtn.onClick.AddListener(BuyRadiusUpgrade);
        _credibilityBtn.onClick.AddListener(BuyCredibility);
        if (_resourceManager != null)
            RefreshUI(_resourceManager.Wealth);
    }

    private void OnDisable()
    {
        GameEvents.OnResourcesChanged -= HandleResourcesChanged;

        _zoomUpgradeBtn.onClick.RemoveListener(BuyZoomUpgrade);
        _radiusUpgradeBtn.onClick.RemoveListener(BuyRadiusUpgrade);
        _credibilityBtn.onClick.RemoveListener(BuyCredibility);
    }

    private void Start()
    {
        RefreshUI(_resourceManager.Wealth);
    }

    private void HandleResourcesChanged(int wealth, int credibility)
    {
        RefreshUI(wealth);
    }

    private void BuyZoomUpgrade()
    {
        if (_zoomLevelIndex >= _zoomUpgradeCosts.Length) return;

        int cost = _zoomUpgradeCosts[_zoomLevelIndex];
        if (!CanSafelyAfford(cost)) return;

        _zoomLevelIndex++;
        _resourceManager.ModifyWealth(-cost);
        _telescopeController.UnlockNextZoom();
        GameSounds.Play(SfxType.ShopBuy);
        RefreshUI(_resourceManager.Wealth);
    }

    private void BuyRadiusUpgrade()
    {
        if (_radiusLevelIndex >= _radiusUpgradeCosts.Length) return;

        int cost = _radiusUpgradeCosts[_radiusLevelIndex];
        if (!CanSafelyAfford(cost)) return;

        _radiusLevelIndex++;
        _resourceManager.ModifyWealth(-cost);
        _discoveryManager.UpgradeSearchRadius(_radiusBonusPerLevel);
        GameSounds.Play(SfxType.ShopBuy);
        RefreshUI(_resourceManager.Wealth);
    }

    private void BuyCredibility()
    {
        if (!CanSafelyAfford(_credibilityCost)) return;

        _resourceManager.ModifyWealth(-_credibilityCost);
        _resourceManager.ModifyCredibility(_credibilityRestoreAmount);
        GameSounds.Play(SfxType.ShopBuy);
        RefreshUI(_resourceManager.Wealth);
    }

    private void RefreshUI(int currentWealth)
    {
        // Zoom Upgrade
        if (_zoomLevelIndex < _zoomUpgradeCosts.Length)
        {
            int cost = _zoomUpgradeCosts[_zoomLevelIndex];
            _zoomUpgradeText.text = $"Unlock {_zoomLevelIndex + 2}x Zoom\n({cost} W)";
            _zoomUpgradeBtn.interactable = currentWealth > cost;
        }
        else
        {
            _zoomUpgradeText.text = "Zoom MAX";
            _zoomUpgradeBtn.interactable = false;
        }

        // Radius Upgrade
        if (_radiusLevelIndex < _radiusUpgradeCosts.Length)
        {
            int cost = _radiusUpgradeCosts[_radiusLevelIndex];
            _radiusUpgradeText.text = $"Wider Lens (+{_radiusBonusPerLevel})\n({cost} W)";
            _radiusUpgradeBtn.interactable = currentWealth > cost;
        }
        else
        {
            _radiusUpgradeText.text = "Lens MAX";
            _radiusUpgradeBtn.interactable = false;
        }

        // Credibility Restore
        _credibilityBtnText.text = $"+{_credibilityRestoreAmount} Credibility\n({_credibilityCost} W)";
        _credibilityBtn.interactable = currentWealth > _credibilityCost;
    }
    private bool CanSafelyAfford(int cost)
    {
        return _resourceManager.Wealth > cost;
    }
}