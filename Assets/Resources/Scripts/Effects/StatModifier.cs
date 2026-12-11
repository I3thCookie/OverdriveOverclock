using System;

public enum ModifierKind: int { Flat, Multiplication, Override } // In order of application
public enum StackKind: int { Linear, Diminish, Once } // Diminish : Copy n * DiminishFactor^(n-1)
public enum Stat: int {
    Gravity, Income,
    Acceleration, SpeedCap, Jumps,
    Damage, Knockback,
    ComboDamage, ComboDuration
}

public sealed class StatModifier
{
    public float DiminishFactor { get; private set; } = Constants.DefaultDiminishFactor;
    public float Value { get; private set; }
    public ModifierKind Kind { get; private set; }
    public StackKind Stacking { get; private set; } = StackKind.Linear;
    public Stat TargetStat { get; }

    public StatModifier(Stat targetStat, float value, ModifierKind kind)
    {
        TargetStat = targetStat;
        Value = value;
        Kind = kind;
    }

    // Factory based creation 
    public static StatModifier Flat(Stat stat, float value) => new(stat, value, ModifierKind.Flat);
    public static StatModifier Multiplication(Stat stat, float value) => new(stat, value, ModifierKind.Multiplication);
    public static StatModifier Set(Stat stat, float value) => new(stat, value, ModifierKind.Override);

    // Creation extensions
    public StatModifier Once()
    {
        Stacking = StackKind.Once;
        return this;
    }

    public StatModifier Diminish(float diminish)
    {
        if (diminish is < 0f or > 1f)
            throw new ArgumentOutOfRangeException(nameof(diminish),
                "Expected diminish factor to be in range 0..1.");
        Stacking = StackKind.Diminish;
        DiminishFactor = diminish;
        return this;
    }

    ///<summary>Applies copies stacked copies of this modifier to value.</summary>
    public float Apply(float value, int copies) =>
        copies <= 0 ? value : Kind switch
        {
            ModifierKind.Flat => value + Value * GetCopyScaling(copies),
            ModifierKind.Multiplication => value * MathF.Pow(Value, GetCopyScaling(copies)),
            ModifierKind.Override => Value, // Stacking is ignored for overrides
            _ => value
        };

    private float GetCopyScaling(int copies) =>
        Stacking switch
        {
            StackKind.Once => 1f,
            StackKind.Diminish => GeometricSum(DiminishFactor, copies),
            _ => copies // Linear + default
        };

    private static float GeometricSum(float r, int n) =>
        n <= 0 ? 0f : MathF.Abs(1f - r) < 1e-6f ? n : (1f - MathF.Pow(r, n)) / (1f - r);
}