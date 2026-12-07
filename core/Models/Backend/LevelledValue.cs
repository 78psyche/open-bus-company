using System;

namespace OpenCompany.Models.Backend;

/// <summary>
/// A value that increases with level by the given coefficient.
/// </summary>
public readonly record struct LevelledValue
{

    public LevelledValue(int b, decimal coe)
    {
        Base = b;
        Coefficient = coe;   
    }

    /// <summary>
    /// The base level for this levelledvalue.
    /// </summary>
    public int Base { get; }

    /// <summary>
    /// The coefficient, the multiple of the level to get the finished value.
    /// </summary>
    public decimal Coefficient { get; }

    /// <summary>
    /// Returns the value at the given level.
    /// </summary>
    /// <param name="level"></param>
    /// <returns></returns>
    public decimal GetValue(int level)
    {
        return Base + Coefficient * (level - 1);
    }

    /// <summary>
    /// Returns the value at the given level as an int.
    /// </summary>
    /// <param name="level"></param>
    /// <returns></returns>
    public int GetValueAsInt(int level)
    {
        return (int)Math.Floor(GetValue(level));
    }

    /// <summary>
    /// Returns the value at the given level.
    /// </summary>
    /// <param name="level"></param>
    /// <returns></returns>
    public decimal GetValue(Personality p)
    {
        return GetValue(p.Level);
    }

    /// <summary>
    /// Returns the value at the given level as an int.
    /// </summary>
    /// <param name="level"></param>
    /// <returns></returns>
    public int GetValueAsInt(Personality p)
    {
        return GetValueAsInt(p.Level);
    }



    public override string ToString()
    {
        return $"LevelledValue({Base}, {Coefficient})";
    }

}