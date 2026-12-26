using System.Collections.Generic;
using UnityEngine;

public enum BodyType { Star, Planet, Comet, Meteor }

public struct CelestialBodyData
{
    public int Id;
    public BodyType Type;
    public Vector2 Position;
    public int MinZoomLevel;     // 1, 2, 3, 4
    public int ConstellationId;  // Takımyıldızına ait değilse -1
    public bool IsDiscovered;
}

public class ConstellationData
{
    public int Id;
    public List<int> StarIds = new List<int>();
    public List<(int a, int b)> RequiredEdges = new List<(int a, int b)>();
    public bool IsCompleted;
    public List<(int a, int b)> ConnectedEdges = new List<(int a, int b)>();
}