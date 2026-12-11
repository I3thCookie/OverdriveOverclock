using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class Player : MonoBehaviour, INamed
{
    [field: SerializeField] public Rotator Rotator { get; private set; }
    [field: SerializeField] public Car Car { get; private set; } // Rotator target

    public string Name { get; } = Constants.PlaceholderString;
    public int Stage { get; private set; } = 0;
    public float Currency { get; private set; } = 0;

    private readonly List<StatusEffect> _Effects = new();
    public IReadOnlyList<StatusEffect> Effects => _Effects;
    private readonly List<Upgrade> _Upgrades = new();
    public IReadOnlyList<Upgrade> Upgrades => _Upgrades;
    private readonly List<Curse> _Curses = new();
    public IReadOnlyList<Curse> Curses => _Curses;

    public IReadOnlyDictionary<Stat, List<StatModifier>> StatModifications => GetStatModifications();

    void Update()
    {
        for (int i = _Effects.Count - 1; i >= 0; i--)
            _Effects[i].Tick(Time.deltaTime);
        
        if (Car.IsGrounded) Rotator.ClearRotationQueue();
    }

    public bool TrySpend(float cost)
    {
        if (Currency < cost) return false;
        Currency -= cost;
        return true;
    }

    public void Boost(float boost) { }
    public void Rotate(Rotation rotation) => Rotator.EnqueueRotation(rotation);

    public void AddStatusEffect(StatusEffect newEffect) => _Effects.Add(newEffect);
    public void RemoveStatusEffect(StatusEffect targetEffect) => _Effects.Remove(targetEffect);

    public void AddUpgrade(Upgrade upgrade) => _Upgrades.Add(upgrade);
    public void AddCurse(Curse curse) => _Curses.Add(curse);

    private IReadOnlyDictionary<Stat, List<StatModifier>> GetStatModifications() =>
        _Effects
            .SelectMany(static s => s.Effects)
            .GroupBy(static s => s.TargetStat)
            .ToDictionary(static g => g.Key, static g => g.ToList());
}