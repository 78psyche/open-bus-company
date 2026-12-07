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

    public string Name { get; set; }

    public bool Equals(StringName other)
        => ReferenceEquals(Name, other.Name);

    public override int GetHashCode()
        => Name?.GetHashCode() ?? 0;

    public override string ToString()
        => Name ?? string.Empty;

    public static implicit operator 
    StringName(string name)
        => new(value);

    public static implicit operator
    string(StringName name) 
        => name.Name;

}