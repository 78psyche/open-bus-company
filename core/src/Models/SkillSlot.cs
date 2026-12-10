using System;

namespace OpenCompany.Models;

/// <summary>
/// An opportunity for a Personality to use a Skill.
/// </summary>
public partial class SkillSlot
{
    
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
    
    public int Speed { get; set; }

    public int Weight { get; set; } = 1;

    public Skill? Skill { get; set; }

    public virtual void RollSpeed()
    {
        Speed = Owner.RollSlotSpeed(this);
    }

}