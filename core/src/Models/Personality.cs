using System;
using System.Collections.Specialized;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Context;
using OpenCompany.Models.Interface;

namespace OpenCompany.Models;

/// <summary>
/// An actor in battle.
/// </summary>
public partial class Personality
{


    /// <summary>
    /// Holds a weak reference to the CombatState which this Personality
    /// is a part of.
    /// </summary>
    public WeakReference<CombatState>? State { get; set; }
    public Personality() {}

    /// <summary>
    /// The name this Personality is given.
    /// </summary>
    public string Name { get; set; } = "New Personality";

    /// <summary>
    /// The string name used to get this personality.
    /// </summary>
    public StringName Identifier { get; set; } = "open_company:new_personality";

    /*

    Stats

    */

    public int Level { get; set
        {
            value = Math.Clamp(value, 1, int.MaxValue);
            if (field != value )
            {
                var pastValue = field;
                field = value;
                LevelChanged?.Invoke(this, field);
                if (field > pastValue)
                {
                    LevelUp?.Invoke(this, field);
                }
            }
        } } = 1;

    public LevelledValue MaxHealth { get; set; } = new(100, 2.03m);

    public decimal Health { get; private set; }

    /* 

    Skills

    */

    /// <summary>
    /// This Personality's skills and their amounts.
    /// </summary>
    public OrderedDictionary Skills { get; set; } = [];

    /// <summary>
    /// This Personality's available skill slots.
    /// </summary>
    protected List<SkillSlot> SkillSlots { get; } = [];

    /*

    Additional

    */

    /// <summary>
    /// An optional title that is prefixed to the Personality's name.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Returns the Personality's name prefixed with its title.
    /// </summary>
    /// <returns></returns>
    public string GetFullName() 
        => string.IsNullOrEmpty(Title) 
            ? Name 
            : $"{Title} {Name}";

    public int GetMaxHealth() => MaxHealth.GetValueAsInt(Level);

    public bool IsAlive
        => Health > 0;

    public bool InCombat
        => State?.TryGetTarget(out _) == true;

    /// <summary>
    /// Adds a new SkillSlot to this personality, optionally with a Skill already assigned to it.
    /// </summary>
    /// <returns></returns>
    public virtual SkillSlot AddSkillSlot(Skill? skill = null)
    {
        SkillSlot newSlot = new(this);
        newSlot.SkillAddedToSlot += (slot, skill) => OnSkillAddedToSlot(slot);

        SkillSlots.Add(newSlot);
        OnSkillSlotAdded(newSlot);

        newSlot.Skill = skill;

        OnSkillSlotsChanged();
        return newSlot;
    }

    public int RollSlotSpeed(SkillSlot skillSlot)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Subtracts an exact amount of HP without evaluating damage modifiers.
    /// </summary>
    /// <param name="damage">Nonnegative HP loss.</param>
    /// <param name="source">Optional identifier credited for a lethal hit.</param>
    /// <exception cref="ArgumentOutOfRangeException">Damage is negative.</exception>
    public virtual void HurtFixed(decimal damage, StringName source = default)
    {
        if (damage < 0m)
            throw new ArgumentOutOfRangeException(nameof(damage));

        SetHealth(Health - damage, source);
    }

    /// <summary>
    /// Receives one calculated normal damage application from the targeted slot.
    /// </summary>
    /// <param name="hit">The hit that allocated this damage.</param>
    /// <param name="damage">HP allocated to this application, excluding previous divisions.</param>
    protected internal virtual void ApplyDamage(DamageContext hit, decimal damage)
    {
        StringName source = hit.Source;
        if (source == default(StringName) && hit.Attacker != null)
            source = hit.Attacker.Identifier;

        // The hit has already applied all modifiers. Only the HP change remains.
        HurtFixed(damage, source);
    }

    /// <summary>
    /// Kills this Personality.
    /// </summary>
    public void Die()
    {
        SetHealth(0.0m);
    }

    /// <summary>
    /// Changes HP and reports death only when a living personality reaches zero or below.
    /// </summary>
    /// <param name="newHealth">New HP, including any negative overkill.</param>
    /// <param name="source">Optional identifier responsible for the change.</param>
    public void SetHealth(decimal newHealth, StringName source = default)
    {
        bool wasAlive = IsAlive;
        Health = newHealth;
        if (wasAlive && !IsAlive)
            OnDeath(source);
    }

    /// <summary>
    /// Returns the current CombatState if it is not null.
    /// Returns null otherwise.
    /// </summary>
    public virtual CombatState? GetState()
    {
        CombatState? state = null;
        var referenceExists = State?.TryGetTarget(out state) ?? false;
        if (referenceExists && state != null)
            return state;
        return null;    
    }

    public virtual int GetRollSanity()
    {
        ValueContext<int> ctx = new(this, Sanity);
        return ctx.Resolve(GetEffects<ValueContext<int>>("RollSanity"));
    }

    public virtual IEnumerable<IEffectProvider<TContext>> GetEffectProviders<TContext>()
    {
        foreach (IStatus status in Statuses)
            if (status is IEffectProvider<TContext> provider)
                yield return provider;
    }

    public virtual IEnumerable<IEffect<TContext>>
        GetEffects<TContext>(StringName eventName)
    {
        foreach (var provider in GetEffectProviders<TContext>())
        {
            foreach (var effect in provider.GetEffects(eventName))
                yield return effect;
        }
    }

}
