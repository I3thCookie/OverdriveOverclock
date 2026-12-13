using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// A generator that uses the pool of given map chunks (100x100 prefabs) to generate a map.
/// </summary>
public sealed class MapGenerator : MonoBehaviour
{    
    // Car gets moved to 0f, 5f, 0f (respawn / next stage)
    public static event Action MapBuilt;

    [Header("Map Size (Chunks)")]
    [SerializeField] private int MapX = Constants.MapX;
    [SerializeField] private int MapZ = Constants.MapZ;

    [Header("Generation")]
    [Tooltip("Seed to determine all the generation randomness (Map only)")]
    [SerializeField] private int Seed = 0;

    [Header("Chunks")]
    [SerializeField] private List<Chunk> ChunkPrefabs = new();

    private readonly List<Chunk> ChunkVariants = new(); // all ChunkPrefabs in distinct rotations
    private readonly List<Chunk> Map = new(); // row by row : i = z * MapX + x

    private bool IsGenerated = false;

    public int X => MapX;
    public int Z => MapZ;
    public float ChunkSize => Constants.ChunkSize;

    void Awake()
    {
        MapX = Math.Abs(MapX);
        MapZ = Math.Abs(MapZ);

        if (ChunkPrefabs.Count == 0)
            throw new ArgumentNullException($"Map has no prefabs to generate from, {this}");
        
        foreach (Chunk prefab in ChunkPrefabs)
        {
            if (prefab.RootPlane == null || prefab.RoadWays == null) continue;
            ChunkVariants.AddRange(GetUniqueRotations(prefab));
        }
    }

    void Start() => GenerateMap();

    public bool GenerateMap()
    {
        if (IsGenerated || MapX == 0 || MapZ == 0) return false;
        System.Random random = new(Seed);

        for (int i = 0; i < MapX * MapZ; i++)
        {
            if (!TryGenerateChunk(random, i, out Chunk chunk))
            {
                Debug.LogError($"No chunk fits : ({i % MapX}, {i / MapX}) {this}");
                DestroyExistingChunks();
                return false;
            }
            Map.Add(chunk);
        }

        IsGenerated = true;
        MapBuilt?.Invoke();
        return true;
    }

    public bool ClearMap()
    {
        if (!IsGenerated) return false;
        DestroyExistingChunks();

        IsGenerated = false;
        Map.Clear();
        return true;
    }

    private void DestroyExistingChunks()
    {
        foreach (Chunk chunk in Map)
        {
            if (chunk.RootPlane == null) continue;
            chunk.RootPlane.SetActive(false);
            Destroy(chunk.RootPlane);
        }
        Map.Clear();
    }

    private bool TryGenerateChunk(System.Random random, int index, out Chunk chunk)
    {
        chunk = default;

        var (r, f) = GetRequireAndFree(index);
        var c = GetCandidates(r, f);

        if (c.Count == 0) return false;

        int x = index % MapX;
        int z = index / MapX;

        // Creating the chunk
        Chunk chosenChunk = c[random.Next(c.Count)];
        chunk = chosenChunk.Instantiate(new Vector3(
            x * Constants.ChunkSize, 0f, z * Constants.ChunkSize), transform);
        chunk.RootPlane.name = $"Chunk:{x}_{z}";
        return true;
    }

    // sorting all directions by required or free to choose
    private (List<ChunkRoad>, List<ChunkRoad>) GetRequireAndFree(int index)
    {
        List<ChunkRoad> require = new(4);
        List<ChunkRoad> free = new(4);

        foreach ((ChunkRoad direction, int coordinate) in GetOrthogonalCoordinates(index))
        {
            if (coordinate < Map.Count)
            {
                if (Map[coordinate].HasRoad(direction.Shift(2)))
                require.Add(direction);
            }
            else free.Add(direction);
        }

        return (require, free);
    }

    // finding all fitting candidates
    private List<Chunk> GetCandidates(List<ChunkRoad> require, List<ChunkRoad> free)
    {
        List<Chunk> candidates = new();

        foreach (Chunk variant in ChunkVariants)
        {
            if (!require.All(variant.HasRoad)) continue;
            if (!variant.RoadWays.All(c => require.Contains(c) || free.Contains(c))) continue;
            candidates.Add(variant);
        }

        return candidates;
    }

    private IEnumerable<(ChunkRoad Direction, int Index)> GetOrthogonalCoordinates(int index)
    {
        if (index < 0 || index >= MapZ * MapX) yield break;

        int x = index % MapX;
        int z = index / MapX;

        foreach (ChunkRoad direction in ChunkRoadExtensions.Directions)
        {
            (Axis axis, bool negative) = direction.FromDirection();
            int offset = negative ? -1 : 1;
            int newX = x + (axis == Axis.X ? offset : 0);
            int newZ = z + (axis == Axis.Z ? offset : 0);

            if (newX >= 0 && newX < MapX && newZ >= 0 && newZ < MapZ)
                yield return (direction, newZ * MapX + newX);
        }
    }

    /// <summary>
    /// The original and every rotation that gives a different layout.
    /// 1 -> +90 degrees, 2 -> +180 degrees, etc.
    /// </summary>
    private static IReadOnlyList<Chunk> GetUniqueRotations(Chunk chunk)
    {
        List<Chunk> unique = new() { chunk };
        for (int r = 1; r < 4; r++)
        {
            Chunk rotated = chunk.Rotated(r);
            if (!unique.Any(c => c.IsEquivalent(rotated)))
                unique.Add(rotated);
        }
        return unique;
    }
}