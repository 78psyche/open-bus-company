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

    Affinity GetAffinity();

}

/// <summary>
/// Objects that are to be used as coin types.
/// </summary>
public interface ICoin : IEffectProvider
{

    // TODO: These methods should recieve the eventual SkillContext object.

    /// <summary>
    /// Used to determine whether or not the coin can be broken.
    /// </summary>
    /// <returns></returns>
    bool CanBreak(EffectContext ctx);

    /// <summary>
    /// Executes when the coin is broken.
    /// </summary>
    void OnBreak(EffectContext ctx);

    /// <summary>
    /// Breaks the coin.
    /// </summary>
    void Break(EffectContext ctx);

    /// <summary>
    /// Executes when flipped and decides the outcome of the flip.
    /// </summary>
    /// <returns></returns>
    bool OnFlip(EffectContext ctx);

    /// <summary>
    /// Executes the coin's effects post-flip.
    /// </summary>
    void OnUse(EffectContext ctx);

    /// <summary>
    /// Applies the coin power.
    /// </summary>
    /// <param name="coinPower"></param>
    /// <param name="context"></param>
    /// <returns></returns>
    decimal ApplyPower(decimal coinPower, EffectContext ctx);

    /// <summary>
    /// Attempts to break another coin.
    /// </summary>
    /// <returns></returns>
    void DoBreak(ICoin coin, EffectContext ctx);

    /// <summary>
    /// Rolls this coin and attempts to check for heads.
    /// Uses the given random property, or a completely new one if null.
    /// </summary>
    /// <returns>True if heads, false if otherwise.</returns>
    bool Roll(Random? random = null, int sanity = 0);

    decimal GetHeadsChance(int sanity = 0);

}

public interface IEffect
{
    int Priority => 0;
    
    void Apply(EffectContext ctx); 
}

public interface IConditionalEffect: IEffect
{
    List<ICondition> Conditions { get; set; }

    List<IEffect> Effects { get; set; }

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
public interface IEffectModifier : IEffect
{
    void PreApply(EffectContext ctx, IList<IEffect> effects);

    void PostApply(EffectContext ctx, IList<IEffect> effects);
}

public interface IEffectProvider
{
    /// <summary>
    /// Retrieves the events from this provider using the
    /// given eventName.
    /// </summary>
    /// <param name="eventName">
    /// The name of the event, used for filtering.
    /// </param>
    /// <returns></returns>
    IEnumerable<IEffect> GetEffects(StringName eventName);
}

/// <summary>
/// An interface for all objects that can be used as Gifts.
/// </summary>
public interface IGift
{
    
    IEnumerable<IEffect> GetEffects(CombatState state);

}

/// <summary>
/// An interface for all status effects that attach to Personalities.
/// </summary>
public interface IStatus: IEffectProvider
{
    public Personality Subject { get; protected set; }

}

/// <summary>
/// An interface for Effects that can be previewed without
/// permanent changes to the game state.
/// </summary>
public interface IPreviewEffect: IEffect
{
    void PreviewApply(EffectContext ctx);
}