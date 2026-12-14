using System;
using OpenCompany.Models;
using OpenCompany.Models.Interface;
using OpenCompany.Models.Context;

namespace OpenCompany.Models.Backend;

public static partial class EffectPipeline
{
    public static IEffect[] CollectEffects(EffectContext ctx)
    {
        throw new NotImplementedException("H'well butter my butt and call me a biscuit!");
        return [];

    }

    public static void DoEffects(IEnumerable<IEffect> effects, EffectContext ctx)
    {
        foreach (var effect in effects.OrderBy(e => e.Priority))
        { 
            effect.Apply(ctx);
        }
    }
}