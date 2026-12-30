using System;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Interface;

namespace OpenCompany.Models.Context;

/// <summary>
/// A container for one singular value calculation. 
/// </summary>
/// <typeparam name="T"></typeparam>
public class ValueContext<T>
{

    public ValueContext(Personality subject, T baseValue)
    {
        Subject = subject;
        BaseValue = baseValue;
        Value = baseValue;
    }

    public Personality Subject { get; }

    public Personality? Other { get; set; }

    public T BaseValue { get; }
    public T Value { get; set; }

    public object? Source { get; set;}

    public SkillContext? SkillContext { get; set; }

    public DamageContext? DamageContext { get; set; }   

    public T Resolve(IEnumerable<IEffect<ValueContext<T>>> effects)
    {
        EffectPipeline.DoEffects(effects, this);
        return Value;
    }

}