using OpenCompany.Models;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Context;

namespace OpenCompany.Models.Interface;


/// <summary>
/// Objects that have element affinities, like skills and passives.
/// </summary>
public interface IAffinityHolder
{
    
    Affinity Affinity { get; set; }

    Affinity GetSinAffinity();

}

/// <summary>
/// Objects that are to be used as coin types.
/// </summary>
public interface ICoin
{

    // TODO: These methods should recieve the eventual SkillContext object.

    /// <summary>
    /// Used to determine whether or not the coin can be broken.
    /// </summary>
    /// <returns></returns>
    bool CanBreak();

    /// <summary>
    /// Executes when the coin is broken.
    /// </summary>
    void OnBreak();

    /// <summary>
    /// Breaks the coin.
    /// </summary>
    void Break();

    /// <summary>
    /// Executes when flipped and decides the outcome of the flip.
    /// </summary>
    /// <returns></returns>
    bool OnFlip();

    /// <summary>
    /// Executes the coin's effects post-flip.
    /// </summary>
    void OnUse();

    /// <summary>
    /// Applies the coin power.
    /// </summary>
    /// <param name="coinPower"></param>
    /// <param name="context"></param>
    /// <returns></returns>
    decimal ApplyPower(decimal coinPower, SkillContext context);

}

public interface IEffect
{
    int Priority => 0;
    
    void Apply(EffectContext ctx); 
}

public interface ITrigger: IEffect
{
    List<ICondition> Conditions { get; set; }

    List<IEffect> Effects { get; set; }

    StringName Event { get; set; }

    void Fire(EffectContext ctx);

    void IEffect.Apply(EffectContext ctx)
    {
        Fire(ctx);
    }

}

public interface ICondition
{
    bool Evaluate(EffectContext ctx);
}

/// <summary>
/// Modifies combat effects before and after they're applied.
/// </summary>
public interface IEffectModifier
{
    void PreApply(EffectContext ctx, IList<IEffect> effects);

    void PostApply(EffectContext ctx, IList<IEffect> effects);
}

public interface IEffectProvider
{
    IEnumerable<IEffect> GetEffects();
}

/// <summary>
/// An interface for all objects that can be used as Gifts.
/// </summary>
public interface IGift
{
    
    IEnumerable<IEffect> GetEffects(CombatState state);

}