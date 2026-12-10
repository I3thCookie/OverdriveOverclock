using System.Collections.Generic;

public interface INamed { string Name { get; } }

public interface IMultiEffect : INamed { IReadOnlyList<StatModifier> Effects { get; } }

public interface IRequiresStage { int RequiredStage { get; } }