using System.Collections.Generic;

public abstract class ModifierHolder<T> : IMultiEffect<T> where T : notnull
{
    public string Name { get; private set; } = Constants.PlaceholderString;
    public string Description { get; private set; } = Constants.PlaceholderString;

    protected readonly List<T> _Effects = new();
    public IReadOnlyList<T> Effects => _Effects;

    public ModifierHolder(string name, string description, List<T> effects)
    {
        Name = name;
        Description = description;
        _Effects = new(effects);
    }
}