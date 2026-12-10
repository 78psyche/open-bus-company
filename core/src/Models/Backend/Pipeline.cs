using System;
using OpenCompany.Models;
using OpenCompany.Models.Interface;
using OpenCompany.Models.Context;

namespace OpenCompany.Models.Backend;

public static partial class EffectPipeline
{
    public static void DoEffects(IEnumerable<IEffect> effects, EffectContext ctx)
    {
        foreach (var effect in effects.OrderBy(e => e.Priority))
        { 
            effect.Apply(ctx);
        }
    }
}