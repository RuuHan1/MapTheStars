using System.Collections.Generic;
using UnityEngine;

public class SkyGenerator : MonoBehaviour
{
    [Header("World Bounds")]
    [SerializeField] private Vector2 _worldSize = new Vector2(40f, 40f);
    [SerializeField] private int _gridColumns = 8;
    [SerializeField] private int _gridRows = 8;
    [SerializeField] private float _jitterRatio = 0.35f;

    [Header("Constellations")]
    [SerializeField] private int _constellationCount = 6;
    [SerializeField] private int _minStarsPerConstellation = 4;
    [SerializeField] private int _maxStarsPerConstellation = 6;
    [SerializeField] private int _guaranteedZoom1Constellations = 2;

    [Header("Prefabs")]
    [SerializeField] private StarVisual _starPrefab;
    [SerializeField] private Transform _skyParent;
    [Header("Sprites")]
    [SerializeField] private Sprite _starSprite;
    [SerializeField] private Sprite _planetSprite;
    [Header("Planets")]
    [SerializeField] private int _planetCount = 5;
    public CelestialBodyData[] Bodies { get; private set; }
    public List<ConstellationData> Constellations { get; private set; } = new List<ConstellationData>();

    private void Awake()
    {
        GenerateSky();
    }

    public void GenerateSky()
    {
        ClearExisting();
        GenerateStarGrid();
        BuildConstellations();
        AssignPlanets();
        SpawnVisuals();
    }

    private void ClearExisting()
    {
        Constellations.Clear();
        if (_skyParent == null) return;

        for (int i = _skyParent.childCount - 1; i >= 0; i--)
        {
            Destroy(_skyParent.GetChild(i).gameObject);
        }
    }

    private void GenerateStarGrid()
    {
        int totalCells = _gridColumns * _gridRows;
        Bodies = new CelestialBodyData[totalCells];

        float cellW = _worldSize.x / _gridColumns;
        float cellH = _worldSize.y / _gridRows;
        float startX = -_worldSize.x * 0.5f;
        float startY = -_worldSize.y * 0.5f;

        int index = 0;
        for (int x = 0; x < _gridColumns; x++)
        {
            for (int y = 0; y < _gridRows; y++)
            {
                float centerX = startX + (x + 0.5f) * cellW;
                float centerY = startY + (y + 0.5f) * cellH;

                float offsetX = Random.Range(-cellW * _jitterRatio, cellW * _jitterRatio);
                float offsetY = Random.Range(-cellH * _jitterRatio, cellH * _jitterRatio);

                Bodies[index] = new CelestialBodyData
                {
                    Id = index,
                    Type = BodyType.Star,
                    Position = new Vector2(centerX + offsetX, centerY + offsetY),
                    MinZoomLevel = Random.Range(1, 5), // 1x - 4x arası
                    ConstellationId = -1,
                    IsDiscovered = false
                };
                index++;
            }
        }
    }

    private void BuildConstellations()
    {
        List<int> availableIds = new List<int>(Bodies.Length);
        for (int i = 0; i < Bodies.Length; i++) availableIds.Add(i);

        for (int c = 0; c < _constellationCount; c++)
        {
            if (availableIds.Count < _minStarsPerConstellation) break;

            int starCount = Random.Range(_minStarsPerConstellation, _maxStarsPerConstellation + 1);
            starCount = Mathf.Min(starCount, availableIds.Count);

            ConstellationData constellation = new ConstellationData { Id = c };

            // Rastgele bir başlangıç yıldızı seç
            int seedListIdx = Random.Range(0, availableIds.Count);
            int seedId = availableIds[seedListIdx];
            availableIds.RemoveAt(seedListIdx);

            constellation.StarIds.Add(seedId);
            Bodies[seedId].ConstellationId = c;

            // En yakın boş yıldızları ekleyip en yakın grup üyesine bağla (MST mantığı)
            for (int s = 1; s < starCount; s++)
            {
                int bestCandidateId = -1;
                int bestParentId = -1;
                float bestDistSqr = float.MaxValue;

                for (int i = 0; i < availableIds.Count; i++)
                {
                    int candidateId = availableIds[i];
                    Vector2 candPos = Bodies[candidateId].Position;

                    for (int j = 0; j < constellation.StarIds.Count; j++)
                    {
                        int memberId = constellation.StarIds[j];
                        float distSqr = (candPos - Bodies[memberId].Position).sqrMagnitude;
                        if (distSqr < bestDistSqr)
                        {
                            bestDistSqr = distSqr;
                            bestCandidateId = candidateId;
                            bestParentId = memberId;
                        }
                    }
                }

                if (bestCandidateId == -1) break;

                availableIds.Remove(bestCandidateId);
                constellation.StarIds.Add(bestCandidateId);
                Bodies[bestCandidateId].ConstellationId = c;
                constellation.RequiredEdges.Add((bestParentId, bestCandidateId));
            }

            // İlk birkaç takımyıldızının 1x zoomda tamamen görünür olmasını garantile
            int maxZoomForThis = c < _guaranteedZoom1Constellations ? 1 : Random.Range(2, 5);
            for (int i = 0; i < constellation.StarIds.Count; i++)
            {
                int id = constellation.StarIds[i];
                Bodies[id].MinZoomLevel = Mathf.Min(Bodies[id].MinZoomLevel, maxZoomForThis);
            }

            Constellations.Add(constellation);
        }
    }

    private void SpawnVisuals()
    {
        for (int i = 0; i < Bodies.Length; i++)
        {
            CelestialBodyData body = Bodies[i];
            StarVisual visual = Instantiate(_starPrefab, body.Position, Quaternion.identity, _skyParent);
            float scale = Mathf.Lerp(0.45f, 0.2f, (body.MinZoomLevel - 1) / 3f);

            if (body.Type == BodyType.Planet)
            {
                visual.Init(body.MinZoomLevel, scale, _starSprite, _planetSprite, 4);
            }
            else
            {
                visual.Init(body.MinZoomLevel, scale, _starSprite);
            }
        }
    }
    private void AssignPlanets()
    {
        int assigned = 0;
        for (int i = 0; i < Bodies.Length && assigned < _planetCount; i++)
        {
            if (Bodies[i].ConstellationId != -1) continue;

            Bodies[i].Type = BodyType.Planet;
            Bodies[i].MinZoomLevel = 3; // 2x - 4x arası
            assigned++;
        }
    }
    // Scene penceresinde takımyıldızı şekillerini anında kontrol etmek için
    private void OnDrawGizmos()
    {
        if (Bodies == null || Constellations == null) return;

        Gizmos.color = Color.cyan;
        for (int c = 0; c < Constellations.Count; c++)
        {
            var edges = Constellations[c].RequiredEdges;
            for (int e = 0; e < edges.Count; e++)
            {
                Vector3 posA = Bodies[edges[e].a].Position;
                Vector3 posB = Bodies[edges[e].b].Position;
                Gizmos.DrawLine(posA, posB);
            }
        }
    }
}