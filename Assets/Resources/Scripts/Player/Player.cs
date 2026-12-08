using System.Collections.Generic;
using UnityEngine;

public sealed class Player : MonoBehaviour, INamed
{
    [field: SerializeField] public Rotator Rotator { get; private set; }
    [field: SerializeField] public Car Car { get; private set; } // Rotator target

    public string Name { get; } = Constants.PlaceholderName;
    public int Stage { get; private set; } = 0;

    private readonly List<StatusEffect> _Effects = new();
    public IReadOnlyList<StatusEffect> Effects => _Effects;
    private readonly List<Upgrade> _Upgrades = new();
    public IReadOnlyList<Upgrade> Upgrades => _Upgrades;

    void Update()
    {
        for (int i = _Effects.Count - 1; i >= 0; i--)
            _Effects[i].Tick(Time.deltaTime);
    }

    public void BoostSpeed(float boost) { }
    public void Rotate(Rotation rotation) { }

    public void AddStatusEffect(StatusEffect newEffect) { }
    public void RemoveStatusEffect(StatusEffect targetEffect) { }

    public void UpgradeAdd(Upgrade upgrade) => _Upgrades.Add(upgrade);
}

public sealed class Car : ObjectNavigator { }