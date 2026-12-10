using System.Collections.Generic;

public sealed class Upgrade : INamed, IMultiEffect, IRequiresStage
{
    public readonly float Cost;
    public string Name { get; private set; } = Constants.PlaceholderName;
    public int RequiredStage { get; } = 0;

    private readonly List<StatModifier> _Effects = new();
    public IReadOnlyList<StatModifier> Effects => _Effects;

    public Upgrade(string name, int stage, List<StatModifier> effects)
    {
    	Name = name;
        RequiredStage = stage;
        _Effects = effects;
    }
	
    public bool TryAddTo(Player player)
    {
        if (player.Stage < RequiredStage || !player.TrySpend(Cost)) return false;
        player.AddUpgrade(this);
        return true;
	}
}