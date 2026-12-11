using System.Collections.Generic;
using UnityEngine;

public sealed class StatusEffect : ModifierHolder<StatModifier>
{
    public float Duration { get; private set; } // Seconds
    public float LeftoverDuration { get; private set; } // Seconds
    public Player Owner { get; private set; } = null;

    public bool IsActive => Owner != null;

    public StatusEffect(float duration, string name, string description, List<StatModifier> effects)
        : base(name, description, effects) => Duration = Mathf.Max(0f, duration);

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

    /// <summary>Called from Player void Update.</summary>
    public void Tick(float deltaTime)
    {
        if (!IsActive) return;
        LeftoverDuration -= deltaTime;
        if (LeftoverDuration <= 0f) DeActivate();
    }
}