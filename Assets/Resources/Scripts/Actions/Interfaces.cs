public interface INamed { string Name { get; } }

public interface IMultiEffect : INamed { StatModifier[] Effects { get; } }

public interface IRequiresStage { int RequiredStage { get; } }