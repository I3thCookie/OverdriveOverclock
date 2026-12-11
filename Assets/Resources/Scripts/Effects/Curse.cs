using System.Collections.Generic;

public sealed class Curse : ModifierHolder<StatModifier>, IRequiresStage
{
    public int RequiredStage { get; } = 0;

    public Curse(int stage, string name, string description, List<StatModifier> effects)
        : base(name, description, effects) => RequiredStage = stage;

    public bool TryAddTo(Player player)
    {
        if (player.Stage < RequiredStage) return false;
        player.AddCurse(this);
        return true;
	}
}