using System;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Context;
using OpenCompany.Models.Interface;

namespace OpenCompany.Models.Coin;

/// <summary>
/// A base implementation of ICoin using the standard
/// coin model.
/// </summary>
public partial class Coin : ICoin, IEffectProvider
{

    public List<IEffect> Effects { get; set; } = [];

    public decimal ApplyPower(decimal coinPower, EffectContext context)
    {
        return coinPower;
    }

    public void Break(EffectContext ctx)
    {
        throw new NotImplementedException();
    }

    public bool CanBreak(EffectContext ctx)
    {
        throw new NotImplementedException();
    }

    public bool DoBreak(ICoin coin, EffectContext ctx)
    {
        throw new NotImplementedException();
    }

    public void OnBreak(EffectContext ctx)
    {
        throw new NotImplementedException();
    }

    public bool OnFlip(EffectContext ctx)
    {
        throw new NotImplementedException();
    }

    public void OnUse(EffectContext ctx)
    {
        throw new NotImplementedException();
    }

    IEnumerable<IEffect> GetEffects() => Effects;

    IEnumerable<IEffect> IEffectProvider.GetEffects()
    {
        return GetEffects();
    }
}
