using System;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Interface;
using OpenCompany.Models.Context;

namespace OpenCompany.Models.Effects;

public partial class Trigger : ITrigger
{
    public Trigger(
        StringName e, 
        IEnumerable<IEffect> effects,
        IEnumerable<ICondition> conditions
        )
    {
        Conditions = [.. conditions];
        Effects = [..effects];
        Event = e;
    }

    public List<ICondition> Conditions { get; set; }
    public List<IEffect> Effects { get; set; }
    public StringName Event { get; set; }

    /// <summary>
    /// Attempts to fire this Trigger if the conditions are correct.
    /// </summary>
    /// <param name="ctx"></param>
    public void Fire(EffectContext ctx)
    {
        if (ctx.Event != Event) return;

        if (Conditions.Any(cond => !cond.Evaluate(ctx))) return;

        foreach (var effect in Effects)
            effect.Apply(ctx);
    }

    public void Apply(EffectContext ctx)
    {
        Fire(ctx);
    }
}