using System;

namespace OpenCompany.Models;

/// <summary>
/// The entirety of one combat's state.
/// </summary>
public partial class CombatState
{

    public delegate void PersonalityHandler(CombatState state, Personality personality, Affiliation affiliation);

    public event Action<CombatState>? UnitsChanged;

    public event PersonalityHandler? UnitAdded;

    /// <summary>
    /// The sides that units can be on.
    /// </summary>
    public enum Affiliation
    {
        PLAYER,
        SUPPORT,
        ENEMY
    }

    /// <summary>
    /// The units that the player controls.
    /// </summary>
    public List<Personality> PlayerUnits { get; private set; } = [];

    /// <summary>
    /// The friendly units controlled by the computer.
    /// </summary>
    public List<Personality> SupportUnits { get; private set; } = [];
    
    /// <summary>
    /// The enemies and hostile units.
    /// </summary>
    public List<Personality> Enemies { get; private set; } = [];

    /// <summary>
    /// All units in the given combat.
    /// </summary>
    public IEnumerable<Personality> Units
        => PlayerUnits.Concat(SupportUnits).Concat(Enemies);

    /// <summary>
    /// The current turn.
    /// </summary>
    public int Turn { get; set; } = 1;

    /// <summary>
    /// Adds a Personality to this state.
    /// </summary>
    /// <param name="p"></param>
    /// <param name="aff"></param>
    public void AddPersonality(Personality p, Affiliation aff )
    {
        p.State = new(this);

        switch (aff)
        {
            case Affiliation.PLAYER:
                PlayerUnits.Add(p);
                break;
            case Affiliation.SUPPORT:
                SupportUnits.Add(p);
                break;
            case Affiliation.ENEMY:
                Enemies.Add(p);
                break;
        }

        UnitAdded?.Invoke(this, p, aff);
        UnitsChanged?.Invoke(this);
    }

    /// <summary>
    /// Gets the affiliation of the given personality.
    /// </summary>
    /// <param name="p"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public Affiliation GetAffiliation(Personality p)
    {
        if (!Units.Contains(p)) throw new InvalidOperationException
        ($"Tried to get the affiliation of a unit ({nameof(p)} not in this combat!)");

        if (PlayerUnits.Contains(p))
            return Affiliation.PLAYER;

        if (Enemies.Contains(p))
            return Affiliation.ENEMY;

        return Affiliation.SUPPORT;
        
    }
}