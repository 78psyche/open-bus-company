using System;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Context;
using OpenCompany.Models.Interface;

namespace OpenCompany.Models;

/// <summary>
/// A status effect that attaches itself to a subject and acts upon it and 
/// the game state.
/// </summary>
public partial class Status : IStatus
{

    public Status(Personality personality)
    {
        AttachToSubject(personality);
    }

    public Personality Subject { get; set; } = null!;

    /// <summary>
    /// The status effect's name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public StringName Identifier { get; set; } = "OpenCompany:NewStatus";

    public int Potency { get; set; } = 0;

    public int Count { get; set; } = 0;

    public Dictionary<StringName, IList<IEffect>> Effects { get; } = [];

    /// <summary>
    /// Retrieves all effects for the given eventName,
    /// or skill-wide effects if none is specified. 
    /// </summary>
    public virtual IEnumerable<IEffect> GetEffects(StringName eventName)
    {
        return Effects.TryGetValue(eventName, out var effects)
            ? effects
            : [];
    }

    public void AttachToSubject(Personality subject)
    {
        Subject = subject ?? throw new ArgumentNullException();
    }
}

/// <summary>
/// An effect owned by a Status object.
/// </summary>
public partial class StatusEffect : IEffect
{

    public StatusEffect(Status status)
    {
        Owner = status;
    }

    public Status Owner { get; }

    public Personality Subject
        => Owner.Subject;

    public List<IEffect> Effects { get; set; } = [];

    public void Apply(EffectContext ctx)
    {
        throw new NotImplementedException();
    }
}