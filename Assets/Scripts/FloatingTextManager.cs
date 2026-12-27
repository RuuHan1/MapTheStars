using UnityEngine;

public class FloatingTextManager : MonoBehaviour
{
    private static FloatingTextManager _instance;

    [SerializeField] private FloatingText _prefab;
    [SerializeField] private RectTransform _container;
    [SerializeField] private InputHandler _inputHandler;
    [SerializeField] private Camera _uiCamera; // Canvas Overlay ise boş bırak

    private void Awake()
    {
        _instance = this;
    }

    private void OnDestroy()
    {
        if (_instance == this) _instance = null;
    }

    public static void Show(string message, Color color)
    {
        if (_instance == null || _instance._prefab == null || _instance._container == null)
            return;

        Vector2 screenPos = _instance._inputHandler.PointerPosition;
        _instance.SpawnAt(message, color, screenPos);
    }

    private void SpawnAt(string message, Color color, Vector2 screenPos)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_container, screenPos, _uiCamera, out Vector2 localPos))
            return;

        FloatingText instance = Instantiate(_prefab, _container);
        RectTransform rect = instance.GetComponent<RectTransform>();

        Vector2 offset = new Vector2(Random.Range(-15f, 15f), Random.Range(10f, 25f));
        rect.anchoredPosition = localPos + offset;

        instance.Initialize(message, color);
    }
}