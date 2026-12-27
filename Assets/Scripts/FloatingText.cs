using TMPro;
using UnityEngine;

public class FloatingText : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;
    [SerializeField] private float _duration = 0.9f;
    [SerializeField] private float _floatSpeed = 55f;

    private RectTransform _rectTransform;
    private Color _startColor;
    private float _elapsed;

    public void Initialize(string message, Color color)
    {
        _rectTransform = GetComponent<RectTransform>();
        _text.text = message;
        _startColor = color;
        _text.color = color;
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        float t = _elapsed / _duration;

        if (t >= 1f)
        {
            Destroy(gameObject);
            return;
        }

        _rectTransform.anchoredPosition += Vector2.up * (_floatSpeed * Time.deltaTime);

        Color c = _startColor;
        c.a = Mathf.Lerp(1f, 0f, t * t); // Sona doğru hızlanarak kaybolur
        _text.color = c;
    }
}