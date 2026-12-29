using System;
using System.Collections.Specialized;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Interface;

namespace OpenCompany.Models;

public partial class Personality
{
    public delegate void ChangeHandler(Personality target);

    public delegate void SkillSlotHandler(Personality target, SkillSlot slot);

    public delegate void SkillHandler(Personality target, Skill skill);

    public delegate void StatusHandler(Personality target, IStatus status);

    public delegate void LevelHandler(Personality target, int level);


    /// <summary>
    /// Invoked when this Personalitý's level changes,
    /// </summary>
    public event LevelHandler? LevelChanged;

    /// <summary>
    /// Invoked when this Personality has a positive level change.
    /// </summary>
    public event LevelHandler? LevelUp;

    /// <summary>
    /// Invoked when this Personality's skill slots change.
    /// </summary>
    public event ChangeHandler? SkillSlotsChanged;

    /// <summary>
    /// Invoked when this Personality gains a skill slot.
    /// </summary>
    public event SkillSlotHandler? SkillSlotAdded;

    /// <summary>
    /// Invoked when this Personality adds a skill to a skill slot.
    /// </summary>
    public event SkillSlotHandler? SkillAddedToSlot;

    /// <summary>
    /// Invoked when this Personality uses a skill.
    /// </summary>
    public event SkillHandler? SkillUsed;
    
    /// <summary>
    /// Invoked when this Personality gains a status.
    /// </summary>
    public event StatusHandler? StatusAdded;

    /// <summary>
    /// Invoked when this personality loses a status.
    /// </summary>
    public event StatusHandler? StatusRemoved;

    /// <summary>
    /// Invoked when this Personality's statuses change.
    /// </summary>
    public event ChangeHandler? StatusesChanged;

    protected virtual void OnStatusAdded(IStatus status)
        => StatusAdded?.Invoke(this, status);

    protected virtual void OnStatusesChanged()
        => StatusesChanged?.Invoke(this);

    protected virtual void OnStatusRemoved(IStatus status)
        => StatusRemoved?.Invoke(this, status);

    public event Action<Personality, StringName>? Died;

    protected virtual void OnSkillSlotsChanged()
        => SkillSlotsChanged?.Invoke(this);

    protected virtual void OnSkillSlotAdded(SkillSlot slot)
        => SkillSlotAdded?.Invoke(this, slot);

    protected virtual void OnSkillUsed(Skill skill)
        => SkillUsed?.Invoke(this, skill);

    protected virtual void OnDeath(StringName source = default)
        => Died?.Invoke(this, source);

    protected virtual void OnSkillAddedToSlot(SkillSlot slot)
        => SkillAddedToSlot?.Invoke(this, slot);
}