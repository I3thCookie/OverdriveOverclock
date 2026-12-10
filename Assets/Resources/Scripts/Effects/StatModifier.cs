using System;

public enum ModifierKind: int { Flat, Multiplication, Override } // In order of application
public enum StackKind: int { Linear, Diminish, Once } // Diminish : Copy n * DiminishFactor^(n-1)
public enum Stat: int {
    Gravity, Income,
    Acceleration, SpeedCap,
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

    // Creation Extensions
    public StatModifier Once()
    {
        Stacking = StackKind.Once;
        return this;
    }

    public StatModifier Diminish(float diminish)
    {
        Stacking = StackKind.Diminish;
        DiminishFactor = diminish;
        return this;
    }

    ///<summary>Returns a multiplier to be used for this <see cref="StatModifier"/>.</summary>
    public float Effective(int copies)
    {
        if (copies <= 0) return 0f;
        return Kind switch
        {
            ModifierKind.Flat => Value * GetCopyScaling(copies),
            ModifierKind.Multiplication => MathF.Pow(Value, GetCopyScaling(copies)),
            _ => Value // Override + default
        };
    }
    
    private float GetCopyScaling(int copies) =>
        Stacking switch
        {
            StackKind.Once => 1f,
            StackKind.Diminish => DiminishTermSum(DiminishFactor, copies),
            _ => copies
        };

    private static float DiminishTermSum(float diminishFactor, int copies)
    {
        float sum = 0f;
        float term = 1f;
        for (int i = 0; i < copies; i++)
        {
            sum += term;
            term *= diminishFactor;
        }
        return sum;
    }
}