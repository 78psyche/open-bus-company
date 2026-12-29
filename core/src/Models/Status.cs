using System;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Context;
using OpenCompany.Models.Interface;

namespace OpenCompany.Models;

/// <summary>
/// A runtime status owned by one personality throughout its lifetime.
/// </summary>
public partial class Status : IStackableStatus
{
    public Personality? Subject { get; protected set; }

    Personality? IStatus.Subject
    {
        get => Subject;
        set => Subject = value;
    }

    /// <summary>
    /// The status effect's name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public StringName Identifier { get; set; } = "OpenCompany:NewStatus";

    /// <summary>
    /// The current stack / potency of the status effect.
    /// </summary>
    public int? Stack { get; set; }

    /// <summary>
    /// The current count of the status effect.
    /// </summary>
    public int? Count { get; set; }

    /// <summary>
    /// The base stack of the status, what the status begins as when inflicted without a stack value.
    /// </summary>
    public int? BaseStack { get; set; }
    /// <summary>
    /// The base count of the status, what the status begins as when inflicted without a count value.
    /// </summary>
    public int? BaseCount { get; set; }

    /// <summary>
    /// The effects associated with this status, keyed by event name.
    /// </summary>
    public Dictionary<StringName, IList<IEffect>> Effects { get; } = [];

    public List<ICondition> ExpirationConditions { get; set; } = [];

    /// <summary>
    /// Retrieves all effects for the given eventName,
    /// or status-wide effects if none is specified. 
    /// </summary>
    public virtual IEnumerable<IEffect> GetEffects(StringName eventName)
    {
        return Effects.TryGetValue(eventName, out var effects)
            ? effects
            : [];
    }

    /// <inheritdoc/>
    public virtual void OnAdded() { }

    /// <inheritdoc/>
    public virtual void OnRemoved() { }
}