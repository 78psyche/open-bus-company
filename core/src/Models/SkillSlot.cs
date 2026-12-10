using System;

namespace OpenCompany.Models;

/// <summary>
/// An opportunity for a Personality to use a Skill.
/// </summary>
public partial class SkillSlot
{

    public delegate void ChangeHandler(SkillSlot slot);

    /// <summary>
    /// Invoked when this skill slot is targeted.
    /// </summary>
    public event ChangeHandler? SlotTargted;

    /// <summary>
    /// Invoked when this slot targets another.
    /// </summary>
    public event Action<SkillSlot, SkillSlot>? SlotTargeting;

    public event ChangeHandler? TargetsChanged;

    public SkillSlot(Personality owner)
    {
        Owner = owner;
    }

    public SkillSlot(Personality owner, Skill? skill) : this(owner)
    {
        Skill = skill;
    }

    /// <summary>
    /// The personality that owns this skill slot.
    /// </summary>
    public Personality Owner { get; }
    
    /// <summary>
    /// This skill's main target, before resolution.
    /// </summary>
    private SkillSlot? PrimaryTarget { get; set
        {
            if (field != value)
            {
                field = value;
                TargetsChanged?.Invoke(this);
            }
        } }

    /// <summary>
    /// This skill's secondary targets, after resolution.
    /// </summary>
    private List<SkillSlot> SecondaryTargets { get; set;} = [];

    public int Speed { get; set; }

    public int Weight { get; set; } = 1;

    public Skill? Skill { get; set; }

    public virtual void SetPrimaryTarget(SkillSlot slot)
    {
        PrimaryTarget = slot ?? throw new ArgumentNullException(nameof(slot));
        SlotTargeting?.Invoke(this, slot);
    } 

    public virtual void AddSecondaryTarget(SkillSlot slot)
    {
        SecondaryTargets.Add(slot);
        SlotTargeting?.Invoke(this, slot);
        TargetsChanged?.Invoke(this);
    }

    public virtual void ClearSecondaryTargets()
    {
        SecondaryTargets.Clear();
        TargetsChanged?.Invoke(this);
    }

    public virtual void RollSpeed()
    {
        Speed = Owner.RollSlotSpeed(this);
    }

}