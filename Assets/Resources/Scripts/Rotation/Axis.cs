using System;
using UnityEngine;

public enum Axis: int { X, Y, Z }

public static class AxisExtensions
{
    public static Vector3 GetRotationVector(this Axis axis) =>
        axis switch
        {
            Axis.X => Vector3.right,
            Axis.Y => Vector3.up,
            Axis.Z => Vector3.forward,
            _ => throw new AxisNotClassifiedException(
                $"Axis variable value not part of Axis enum : {axis}"
            )
        };
}

public class AxisNotClassifiedException : Exception
{
    public AxisNotClassifiedException(string message) : base(message) { }
}