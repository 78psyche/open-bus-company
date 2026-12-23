using System;
using OpenCompany.Models;
using OpenCompany.Models.Interface;
using OpenCompany.Models.Context;

namespace OpenCompany.Models.Backend;

/// <summary>
/// A helper class for executing lists of effects.
/// </summary>
public static partial class EffectPipeline
{
    public static void DoEffects<TContext>(IEnumerable<IEffect<TContext>> effects, TContext ctx)
    {
        foreach (var effect in effects.OrderBy(e => e.Priority))
        { 
            if (effect.CanApply(ctx)) effect.Apply(ctx);
        }
    }
}