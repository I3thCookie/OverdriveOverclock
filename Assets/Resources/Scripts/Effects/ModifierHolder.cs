using System.Collections.Generic;

public abstract class ModifierHolder : IMultiEffect
{
    public string Name { get; private set; } = Constants.PlaceholderString;
    public string Description { get; private set; } = Constants.PlaceholderString;

    protected readonly List<StatModifier> _Effects = new();
    public IReadOnlyList<StatModifier> Effects => _Effects;

    public ModifierHolder(string name, string description, List<StatModifier> effects)
    {
        Name = name;
        Description = description;
        _Effects = new(effects);
    }
}