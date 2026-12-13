using System;
using System.Collections.Specialized;
using OpenCompany.Models.Backend;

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
        SkillSlot newSlot = new(this, skill);

        SkillSlots.Add(newSlot);
        OnSkillSlotAdded(newSlot);
        OnSkillSlotsChanged();
        return newSlot;
    }

    public int RollSlotSpeed(SkillSlot skillSlot)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Damages this unit by the given amount without modifying the
    /// final damage value. Allows an optional source specification.
    /// </summary>
    public virtual void HurtFixed(decimal damage, StringName source = default)
    {
        if (damage < 0.0m) throw new ArgumentOutOfRangeException(nameof(damage));

        SetHealth(Health - damage, source);
    }



    public void ApplyDamage()
    {
        
    }

    /// <summary>
    /// Kills this Personality.
    /// </summary>
    public void Die()
    {
        SetHealth(0.0m);
    }

    /// <summary>
    /// Sets this personality's health, 
    /// and kills them if the value is below or equal to zero.
    /// </summary>
    /// <param name="newHealth"></param>
    /// <param name="source"></param>
    public void SetHealth(decimal newHealth, StringName source = default)
    {
        if (newHealth == Health) return;

        Health = newHealth;
        if (Health <= 0) OnDeath(source);
    }

}