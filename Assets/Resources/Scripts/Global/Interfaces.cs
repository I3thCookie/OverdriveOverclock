using System.Collections.Generic;

public interface INamed { string Name { get; } }

public interface IMultiEffect<T> : INamed where T : notnull { IReadOnlyList<T> Effects { get; } }

public interface IRequiresStage { int RequiredStage { get; } }