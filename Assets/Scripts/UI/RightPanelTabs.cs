using UnityEngine;
using UnityEngine.UI;

public class RightPanelTabs : MonoBehaviour
{
    [Header("Tab Buttons")]
    [SerializeField] private Button _mapTabBtn;
    [SerializeField] private Button _shopTabBtn;
    [SerializeField] private Button _controlsTabBtn;

    [Header("Tab Contents")]
    [SerializeField] private GameObject _mapContent;
    [SerializeField] private GameObject _shopContent;
    [SerializeField] private GameObject _controlsContent;

    [Header("Button Colors")]
    [SerializeField] private Color _activeColor = Color.white;
    [SerializeField] private Color _inactiveColor = new Color(0.75f, 0.75f, 0.75f, 1f);

    private void OnEnable()
    {
        _mapTabBtn.onClick.AddListener(ShowMap);
        _shopTabBtn.onClick.AddListener(ShowShop);
        _controlsTabBtn.onClick.AddListener(ShowControls);
    }

    private void OnDisable()
    {
        _mapTabBtn.onClick.RemoveListener(ShowMap);
        _shopTabBtn.onClick.RemoveListener(ShowShop);
        _controlsTabBtn.onClick.RemoveListener(ShowControls);
    }

    private void Start()
    {
        ShowMap();
    }

    public void ShowMap() => SetActiveTab(0);
    public void ShowShop() => SetActiveTab(1);
    public void ShowControls() => SetActiveTab(2);

    private void SetActiveTab(int index)
    {
        GameSounds.Play(SfxType.ButtonClick);
        _mapContent.SetActive(index == 0);
        _shopContent.SetActive(index == 1);
        _controlsContent.SetActive(index == 2);

        SetButtonVisual(_mapTabBtn, index == 0);
        SetButtonVisual(_shopTabBtn, index == 1);
        SetButtonVisual(_controlsTabBtn, index == 2);
    }

    private void SetButtonVisual(Button btn, bool isActive)
    {
        if (btn == null) return;
        btn.interactable = !isActive;

        if (btn.targetGraphic != null)
            btn.targetGraphic.color = isActive ? _activeColor : _inactiveColor;
    }
}