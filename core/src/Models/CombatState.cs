using System;
using OpenCompany.Models.Backend;
using System.Collections.Generic;

namespace OpenCompany.Models;

/// <summary>
/// The entirety of one combat's state.
/// </summary>
public partial class CombatState
{

    public delegate void PersonalityHandler(CombatState state, Personality personality, Affiliation affiliation);

    public delegate void EntryHandler(CombatState state, DeferredEntry entry);

    public event Action<CombatState>? UnitsChanged;

    public event PersonalityHandler? UnitAdded;

    public event EntryHandler? DeferredEffectRegistered;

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
    /// The RNG used in this Combat.
    /// </summary>
    public Random Random { get; private set; } = new();

    /// <summary>
    /// The list of deferred effects yet to be applied.
    /// </summary>
    public Dictionary<StringName, List<DeferredEntry>> DeferredEffects { get; private set; } = [];

    public EventBus Events { get; private set; } = new();

    /*

    Methods

    */

    /// <summary>
    /// Adds a Personality to this state.
    /// </summary>
    /// <param name="p"></param>
    /// <param name="aff"></param>
    public void AddPersonality(Personality p, Affiliation aff)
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

    /// <summary>
    /// Adds the given DeferredEntry to the state's dictionary of DeferredEntries, allowing them to recieve GameEvents.
    /// </summary>
    /// <param name="entry">The DeferredEntry </param>
    public void RegisterDeferredEntry(DeferredEntry entry)
    {
        if (!entry.IsValid()) throw new InvalidOperationException(
            $"Tried to add an invalid DeferredEntry (name {nameof(entry)}) to a CombatState!"
        );

        AttachDeferredEntry(entry);
    }

    /// <summary>
    /// Creates a new DeferredEntry from the given properties, then attaches it.
    /// </summary>
    public void RegisterDeferredEntry(IDeferredEffect effect, DeferFlags flags)
    {
        DeferredEntry newEntry = new(flags, effect.EventName, effect);
        AttachDeferredEntry(newEntry);
    }

    private void AttachDeferredEntry(DeferredEntry entry)
    {
        // Only create a new list if there is not already a list connected to the given 
        // event name, else just use the existing one.
        bool entryListExists = DeferredEffects.ContainsKey(entry.EventName);

        if (!entryListExists)
        {
            DeferredEffects.Add(entry.EventName, []);
        }

        var entryList = DeferredEffects[entry.EventName];
        entryList.Add(entry);
        DeferredEffectRegistered?.Invoke(this, entry);
    }
}

