using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameEndUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputHandler _inputHandler;
    [SerializeField] private Camera _endMapCamera;

    [Header("Top Bar")]
    [SerializeField] private TMP_Text _constellationCounterText;

    [Header("End Screen Panel")]
    [SerializeField] private GameObject _endPanel;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _reasonText;
    [SerializeField] private Button _restartButton;

    [Header("End Map Preview")]
    [SerializeField] private Camera _mapCamera;
    [SerializeField] private MonoBehaviour _telescopeController; // Kamerayı geri çekmesini engellemek için
    [SerializeField] private Vector2 _worldBounds = new Vector2(10f, 10f); // SkyGenerator / MovingBodySpawner ile aynı sınır
    private bool _isGameEnded;

    private void OnEnable()
    {
        GameEvents.OnConstellationProgressChanged += HandleProgressChanged;
        GameEvents.OnGameWon += HandleGameWon;
        GameEvents.OnGameOver += HandleGameOver;

        if (_restartButton != null)
            _restartButton.onClick.AddListener(RestartGame);
    }

    private void OnDisable()
    {
        GameEvents.OnConstellationProgressChanged -= HandleProgressChanged;
        GameEvents.OnGameWon -= HandleGameWon;
        GameEvents.OnGameOver -= HandleGameOver;

        if (_restartButton != null)
            _restartButton.onClick.RemoveListener(RestartGame);
    }

    private void Start()
    {
        if (_endPanel != null) _endPanel.SetActive(false);
    }

    private void HandleProgressChanged(int completed, int total)
    {
        if (_constellationCounterText != null)
            _constellationCounterText.text = $"{completed}/{total}";
    }

    private void HandleGameWon()
    {
        if (_isGameEnded) return;
        ShowEndScreen("Sky Mapped!", "All constellations have been charted.");
    }

    private void HandleGameOver(string reason)
    {
        if (_isGameEnded) return;
        ShowEndScreen("Observatory Closed", reason);
    }

    private void ShowEndScreen(string title, string reason)
    {
        _isGameEnded = true;
        _inputHandler.DisableGameplayInput();

        if (_titleText != null) _titleText.text = title;
        if (_reasonText != null) _reasonText.text = reason;
        if (_endPanel != null) _endPanel.SetActive(true);
        //if (_telescopeController != null)
        //    _telescopeController.enabled = false;

        //if (_mapCamera != null)
        //{
        //    _mapCamera.transform.position = new Vector3(0f, 0f, _mapCamera.transform.position.z);

        //    // Haritanın hem yatay hem dikey olarak tamamen sığacağı orthographicSize
        //    float requiredSize = Mathf.Max(_worldBounds.y, _worldBounds.x / _mapCamera.aspect);
        //    _mapCamera.orthographicSize = requiredSize;
        //    _mapCamera.Render();
        //}
        if (_endMapCamera != null)
            _endMapCamera.Render();
    }

    private void RestartGame()
    {
        GameSounds.Play(SfxType.ButtonClick);
        GameSounds.PlayMusic(MusicType.MainTheme);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}