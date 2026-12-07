namespace Primify.Generator.Tests.Types;

/// <summary>A minimal LiteDB document used to move one wrapper value through a real database.</summary>
/// <typeparam name="T">The wrapper stored in <see cref="Value"/>.</typeparam>
public sealed class LiteDbDocument<T>
{
    public int Id { get; set; }

    public T Value { get; set; } = default!;
}
