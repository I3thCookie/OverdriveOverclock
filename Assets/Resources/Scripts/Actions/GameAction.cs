using System;
using UnityEngine;

public abstract class GameAction : INamed, IRequiresStage
{
    public string Name { get; private set; }
    public int RequiredStage { get; }
    public float Cooldown { get; } // Seconds
    public float LastUsed { get; private set; } = float.NegativeInfinity;

    public float TimeSinceLastUse => Time.time - LastUsed;
    public bool IsOffCooldown => TimeSinceLastUse >= Cooldown;

    public GameAction(string name, float cooldown, int stage)
    {
        Name = name;
        Cooldown = Math.Max(1, cooldown);
        RequiredStage = stage;
    }

    public bool TryUseAction(Player player)
    {
        if (!IsOffCooldown || player.Stage < RequiredStage) return false;
        ExecuteAction(player);
        LastUsed = Time.time;
        return true;
    }

    protected abstract void ExecuteAction(Player player);
}

public sealed class ActiveAction : GameAction
{
    public StatusEffect Effect { get; }

    public ActiveAction(string name, float cooldown, int stage, StatusEffect effect)
        : base(name, cooldown, stage) => Effect = effect;

    protected override void ExecuteAction(Player player) => Effect.Activate(player);
}

public sealed class BoostAction : GameAction
{
    public float Boost { get; }

    public BoostAction(string name, float cooldown, int stage, float boost)
        : base(name, cooldown, stage) => Boost = boost;

	protected override void ExecuteAction(Player player) => player.Boost(Boost);
}

public sealed class ConsumableAction : GameAction
{
    public Consumable Consumable { get; }

    public ConsumableAction(string name, float cooldown, int stage, Consumable consumable)
        : base(name, cooldown, stage) => Consumable = consumable;

    protected override void ExecuteAction(Player player) => Consumable.TryConsume(player);
}

public sealed class RotationAction : GameAction
{
    public Rotation Rotation { get; }

    public RotationAction(string name, float cooldown, int stage, Rotation rotation)
        : base(name, cooldown, stage) => Rotation = rotation;
    
    public RotationAction(string name, float cooldown, int stage, float duration, float angle, Axis axis)
        : base(name, cooldown, stage) => Rotation = new Rotation(duration, angle, axis);

	protected override void ExecuteAction(Player player) => player.Rotate(Rotation);
}