using System;
using System.Collections.Generic;

public sealed class Consumable : ModifierHolder<StatusEffect>
{
    public readonly float Cost;
    public int Stack { get; private set; } = 0;
    public int RequiredStage { get; } = 0;

    public Consumable(float cost, int stack, int stage,string name, string description, List<StatusEffect> effects)
        : base(name, description, effects)
    {
        Cost = cost;
        Stack = Math.Min(Constants.MaxConsumableStack, stack);
        RequiredStage = stage;
    }

    public bool TryConsume(Player player)
    {
        if (player.Stage < RequiredStage) return false;
        Stack--;
        foreach (StatusEffect effect in _Effects)
            player.AddStatusEffect(effect);
        return true;
    }

    public bool TryAddConsumable(Player player)
    {
        if (Stack++ > Constants.MaxConsumableStack || !player.TrySpend(Cost)) return false;
        Stack++;
        return true;
    }
}