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


    public enum Affiliation
    {
        PLAYER,
        SUPPORT,
        ENEMY
    }

    public List<Personality> PlayerUnits { get; private set; } = [];

    public List<Personality> SupportUnits { get; private set; } = [];
    
    public List<Personality> Enemies { get; private set; } = [];

    public IEnumerable<Personality> Units
        => PlayerUnits.Concat(SupportUnits).Concat(Enemies);

    public int Turn { get; set; } = 1;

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