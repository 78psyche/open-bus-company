using System;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Interface;
using OpenCompany.Models.Context;

namespace OpenCompany.Models.Effects;

public partial class Conditional<TContext> : IConditionalEffect<TContext>
{
    public Conditional() {}

    public Conditional(
        IEnumerable<IEffect<TContext>> effects,
        IEnumerable<ICondition<TContext>> conditions
        )
    {
        Conditions = [.. conditions];
        Effects = [..effects];
    }

    public List<ICondition<TContext>> Conditions { get; set; } = [];
    public List<IEffect<TContext>> Effects { get; set; } = [];

    /// <summary>
    /// Attempts to fire this Conditional if the conditions are correct.
    /// </summary>
    /// <param name="ctx"></param>
    public void Fire(TContext ctx)
    {
        if (Conditions.Any(cond => !cond.Evaluate(ctx))) return;

        EffectPipeline.DoEffects(Effects, ctx);
    }

    public void Apply(TContext ctx)
    {
        Fire(ctx);
    }
}

public partial class Conditional : Conditional<EffectContext>, IConditionalEffect, IEffect
{
    public Conditional() {}

    public Conditional(
        IEnumerable<IEffect<EffectContext>> effects,
        IEnumerable<ICondition<EffectContext>> conditions
        ) : base(effects, conditions)
    {}
}