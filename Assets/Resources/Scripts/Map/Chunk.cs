using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum ChunkRoad: int { North, East, South, West }

public static class ChunkRoadExtensions
{
    private static readonly int RoadCount = Enum.GetValues(typeof(ChunkRoad)).Length;
    public static readonly ChunkRoad[] Directions = (ChunkRoad[])Enum.GetValues(typeof(ChunkRoad));

    public static ChunkRoad ToDirection(this Axis axis, bool negative = false) =>
        axis switch
        {
            Axis.X => !negative ? ChunkRoad.East : ChunkRoad.West,
            Axis.Z => !negative ? ChunkRoad.North : ChunkRoad.South,
            _ => throw new ArgumentOutOfRangeException(
                $"Argument was not recognized : {axis} {negative}")
        };

    public static (Axis, bool) FromDirection(this ChunkRoad chunkRoad) =>
        chunkRoad switch
        {
            ChunkRoad.North => (Axis.Z, false),
            ChunkRoad.East => (Axis.X, false),
            ChunkRoad.South => (Axis.Z, true),
            ChunkRoad.West => (Axis.X, true),
            _ => throw new ArgumentOutOfRangeException(
                $"Argument was not recognized : {chunkRoad}")
        };

    public static ChunkRoad Shift(this ChunkRoad road, int shift = 1) =>
        (ChunkRoad)((((int)road + shift) % RoadCount + RoadCount) % RoadCount);
}

public enum ChunkType: int { None, Cap, Road, ThreeWay, FourWay }

[System.Serializable]
public struct Chunk
{
    [Tooltip("The base plate of the chunk (100x100)")]
    public GameObject RootPlane;
    [Tooltip("Which directions can enter and exit this chunk (roads)")]
    public List<ChunkRoad> RoadWays;

    [NonSerialized] public int Rotation; // 90 degree rotations

    public ChunkType Type => (ChunkType)RoadWays.Count;
    public Vector3 Position => RootPlane.transform.position;

    public Chunk(GameObject rootPlane, IEnumerable<ChunkRoad> roadWays, int rotation = 0)
    {
        RootPlane = rootPlane;
        RoadWays = new(roadWays.Distinct());
        Rotation = rotation;
    }

    public Chunk Rotated(int rotation = 1) =>
        new(RootPlane, RoadWays.Select(r => r.Shift(rotation)), Rotation + rotation);

    public Chunk Instantiate(Vector3 position, Transform parent = null)
    {
        Quaternion rotation = Quaternion.Euler(0f, Rotation * 90f, 0f) * RootPlane.transform.rotation;
        GameObject instance = UnityEngine.Object.Instantiate(RootPlane, position, rotation, parent);
        return new Chunk(instance, RoadWays, Rotation);
    }

    public bool HasRoad(ChunkRoad chunkRoad) => RoadWays.Contains(chunkRoad);

    public bool IsEquivalent(Chunk other) => RoadWays.ToHashSet().SetEquals(other.RoadWays);
    public bool IsEquivalent(List<ChunkRoad> otherRoadWays) => RoadWays.ToHashSet().SetEquals(otherRoadWays);
}