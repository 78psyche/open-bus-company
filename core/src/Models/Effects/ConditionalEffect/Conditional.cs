using System;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Interface;
using OpenCompany.Models.Context;

namespace OpenCompany.Models.Effects;

public partial class Conditional : IConditionalEffect
{
    public Conditional() {}

    public Conditional(
        IEnumerable<IEffect<EffectContext>> effects,
        IEnumerable<ICondition<EffectContext>> conditions
        )
    {
        Conditions = [.. conditions];
        Effects = [..effects];
    }

    public List<ICondition<EffectContext>> Conditions { get; set; } = [];
    public List<IEffect<EffectContext>> Effects { get; set; } = [];

    /// <summary>
    /// Attempts to fire this Conditional if the conditions are correct.
    /// </summary>
    /// <param name="ctx"></param>
    public void Fire(EffectContext ctx)
    {
        if (Conditions.Any(cond => !cond.Evaluate(ctx))) return;

        foreach (var effect in Effects)
            effect.Apply(ctx);
    }

    public void Apply(EffectContext ctx)
    {
        Fire(ctx);
    }
}