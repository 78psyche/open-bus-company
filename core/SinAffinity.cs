using System;

/// <summary>
/// The Sin Affinity.
/// </summary>
public readonly record struct SinAffinity
{

    public SinAffinity(String name, String hexColor) {
        Name = name;
        HexColor = hexColor;
    }

    public string Name { get; } = string.Empty;

    public string HexColor { get; } = string.Empty;

}