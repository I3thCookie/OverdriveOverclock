using UnityEngine;

/// <summary>A static class containing all constants region grouped by origin class.</summary>
public static class Constants
{
    /// <see cref="Car"/>
    #region

    /// <summary>Default center of mass offset.</summary>
    public readonly static Vector3 CenterMassOffset = new(0f, -0.5f, 0f);
    /// <summary>Frames to steer from 0 to 1.</summary>
    public const float SteerFrames = 3f;
    /// <summary>Frames to steer from 1 to 0.</summary>
    public const float ReturnFrames = 5f;
    /// <summary>Default braking power.</summary>
    public const float BrakeTorque = 1500f;
    /// <summary>Default motor power.</summary>
    public const float MotorTorque = 800f;
    /// <summary>Default steering angle.</summary>
    public const float MaxSteerAngle = 30f;
    /// <summary>Default soft speed cap.</summary>
    public const float SoftMaxSpeed = 200f;
    /// <summary>Default jump force direction and strength.</summary>
    public readonly static Vector3 JumpForce = new(0f, 10000f, 0f);
    /// <summary>Default jump count.</summary>
    public const int BaseJumps = 1;
    /// <summary>Multiplier for switching steering directions.</summary>
    public const float SteeringSnapThroughRate = 1.75f;

    #endregion

    /// <see cref="Consumable"/>
    #region

    public const int MaxConsumableStack = 64;

    #endregion

    /// <see cref="GameAction"/>
    #region

    public const float MaxIdleBonusSeconds = 5f;

    #endregion

    /// <see cref="HitableObject"/>
    #region

    public const float BaseCollisionScore = 250f;

    public const float DestoryWaitTime = 2.5f;

    #endregion

    /// <see cref="MapGenerator"/>
    #region

    public const int MapX = 50;
    public const int MapZ = 50;
    /// <summary>Prefab size (all are squares).</summary>
    public const float ChunkSize = 100f;
    /// <summary>Offsets for orthogonal connections : N E S W.</summary>
    public static readonly (int dx, int dz)[] Orthogonal = { (0, 1), (1, 0), (0, -1), (-1, 0) };

    #endregion

    /// <see cref="Rotator"/>
    #region

    /// <summary>Default seconds for a rotation to finish.</summary>
    public const float SecondsPerRotation = 0.5f;
    /// <summary>Minimum rotation duration (seconds).</summary>
    public const float MinDuration = 0.0001f;

    #endregion

    /// <see cref="Scoring"/>
    #region

    public const int NumHalfSeconds = 15;

    #endregion

    /// <see cref="StatModifier"/>
    #region

    /// <summary>Default diminishing factor for stacking modifiers.</summary>
    public const float DefaultDiminishFactor = 0.5f;

    #endregion

    /// <see cref="Timer"/>
    #region

    /// <summary>Starting time for timer (seconds).</summary>
    public const float StartingTime = 300f;

    #endregion

    /// <see cref="INamed"/>
    #region

    /// <summary>Default name for INamed children.</summary>
    public const string PlaceholderString = "placeholer";

    #endregion
}