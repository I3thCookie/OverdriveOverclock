using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class Player : MonoBehaviour, INamed
{
    [SerializeField] private Rotator Rotator = null;
    [SerializeField] private Car Car = null; // Rotator target
    [SerializeField] private Scoring Scoring = null;

    private Controls Controls;

    public string Name { get; } = Constants.PlaceholderString;
    public int Stage { get; private set; } = 0;
    public float Currency { get; private set; } = 0;

    private readonly GameAction[] _Actions = GetDefaultActionSet(); // temp
    public IReadOnlyList<GameAction> Actions => _Actions;
    private readonly List<StatusEffect> _Effects = new();
    public IReadOnlyList<StatusEffect> Effects => _Effects;
    private readonly List<Upgrade> _Upgrades = new();
    public IReadOnlyList<Upgrade> Upgrades => _Upgrades;
    private readonly List<Curse> _Curses = new();
    public IReadOnlyList<Curse> Curses => _Curses;

    public int BaseJumpCount => (int)ApplyStatModifications(Constants.BaseJumps, Stat.Jumps);
    public float Score => Scoring.PlayerScore;

    void Awake()
    {
        if (Rotator == null) Debug.Log($"No rotator found : {this}");
        if (Car == null) Debug.Log($"No car found : {this}");
        if (Scoring == null) Debug.Log($"No scoring found : {this}");

        Controls = new Controls();

        Subscribe();
    }
    
    private void Subscribe() => Timer.TimerEnded += OnDisable;
    public void Dispose() => Timer.TimerEnded -= OnDisable;

    void Update()
    {
        for (int i = _Effects.Count - 1; i >= 0; i--)
            _Effects[i].Tick(Time.deltaTime);
    }

    void FixedUpdate() { if (Car.IsGrounded) Rotator.ClearRotationQueue(); }

    public bool TrySpend(float cost)
    {
        if (Currency < cost) return false;
        Currency -= cost;
        return true;
    }

    public void Boost(float boost) => Car.Boost(boost);
    public void Rotate(Rotation rotation) => Rotator.EnqueueRotation(rotation);

    public void AddStatusEffect(StatusEffect newEffect) => _Effects.Add(newEffect);
    public void RemoveStatusEffect(StatusEffect targetEffect) => _Effects.Remove(targetEffect);

    public void AddUpgrade(Upgrade upgrade) => _Upgrades.Add(upgrade);
    public void AddCurse(Curse curse) => _Curses.Add(curse);

    public float ApplyStatModifications(float value, Stat type)
    {
        var modifiers = GetStatModifications()[type];
        foreach (var mod in modifiers.OrderBy(static s => s.Kind))
            value = mod.Apply(value, modifiers.Count);
        return value;
    }

    private IReadOnlyDictionary<Stat, List<StatModifier>> GetStatModifications()
    {
        var statusModifiers = Effects.SelectMany(s => s.Effects).ToList();
        var upgradeModifiers = Effects.SelectMany(s => s.Effects).ToList();
        var curseModifiers = Effects.SelectMany(s => s.Effects).ToList();
        return statusModifiers
            .Concat(upgradeModifiers)
            .Concat(curseModifiers)
            .GroupBy(static s => s.TargetStat)
            .ToDictionary(static g => g.Key, static g => g.ToList());
    }

    private void HandleActions(int index)
    {
        if (index is < 0 or > 9) return;
        GameAction action = _Actions[index];
        if (!action.TryUseAction(this)) return;
        Scoring.ActionRegister(action, Car);
    }

    private void OnEnable()
    {
        Controls.Actions.Action1.performed += HandleAction1;
        Controls.Actions.Action2.performed += HandleAction2;
        Controls.Actions.Action3.performed += HandleAction3;
        Controls.Actions.Action4.performed += HandleAction4;
        Controls.Actions.Action5.performed += HandleAction5;
        Controls.Actions.Action6.performed += HandleAction6;
        Controls.Actions.Action7.performed += HandleAction7;
        Controls.Actions.Action8.performed += HandleAction8;
        Controls.Actions.Action9.performed += HandleAction9;
        Controls.Actions.Action0.performed += HandleAction0;

        Controls.Actions.Enable();
        Car.GetComponent<Car>().enabled = true;
    }

    private void OnDisable()
    {
        Controls.Actions.Action1.performed -= HandleAction1;
        Controls.Actions.Action2.performed -= HandleAction2;
        Controls.Actions.Action3.performed -= HandleAction3;
        Controls.Actions.Action4.performed -= HandleAction4;
        Controls.Actions.Action5.performed -= HandleAction5;
        Controls.Actions.Action6.performed -= HandleAction6;
        Controls.Actions.Action7.performed -= HandleAction7;
        Controls.Actions.Action8.performed -= HandleAction8;
        Controls.Actions.Action9.performed -= HandleAction9;
        Controls.Actions.Action0.performed -= HandleAction0;

        Controls.Actions.Disable();
        Car.GetComponent<Car>().enabled = false;
    }

    private void OnDestroy() => Controls.Dispose();

    private void HandleAction1(InputAction.CallbackContext ctx) => HandleActions(0);
    private void HandleAction2(InputAction.CallbackContext ctx) => HandleActions(1);
    private void HandleAction3(InputAction.CallbackContext ctx) => HandleActions(2);
    private void HandleAction4(InputAction.CallbackContext ctx) => HandleActions(3);
    private void HandleAction5(InputAction.CallbackContext ctx) => HandleActions(4);
    private void HandleAction6(InputAction.CallbackContext ctx) => HandleActions(5);
    private void HandleAction7(InputAction.CallbackContext ctx) => HandleActions(6);
    private void HandleAction8(InputAction.CallbackContext ctx) => HandleActions(7);
    private void HandleAction9(InputAction.CallbackContext ctx) => HandleActions(8);
    private void HandleAction0(InputAction.CallbackContext ctx) => HandleActions(9);

    // temp

    private static GameAction[] GetDefaultActionSet()
    {
        GameAction[] gameActions = new GameAction[10];
        gameActions[0] = new BoostAction("TestBoostAction", 0.25f, 0, 30000);
        gameActions[1] = new RotationAction("TestRotationAction1", 0.25f, 0, 0.25f, 180f, Axis.X);
        gameActions[2] = new RotationAction("TestRotationAction2", 0.25f, 0, 0.25f, 180f, Axis.Y);
        gameActions[3] = new RotationAction("TestRotationAction3", 0.25f, 0, 0.25f, 180f, Axis.Z);
        gameActions[4] = new RotationAction("TestRotationAction4", 0.25f, 0, 0.25f, 90f, Axis.X);
        gameActions[5] = new RotationAction("TestRotationAction5", 0.25f, 0, 0.25f, 90f, Axis.Y);
        gameActions[6] = new RotationAction("TestRotationAction6", 0.25f, 0, 0.25f, 90f, Axis.Z);
        gameActions[7] = new RotationAction("TestRotationAction7", 0.25f, 0, 0.25f, -90f, Axis.X);
        gameActions[8] = new RotationAction("TestRotationAction8", 0.25f, 0, 0.25f, -90f, Axis.Y);
        gameActions[9] = new RotationAction("TestRotationAction9", 0.25f, 0, 0.25f, -90f, Axis.Z);
        return gameActions;
    }
}