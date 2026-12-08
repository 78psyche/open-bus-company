using System;

namespace OpenCompany.Models;

/// <summary>
/// The entirety of one combat's state.
/// </summary>
public partial class CombatState
{
    public List<Personality> PlayerUnits { get; set; } = [];

    public List<Personality> SupportUnits { get; set; } = [];
    public List<Personality> Enemies { get; set; } = [];

    public int Turn { get; set; } = 1;
}