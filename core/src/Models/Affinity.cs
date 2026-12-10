using System;
using System.Collections.Specialized;
using OpenCompany.Models.Backend;

namespace OpenCompany.Models;

/// <summary>
/// The Sin Affinity.
/// </summary>
public readonly record struct Affinity
{

    public Affinity(StringName identifier, String name, String hexColor) 
    {
        Identifier = identifier;
        Name = name;
        HexColor = hexColor;
    }

    public string Name { get; } = string.Empty;

    public string HexColor { get; } = string.Empty;

    public StringName Identifier { get; }

    public bool Equals(Affinity other) 
        => Identifier == other.Identifier;

    public override int GetHashCode()
    {
        return Identifier.GetHashCode();
    }


}