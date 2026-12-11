using UnityEngine;

[System.Serializable]
[RequireComponent(typeof(WheelCollider))]
public sealed class Wheel
{
    [field: SerializeField] public WheelCollider Collider { get; private set; }
    [field: SerializeField] public Transform Mesh { get; private set; }
    [Header("Wheel Type")]
    public bool Drive;
    public bool Steer;
}