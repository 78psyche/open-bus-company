using System;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Interface;

namespace OpenCompany.Models.Coin;

/// <summary>
/// A base implementation of ICoin using the standard
/// coin model.
/// </summary>
public partial class Coin : ICoin
{
    public decimal ApplyPower(decimal coinPower, SkillContext context)
    {
        return coinPower;
    }

    public void Break()
    {
        throw new NotImplementedException();
    }

    public bool CanBreak()
    {
        throw new NotImplementedException();
    }

    public void OnBreak()
    {
        throw new NotImplementedException();
    }

    public bool OnFlip()
    {
        throw new NotImplementedException();
    }

    public void OnUse()
    {
        throw new NotImplementedException();
    }
}
