using System;
using OpenCompany;

namespace OpenCompany.Models.Backend;

/// <summary>
/// A wrapper type for automatic string interning for easy
/// differentiation and comparisons.
/// </summary>
public readonly record struct StringName
{

    private readonly string? _name;
    
    public StringName(string name)
    {
        if (name is null)
            throw new ArgumentNullException(nameof(name));

        _name = string.Intern(name);
    }
    
    public string Name => _name ?? string.Empty;

    public static StringName Empty => default;

    public bool IsNullOrEmpty()
        => string.IsNullOrEmpty(_name);

    public bool Equals(StringName other)
        => string.Equals(Name, other.Name, StringComparison.Ordinal);

    public override int GetHashCode()
        => StringComparer.Ordinal.GetHashCode(Name);

    public override string ToString()
        => Name;



    public static implicit operator StringName(string name)
        => new(name);

    public static implicit operator string(StringName name)
        => name.Name;

}