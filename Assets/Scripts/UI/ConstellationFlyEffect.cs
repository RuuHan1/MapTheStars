using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConstellationFlyEffect : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera _mapCamera;         // Haritayı çeken kamera (DiscoveredMap)
    [SerializeField] private RectTransform _canvasRect; // Ana Canvas'ın RectTransform'u
    [SerializeField] private RectTransform _targetCounter; // Yukarıdaki sayaç objesi
    [SerializeField] private RectTransform _mapRawImageRect;  // Harita görüntüsünün RectTransform'u

    [Header("Visual Settings")]
    [SerializeField] private Color _effectColor = new Color(1f, 0.92f, 0.55f, 1f);
    [SerializeField] private float _lineThickness = 3f;
    [SerializeField] private float _starSize = 8f;
    [SerializeField] private float _duration = 0.75f;
    [SerializeField] private float _arcHeight = 60f;    // Uçuş yayının yüksekliği

    public void Play(List<Vector2> starWorldPositions, List<(Vector2 a, Vector2 b)> edgeWorldPositions)
    {
        if (_mapCamera == null || _canvasRect == null || _targetCounter == null) return;
        StartCoroutine(FlyRoutine(starWorldPositions, edgeWorldPositions));
    }

    private IEnumerator FlyRoutine(List<Vector2> stars, List<(Vector2 a, Vector2 b)> edges)
    {
        // 1. Takımyıldızının harita üzerindeki gerçek Canvas merkezini hesapla
        Vector3 centerPos = Vector3.zero;
        for (int i = 0; i < stars.Count; i++)
            centerPos += WorldToMapCanvasPos(stars[i]);
        centerPos /= Mathf.Max(1, stars.Count);

        // 2. Geçici taşıyıcı UI objesini tam haritadaki merkeze koy
        GameObject groupObj = new GameObject("FlyingConstellation", typeof(RectTransform), typeof(CanvasGroup));
        groupObj.transform.SetParent(_canvasRect, false);

        RectTransform groupRect = groupObj.GetComponent<RectTransform>();
        CanvasGroup canvasGroup = groupObj.GetComponent<CanvasGroup>();
        canvasGroup.blocksRaycasts = false;
        groupRect.position = centerPos;

        // 3. Çizgileri ve noktaları groupRect'in yerel koordinatında çiz (Canvas Scaler ile tam uyumlu)
        for (int i = 0; i < edges.Count; i++)
        {
            Vector2 pA = groupRect.InverseTransformPoint(WorldToMapCanvasPos(edges[i].a));
            Vector2 pB = groupRect.InverseTransformPoint(WorldToMapCanvasPos(edges[i].b));
            CreateUILine(groupRect, pA, pB);
        }

        for (int i = 0; i < stars.Count; i++)
        {
            Vector2 p = groupRect.InverseTransformPoint(WorldToMapCanvasPos(stars[i]));
            CreateUIDot(groupRect, p);
        }

        // 4. Sayaca doğru yay çizerek küçülerek uç
        Vector3 startPos = groupRect.position;
        Vector3 endPos = _targetCounter.position;
        float elapsed = 0f;

        while (elapsed < _duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _duration);
            float ease = t * t * (3f - 2f * t); // SmoothStep

            Vector3 pos = Vector3.Lerp(startPos, endPos, ease);
            pos.y += Mathf.Sin(t * Mathf.PI) * _arcHeight;
            groupRect.position = pos;

            groupRect.localScale = Vector3.one * Mathf.Lerp(1f, 0.15f, ease);
            canvasGroup.alpha = t > 0.75f ? Mathf.Lerp(1f, 0f, (t - 0.75f) / 0.25f) : 1f;

            yield return null;
        }

        Destroy(groupObj);

        // 5. Sayaçta kısa bir büyüme (punch) efekti
        StartCoroutine(PunchTarget(_targetCounter));
    }

    private void CreateUILine(RectTransform parent, Vector2 a, Vector2 b)
    {
        GameObject lineObj = new GameObject("Line", typeof(RectTransform), typeof(Image));
        lineObj.transform.SetParent(parent, false);

        Image img = lineObj.GetComponent<Image>();
        img.color = _effectColor;
        img.raycastTarget = false;

        RectTransform rt = lineObj.GetComponent<RectTransform>();
        Vector2 dir = b - a;
        rt.anchoredPosition = (a + b) * 0.5f;
        rt.sizeDelta = new Vector2(dir.magnitude, _lineThickness);
        rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
    }

    private void CreateUIDot(RectTransform parent, Vector2 pos)
    {
        GameObject dotObj = new GameObject("Star", typeof(RectTransform), typeof(Image));
        dotObj.transform.SetParent(parent, false);

        Image img = dotObj.GetComponent<Image>();
        img.color = Color.white;
        img.raycastTarget = false;

        RectTransform rt = dotObj.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(_starSize, _starSize);
    }

    private IEnumerator PunchTarget(RectTransform target)
    {
        Vector3 baseScale = Vector3.one;
        float t = 0f;
        const float punchDur = 0.2f;

        while (t < punchDur)
        {
            t += Time.deltaTime;
            float s = 1f + Mathf.Sin((t / punchDur) * Mathf.PI) * 0.22f;
            target.localScale = baseScale * s;
            yield return null;
        }

        target.localScale = baseScale;
    }
    private Vector3 WorldToMapCanvasPos(Vector2 worldPos)
    {
        Vector3 vp = _mapCamera.WorldToViewportPoint(worldPos);
        Rect rect = _mapRawImageRect.rect;
        Vector3 localPos = new Vector3(
            Mathf.Lerp(rect.xMin, rect.xMax, vp.x),
            Mathf.Lerp(rect.yMin, rect.yMax, vp.y),
            0f
        );
        return _mapRawImageRect.TransformPoint(localPos);
    }
}