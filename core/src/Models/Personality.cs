using System;
using System.Collections.Specialized;
using OpenCompany.Models.Backend;

namespace OpenCompany.Models;

/// <summary>
/// An actor in battle.
/// </summary>
public partial class Personality
{

    public delegate void LevelHandler(Personality target, int level);

    /// <summary>
    /// Holds a weak reference to the CombatState which this Personality
    /// is a part of.
    /// </summary>
    public WeakReference<CombatState>? State { get; set; }

    /// <summary>
    /// Invoked when this Personalitý's level changes,
    /// </summary>
    public event LevelHandler? LevelChanged;

    /// <summary>
    /// Invoked when this Personality has a positive level change.
    /// </summary>
    public event LevelHandler? LevelUp;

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

    public decimal Health { get; set; }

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

}