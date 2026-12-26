using System;
using UnityEngine;

public static class GameEvents
{
    public static event Action<int, int> OnZoomChanged;
    public static event Action<Vector2> OnMapClicked;
    public static event Action<int, int> OnResourcesChanged;
    public static event Action<CelestialBodyData> OnBodyDiscovered;
    public static event Action<string> OnGameOver;
    public static event Action<int, int> OnConstellationProgressChanged;
    public static event Action OnGameWon;
    public static void RaiseZoomChanged(int currentZoom, int maxUnlockedZoom)
        => OnZoomChanged?.Invoke(currentZoom, maxUnlockedZoom);

    public static void RaiseMapClicked(Vector2 worldPosition)
        => OnMapClicked?.Invoke(worldPosition);

    public static void RaiseResourcesChanged(int wealth, int credibility)
        => OnResourcesChanged?.Invoke(wealth, credibility);

    public static void RaiseBodyDiscovered(CelestialBodyData body)
        => OnBodyDiscovered?.Invoke(body);

    public static void RaiseGameOver(string reason)
        => OnGameOver?.Invoke(reason);
    public static void RaiseConstellationProgressChanged(int completed, int total)
        => OnConstellationProgressChanged?.Invoke(completed, total);

    public static void RaiseGameWon()
        => OnGameWon?.Invoke();
}