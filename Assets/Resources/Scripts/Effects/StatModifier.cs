using System;

public enum Stat: int { Speed, Damage, Income, ComboDuration, ComboDamage, Utility }
public enum ModifierKind: int { Flat, Multiplication, Override } // In order of application
public enum StackKind: int { Linear, Once, Diminish } // Diminish : Copy n * DiminishFactor^(n-1)

public sealed class StatModifier
{
    public float DiminishFactor { get; private set; } = Constants.DefaultDiminishFactor;
    public float Value { get; private set; }
    public Stat TargetStat { get; }
    public ModifierKind Kind { get; private set; }
    public StackKind Stacking { get; private set; } = StackKind.Linear;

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

    private float GetCopyScaling(int copies)
    {
        if (copies <= 0) return 0f;
        return Stacking switch
        {
            StackKind.Once => 1f,
            StackKind.Diminish => DiminishTermSum(DiminishFactor, copies),
            _ => copies
        };
    }

    ///<summary>Used by <see cref="Player"/> when counting modification strength for application.</summary>
    public float Effective(int copies) =>
        Kind switch
        {
            ModifierKind.Flat => Value * GetCopyScaling(copies),
            ModifierKind.Multiplication => MathF.Pow(Value, GetCopyScaling(copies)),
            _ => Value // Override + default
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