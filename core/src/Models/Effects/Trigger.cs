using System;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Interface;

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

    public void Fire(EffectContext ctx)
    {
        throw new NotImplementedException();
    }

    public void Apply(EffectContext ctx)
    {
        Fire(ctx);
    }
}