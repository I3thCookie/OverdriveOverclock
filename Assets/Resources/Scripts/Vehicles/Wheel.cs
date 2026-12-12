using UnityEngine;

[System.Serializable]
[RequireComponent(typeof(WheelCollider))]
public sealed class Wheel
{
    public WheelCollider Collider;
    public Transform Mesh;

    [Header("Wheel Type")]
    public bool Drive;
    public bool Steer;
}