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
    /// <summary>
    /// The event that will trigger this DeferredEffect's execution.
    /// </summary>
    StringName EventName { get; set; }

    /// <summary>
    /// Flags that configure DeferredEffect behavior.
    /// </summary>
    DeferFlags DeferFlags { get; set; }

    /// <summary>
    /// Whether or not this DeferredEffect is to be executed at the current moment.
    /// </summary>
    /// <param name="ctx">The current effect context.</param>
    /// <param name="eventName">The event</param>
    /// <returns></returns>
    bool TryForExecute(EffectContext ctx, StringName eventName);

    /// <summary>
    /// Activates this DeferredEffect.
    /// </summary>
    /// <param name="ctx"></param>
    /// <param name="eventName"></param>
    void Execute (EffectContext ctx, StringName eventName);

    void IEffect<EffectContext>.Apply(EffectContext ctx)
    {
        ctx.State.RegisterDeferredEntry(this, DeferFlags);
    }
}

/// <summary>
/// A entry in a list of deferred effects.
/// </summary>
/// <param name="flags">Optional parameters for configuring effect deferral.</param>
/// <param name="eventName">The event name that this effect is to be triggered on.</param>
/// <param name="effect"></param>
public class DeferredEntry(
    DeferFlags flags,
    StringName eventName,
    IDeferredEffect effect
    )
    

{
    public DeferFlags Flags { get; } = flags;

    public StringName EventName { get; } = eventName;

    public IDeferredEffect Effect { get; } = effect;

    public int Priority 
        => Effect.Priority;

    public bool TryForExecute(EffectContext ctx, StringName eventName)
        => Effect.TryForExecute(ctx, eventName);
    
    public void Execute(EffectContext ctx, StringName eventName)
        => Effect.Execute(ctx, eventName);

    /// <summary>
    /// Whether the DeferredEntry is valid for addition to a list.
    /// </summary>
    /// <returns>True if valid, else false.</returns>
    public bool IsValid()
    {
        return Effect != null && !EventName.IsNullOrEmpty();
    }

}