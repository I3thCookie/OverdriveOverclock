/// <summary>A static class containing all constants region grouped by origin class.</summary>
public static class Constants
{
    ///<see cref="Rotator"/>
    #region

    /// <summary>Default frame count for a rotation to finish.</summary>
    public const float SecondsPerRotation = 0.5f;
    /// <summary>Minimum rotation duration (seconds).</summary>
    public const float MinDuration = 0.0001f;

    #endregion

    ///<see cref="StatModifier"/>
    #region 

    public const float DefaultDiminishFactor = 0.5f;

    #endregion

    ///<see cref="StatusEffect"/>
    #region

    public const string PlaceholderName = "placeholer";

    #endregion
}