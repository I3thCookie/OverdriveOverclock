using System.Collections.Generic;

public sealed class Upgrade : ModifierHolder<StatModifier>, IRequiresStage
{
    public readonly float Cost;
    public int RequiredStage { get; } = 0;

    public Upgrade(float cost, int stage, string name, string description, List<StatModifier> effects)
        : base(name, description, effects)
    {
        Cost = cost;
        RequiredStage = stage;
    }

    public bool TryAddTo(Player player)
    {
        if (player.Stage < RequiredStage || !player.TrySpend(Cost)) return false;
        player.AddUpgrade(this);
        return true;
	}
}