using System;
using OpenCompany.Models.Context;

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
    public event ChangeHandler? SlotTargeted;

    /// <summary>
    /// Invoked when this slot targets another.
    /// </summary>
    public event Action<SkillSlot, SkillSlot?>? SlotTargeting;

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

    /// <summary>
    /// The skill slot that is targeting this slot.
    /// </summary>
    private WeakReference<SkillSlot>? Incoming { get; set; } = null;

    public int Speed { get; set; }

    public int Weight { get; set; } = 1;

    public Skill? Skill { get; set; }

    public virtual void SetPrimaryTarget(SkillSlot? slot)
    {
        PrimaryTarget = slot;

        if (slot != null) slot.RegisterIncomingTarget(this);

        SlotTargeting?.Invoke(this, slot);
    } 

    public virtual void AddSecondaryTarget(SkillSlot slot)
    {
        if (slot == null) throw new ArgumentNullException(nameof(slot));

        SecondaryTargets.Add(slot);
        slot.RegisterIncomingTarget(this);
        SlotTargeting?.Invoke(this, slot);
        TargetsChanged?.Invoke(this);
    }

    public virtual void ClearSecondaryTargets()
    {
        SecondaryTargets.Clear();
        TargetsChanged?.Invoke(this);
    }

    /// <summary>
    /// Clears all of this skill slot's targets.
    /// </summary>
    public virtual void ClearTargets()
    {
        SetPrimaryTarget(null);
        ClearSecondaryTargets();
    }

    public virtual void RollSpeed()
    {
        Speed = Owner.RollSlotSpeed(this);
    }

    /// <summary>
    /// Allows effects to modify this skill slot's targets.
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    public virtual void ResolveTargets(EffectContext ctx)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Registers the incoming target to this skill slot's weak reference.
    /// </summary>
    /// <param name="incomingTargeter"></param>
    public virtual void RegisterIncomingTarget(SkillSlot incomingTargeter)
    {

        var weakRef = new WeakReference<SkillSlot>(
        incomingTargeter 
        ?? throw new ArgumentNullException(nameof(incomingTargeter))
        );

        Incoming = weakRef;
        SlotTargeted?.Invoke(incomingTargeter);
    }

} 
