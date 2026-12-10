using System.Collections.Generic;
using UnityEngine;

public sealed class StatusEffect : IMultiEffect
{
    public string Name { get; private set; } = Constants.PlaceholderName;
    public float Duration { get; private set; } // Seconds
    public float LeftoverDuration { get; private set; } // Seconds
    public Player Owner { get; private set; } = null;

    private readonly List<StatModifier> _Effects = new();
    public IReadOnlyList<StatModifier> Effects => _Effects;

    public bool IsActive => Owner != null;

    public StatusEffect(string name, float duration, List<StatModifier> effects)
    {
        Name = name;
        Duration = Mathf.Max(0f, duration);
        _Effects = effects;
    }

    public void Activate(Player player)
    {
        LeftoverDuration = Duration;
        if (Owner == player) return;
        if (Owner != null) DeActivate();

        Owner = player;
        Owner.AddStatusEffect(this);
    }

    public void DeActivate()
    {
        if (!IsActive) return;
        Player player = Owner;
        Owner = null;
        player.RemoveStatusEffect(this);
    }

    /// <summary>Called from Player.Update.</summary>
    public void Tick(float deltaTime)
    {
        if (!IsActive) return;
        LeftoverDuration -= deltaTime;
        if (LeftoverDuration <= 0f) DeActivate();
    }
}