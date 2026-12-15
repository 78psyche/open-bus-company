using System;
using OpenCompany;

namespace OpenCompany.Models.Backend;

/// <summary>
/// A wrapper type for automatic string interning for easy
/// differentiation and comparisons.
/// </summary>
public readonly record struct StringName
{
    public StringName(string name)
    {
        Name = string.Intern(name);
    }

    public string Name { get; }

    public static StringName Empty { get; }
        = new(string.Empty);

    public bool IsNullOrEmpty()
        => string.IsNullOrEmpty(Name);

    public bool Equals(StringName other)
        => string.Equals(Name ?? string.Empty, other.Name ?? string.Empty,
            StringComparison.Ordinal);

    public override int GetHashCode()
        => (Name ?? string.Empty).GetHashCode();

    public override string ToString()
        => Name ?? string.Empty;



    public static implicit operator
    StringName(string name)
        => new(name);

    public static implicit operator
    string(StringName name)
        => name.Name;

}