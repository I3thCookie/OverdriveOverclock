using UnityEngine;

[DefaultExecutionOrder(100)]
public sealed class TargetSpawner : MonoBehaviour
{
    [Header("Generator")]
    [SerializeField] private MapGenerator Generator = null;

    [Header("Prefab")]
    [SerializeField] private GameObject Prefab = null;
    [SerializeField] private Vector3 halfExtents = new(1.5f, 1.5f, 1.5f);

    [Header("Customization")]
    [SerializeField, Min(0)] private int ObjectCount = 100;
    [SerializeField, Min(1)] private int MaxAttemptsPerObject = 10;
    [SerializeField] private float MaxY = 500f;
    [SerializeField] private LayerMask GroundMask = ~0;
    [SerializeField] private LayerMask OccupiedMask = ~0;
    [SerializeField] private bool AllowStacking = false;

    private Vector2 Area;

    void Awake()
    {
        if (Generator == null) Debug.Log($"No generator is set {this}");

        Area = new(Generator.X * Generator.ChunkSize, Generator.Z * Generator.ChunkSize);
    }

    void Start()
    {
        for (int i = 0; i < ObjectCount; i++)
        {
            for (int attempt = 0; attempt < MaxAttemptsPerObject; attempt++)
            {
                Vector2 xz = new(
                    transform.position.x + Random.Range(-Area.x, Area.x) * 0.5f,
                    transform.position.z + Random.Range(-Area.y, Area.y) * 0.5f);

                if (TryFindSurface(xz, out Vector3 pos))
                {
                    Instantiate(Prefab, pos, Quaternion.identity, transform);
                    break;
                }
            }
        }
    }

    private bool TryFindSurface(Vector2 xz, out Vector3 pos)
    {
        pos = default;
        Vector3 origin = new(xz.x, MaxY + halfExtents.y, xz.y);

        if (!Physics.BoxCast(origin, halfExtents, Vector3.down, out RaycastHit hit,
                Quaternion.identity, Mathf.Infinity, GroundMask | OccupiedMask,
                QueryTriggerInteraction.Ignore))
            return false; // nothing below

        bool hitGround = (GroundMask.value & (1 << hit.collider.gameObject.layer)) != 0;
        if (!hitGround && !AllowStacking) return false;

        pos = origin + Vector3.down * hit.distance - Vector3.up * (halfExtents.y - 0.01f);
        return true;
    }
}