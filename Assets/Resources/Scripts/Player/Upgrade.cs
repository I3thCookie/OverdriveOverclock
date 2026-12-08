public sealed class Upgrade : INamed, IMultiEffect, IRequiresStage
{
    public string Name { get; private set; } = Constants.PlaceholderName;
    public int RequiredStage { get; }
    public StatModifier[] Effects { get; }

    public Upgrade(string name, int stage, StatModifier[] effects)
    {
    	Name = name;
        RequiredStage = stage;
        Effects = effects;
    }
	
    public bool TryAddTo(Player player)
    {
        if (player.Stage < RequiredStage) return false;
        player.UpgradeAdd(this);
        return true;
	}
}