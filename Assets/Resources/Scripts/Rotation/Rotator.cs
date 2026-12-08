using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public readonly struct Rotation
{
    public readonly float Duration; // In seconds
    public readonly float Angle;
    public readonly Vector3 Axis;

    public Rotation(float duration, float angle, Axis axis)
    {
        Duration = Mathf.Max(Constants.MinDuration,
            duration > 0f ? duration : Constants.SecondsPerRotation);
        Angle = angle;
        Axis = axis.GetAxisVector().normalized;
    }
}

/// <summary>Object rotator that always rotates around local axes.</summary>
public sealed class Rotator : MonoBehaviour
{
    [Tooltip("Object to be rotated")]
    [SerializeField] private GameObject RotationTargetObject;

    public bool HasRotation { get; private set; } = false;
    // Seconds elapsed in CurrentRotation
    public float RotationTime { get; private set; } = 0;
    public Rotation CurrentRotation { get; private set; }
    // Object Rotation when CurrentRotation started
    public Quaternion StartRotation { get; private set; }

    private readonly Queue<Rotation> _Rotations = new();
    public IReadOnlyList<Rotation> Rotations => _Rotations.ToList();

    public bool IsRotating => HasRotation || _Rotations.Count > 0;
    public float RotationProgress =>
        HasRotation ? Mathf.Clamp01((float)RotationTime / CurrentRotation.Duration): 0f;

    public void EnqueueRotation(Rotation rotation) => _Rotations.Enqueue(rotation);
    public void EnqueueRotation(float duration, float angle, Axis axis) =>
        _Rotations.Enqueue(new Rotation(duration, angle, axis));

    public void ClearRotationQueue() => _Rotations.Clear();

    /// <summary>
    /// Leftover time from a finished rotation carries into the next one,
    /// keeping chained rotations smooth and correctly timed at any frame rate.
    /// </summary>
    void Update()
    {
        float remaining = Time.deltaTime;
        while (TryStartRotation())
        {
            RotationTime += remaining;
            if (RotationTime < CurrentRotation.Duration)
            {
                RotationTargetObject.transform.rotation = RotationAt(RotationProgress);
                return;
            }

            remaining = RotationTime - CurrentRotation.Duration;
            RotationTargetObject.transform.rotation = RotationAt(1f).normalized; // Exact landing
            HasRotation = false;
        }
    }

    private bool TryStartRotation()
    {
        if (HasRotation) return true;
        if (_Rotations.Count == 0) return false;

        CurrentRotation = _Rotations.Dequeue();
        StartRotation = RotationTargetObject.transform.rotation;
        RotationTime = 0f;
        HasRotation = true;
        return true;
    }

    /// <summary>Returns the Rotation after some "t" progress of CurrentRotation.</summary>
    /// <remarks>Forces rotations to go in the intended direction, while Slerp takes the shortest path.</remarks>
    private Quaternion RotationAt(float t) =>
        StartRotation * Quaternion.AngleAxis(CurrentRotation.Angle * t, CurrentRotation.Axis);
}