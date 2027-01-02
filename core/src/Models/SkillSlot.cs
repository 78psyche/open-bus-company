using System;
using System.Collections.Generic;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Context;
using OpenCompany.Models.Interface;

namespace OpenCompany.Models;

/// <summary>
/// An opportunity for a Personality to use a Skill.
/// </summary>
public partial class SkillSlot
{
    public delegate void ChangeHandler(SkillSlot slot);

    /// <summary>
    /// Invoked when this slot is targeted.
    /// </summary>
    public event ChangeHandler? IncomingTarget;

    /// <summary>
    /// Invoked when this slot targets another slot, and returns
    /// this slot as well as the target slot.
    /// </summary>
    public event Action<SkillSlot, SkillSlot?>? OutgoingTarget;

    /// <summary>
    /// Invoked when this slot's targets change.
    /// </summary>
    public event ChangeHandler? OutgoingTargetingChanged;

    public event Action<SkillSlot, Skill?>? SkillAddedToSlot;

    public SkillSlot(Personality owner) : this(owner, null) { }

    public SkillSlot(Personality owner, Skill? skill)
    {
        Owner = owner ?? throw new ArgumentNullException(nameof(owner));
        Skill = skill;
    }

    /// <summary>
    /// The personality that owns this SkillSlot.
    /// </summary>
    public Personality Owner { get; }

    /// <summary>
    /// This individual slot's speed value.
    /// </summary>
    public int Speed { get; set; }

    /// <summary>
    /// This slot's slot weight.
    /// </summary>
    public int Weight { get; set; } = 1;

    /// <summary>
    /// The skill contained in this slot.
    /// </summary>
    public Skill? Skill 
    { 
        get => _skill;
        set
        {
            _skill = value;
            SkillAddedToSlot?.Invoke(this, _skill);
        }
    }
    private Skill? _skill;

    /// <summary>
    /// The target skill slot this skill is intending to hit.
    /// </summary>
    public SkillSlot? PrimaryTarget { get; private set; }

    /// <summary>
    /// Any additional targets of the skill slot.
    /// </summary>
    public List<SkillSlot> SecondaryTargets { get; } = [];

    /// <summary>
    /// Returns all of this slot's targets in an array, 
    /// with the primary target being first if non-null.
    /// </summary>
    public SkillSlot[] GetTargets()
    {
        if (PrimaryTarget != null)
            return [PrimaryTarget, .. SecondaryTargets];

        return [.. SecondaryTargets];
    }

    /// <summary>
    /// Returns the skill slots targeting this slot.
    /// </summary>
    public List<SkillSlot> IncomingTargeters { get; } = [];

    /// <summary>
    /// Sets the given skill slot to be this slot's primary target,
    /// moving it up from secondary if needed.
    /// </summary>
    public virtual void SetPrimaryTarget(SkillSlot? slot)
    {
        if (PrimaryTarget == slot) return;

        PrimaryTarget?.UnregisterIncomingTarget(this);

        if (slot != null)
            SecondaryTargets.Remove(slot);

        PrimaryTarget = slot;
        slot?.RegisterIncomingTarget(this);

        OutgoingTarget?.Invoke(this, slot);
        OutgoingTargetingChanged?.Invoke(this);
    }

    /// <summary>
    /// Adds a new secondary target to the array.
    /// </summary>
    /// <param name="slot"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public virtual void AddSecondaryTarget(SkillSlot slot)
    {

        if (slot == null) throw new ArgumentNullException(nameof(slot));

        if (PrimaryTarget == slot
        || SecondaryTargets.Contains(slot))
            return;

        SecondaryTargets.Add(slot);
        slot.RegisterIncomingTarget(this);
        OutgoingTarget?.Invoke(this, slot);
        OutgoingTargetingChanged?.Invoke(this);
    }

    /// <summary>
    /// Removes the given target slot depending on whether 
    /// it is a primary or secondary target of this slot. 
    /// </summary>
    public virtual void RemoveTarget(SkillSlot slot)
    {
        if (slot == null) throw new ArgumentNullException(nameof(slot));

        if (PrimaryTarget == slot) SetPrimaryTarget(null);

        else if (SecondaryTargets.Remove(slot))
        {
            slot.UnregisterIncomingTarget(this);
            OutgoingTargetingChanged?.Invoke(this);
        }
    }

    /// <summary>
    /// Clears all outgoing targets.
    /// </summary>
    /// <param name="secondaryOnly">
    /// Whether or not to preserve the primary target.
    /// </param>
    public virtual void ClearTargets(bool secondaryOnly = false)
    {
        bool clearPrimary = !secondaryOnly && PrimaryTarget != null;

        if (!clearPrimary && SecondaryTargets.Count == 0) return;

        if (clearPrimary)
        {
            PrimaryTarget?.UnregisterIncomingTarget(this);
            PrimaryTarget = null;
        }

        foreach (SkillSlot slot in SecondaryTargets)
            slot.UnregisterIncomingTarget(this);

        SecondaryTargets.Clear();

        if (clearPrimary) OutgoingTarget?.Invoke(this, null);

        OutgoingTargetingChanged?.Invoke(this);
    }

    public virtual void RollSpeed() => Speed = Owner.RollSlotSpeed(this);

    /// <summary>
    /// Runs targeting effects with this slot as the source. Effects use the slot's
    /// targeting methods to redirect or add targets.
    /// </summary>
    public virtual void ResolveTargets(EffectContext ctx)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Registers the incoming target into this slot's incoming targets array.
    /// </summary>
    protected virtual void RegisterIncomingTarget(SkillSlot incomingTargeter)
    {
        if (incomingTargeter == null) throw new ArgumentNullException
        (nameof(incomingTargeter));

        if (incomingTargeter.PrimaryTarget != this &&
            !incomingTargeter.SecondaryTargets.Contains(this))

            throw new InvalidOperationException("Use SetPrimaryTarget or AddSecondaryTarget first.");

        if (IncomingTargeters.Contains(incomingTargeter))
            return;

        IncomingTargeters.Add(incomingTargeter);
        IncomingTarget?.Invoke(incomingTargeter);
    }

    /// <summary>
    /// Removes the incoming targeter from this 
    /// slot's incoming target list.
    /// </summary>
    /// <param name="slot">
    /// The incoming targeter.
    /// </param>
    private bool UnregisterIncomingTarget(SkillSlot slot)
    => IncomingTargeters.Remove(slot);

    /// <summary>
    /// Removes this slot from every incoming slot's target list.
    /// </summary>
    public virtual void ClearIncomingTargets()
    {
        foreach (var slot in IncomingTargeters.ToArray())
            RemoveIncomingTarget(slot);
    }

    /// <summary>
    /// Removes this slot from the given slot's target list.
    /// </summary>
    /// <param name="slot"></param>
    public virtual void RemoveIncomingTarget(SkillSlot slot)
        => slot.RemoveTarget(this);

    public virtual bool IsTargetable(SkillContext skillContext, EffectContext? effectContext = null)
    {
        if (skillContext == null) throw new ArgumentNullException(nameof(skillContext));

        // By default, a slot is targetable if it is not the origin slot of the skill context.
        return skillContext.OriginSlot != this;
        
    }
}
