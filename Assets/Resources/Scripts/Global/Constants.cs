/// <summary>A static class containing all constants region grouped by origin class.</summary>
public static class Constants
{
    ///<see cref="Car"/>
    #region

    /// <summary>Default motor power.</summary>
    public const float MotorTorque = 800f;
    /// <summary>Default steering angle.</summary>
    public const float MaxSteerAngle = 800f;
    /// <summary>Default soft speed cap.</summary>
    public const float SoftMaxSpeed = 100f;

    #endregion

    ///<see cref="Rotator"/>
    #region

    /// <summary>Default frame count for a rotation to finish.</summary>
    public const float SecondsPerRotation = 0.5f;
    /// <summary>Minimum rotation duration (seconds).</summary>
    public const float MinDuration = 0.0001f;

    #endregion

    ///<see cref="StatModifier"/>
    #region 

    /// <summary>Default diminishing factor for stacking modifiers.</summary>
    public const float DefaultDiminishFactor = 0.5f;

    #endregion

    ///<see cref="INamed"/>
    #region

    /// <summary>Default name for INamed children.</summary>
    public const string PlaceholderName = "placeholer";

    #endregion
}