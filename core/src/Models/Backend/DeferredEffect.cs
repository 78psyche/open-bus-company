using System;
using System.Linq.Expressions;
using OpenCompany;
using OpenCompany.Models;
using OpenCompany.Models.Context;
using OpenCompany.Models.Effects;
using OpenCompany.Models.Interface;

namespace OpenCompany.Models.Backend;


[Flags]
public enum DeferFlags
{
    None = 0,

    /// <summary>
    /// Do not remove the DeferredEntry from the registry
    /// when it is applied for the first time.
    /// </summary>
    Repeat = 1 << 0,
}

/// <summary>
/// An interface for Effects that do not apply immediately but on a given event.
/// </summary>
public interface IDeferredEffect : IEffect
{   
    StringName EventName { get; set; }

    DeferFlags DeferFlags { get; set; }

    bool TryForExecute(EffectContext ctx, StringName eventName);

    void Execute (EffectContext ctx, StringName eventName);

    void IEffect.Apply(EffectContext ctx)
    {
        ctx.State.DeferEffect(this, DeferFlags, EventName);
    }
}

public class DeferredEntry
{
    
    public DeferredEntry(
        DeferFlags flags,
        StringName eventName,
        IDeferredEffect effect
    )
    {
        Flags = flags;
        EventName = eventName;
        Effect = effect;
    }

    public DeferFlags Flags { get; } = DeferFlags.None;

    public StringName EventName { get; } = StringName.Empty;

    public IDeferredEffect Effect { get; } 

    public int Priority 
        => Effect.Priority;

    public bool TryForExecute(EffectContext ctx, StringName eventName)
        => Effect.TryForExecute(ctx, eventName);
    
    public void Execute(EffectContext ctx, StringName eventName)
        => Effect.Execute(ctx, eventName);

}