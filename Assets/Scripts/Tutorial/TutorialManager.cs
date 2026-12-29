using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    private static bool _completedThisSession;

    [Header("UI")]
    [SerializeField] private GameObject _panel;
    [SerializeField] private TMP_Text _instructionText;
    [SerializeField] private Button _skipButton;
    [SerializeField] private Button _nextButton; // Sadece son adımda "Got it" olarak görünür

    private int _step = 0;
    private bool _isTransitioning;

    private readonly string[] _steps =
    {
        "1/4: Move the telescope with WASD / Arrows or Right-Click + Drag.",
        "2/4: Spot a star in the telescope, then Left-Click on the Star Map to mark it.",
        "3/4: Left-Click & Drag between two discovered stars on the Map to connect them.",
        "4/4: Use the Shop to unlock higher Zoom. Chart all constellations before Wealth or Credibility hits 0!"
    };

    private void OnEnable()
    {
        GameEvents.OnBodyDiscovered += HandleBodyDiscovered;
        _skipButton.onClick.AddListener(EndTutorial);
        if (_nextButton != null) _nextButton.onClick.AddListener(EndTutorial);
    }

    private void OnDisable()
    {
        GameEvents.OnBodyDiscovered -= HandleBodyDiscovered;
        _skipButton.onClick.RemoveListener(EndTutorial);
        if (_nextButton != null) _nextButton.onClick.RemoveListener(EndTutorial);
    }

    private void Start()
    {
        if (_completedThisSession)
        {
            _panel.SetActive(false);
            return;
        }

        ShowStep(0);
    }

    private void HandleBodyDiscovered(CelestialBodyData body)
    {
        CompleteStep(1);
    }

    public void CompleteStep(int stepIndex, float delay = 0f)
    {
        if (_completedThisSession || _step != stepIndex || _isTransitioning) return;

        if (delay > 0f)
            StartCoroutine(AdvanceAfterDelay(delay));
        else
            AdvanceStep();
    }

    private void ShowStep(int index)
    {
        _panel.SetActive(true);
        _instructionText.text = _steps[index];

        bool isLastStep = index == _steps.Length - 1;
        if (_nextButton != null) _nextButton.gameObject.SetActive(isLastStep);
    }

    private void EndTutorial()
    {
        _completedThisSession = true;
        _panel.SetActive(false);
    }
    private System.Collections.IEnumerator AdvanceAfterDelay(float delay)
    {
        _isTransitioning = true;
        yield return new WaitForSeconds(delay);
        _isTransitioning = false;
        AdvanceStep();
    }

    private void AdvanceStep()
    {
        _step++;
        if (_step >= _steps.Length)
            EndTutorial();
        else
            ShowStep(_step);
    }
}