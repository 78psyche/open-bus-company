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

public interface IEffect<TContext>
{
    int Priority => 0;
    
    bool CanApply(TContext ctx) => true;

    void Apply(TContext ctx); 
}

public interface IEffect : IEffect<EffectContext>
{
    
}

public interface IConditionalEffect<TContext> : IEffect<TContext>
{
    List<ICondition<TContext>> Conditions { get; set; }

    List<IEffect<TContext>> Effects { get; set; }

    void Fire(TContext ctx);

    void IEffect<TContext>.Apply(TContext ctx)
    {
        Fire(ctx);
    }
}

public interface IConditionalEffect : IConditionalEffect<EffectContext>
{
}

public interface ICondition<TContext>
{
    bool Evaluate(TContext ctx);
}

public interface ICondition : ICondition<EffectContext>
{
}

/// <summary>
/// Modifies combat effects before and after they're applied.
/// </summary>
public interface IEffectModifier : IEffect
{
    void PreApply(EffectContext ctx, IList<IEffect> effects);

    void PostApply(EffectContext ctx, IList<IEffect> effects);
}

public interface IEffectProvider<TContext>
{
    IEnumerable<IEffect<TContext>> GetEffects
    (StringName eventName);


}

public interface IEffectProvider : IEffectProvider<EffectContext>
{
    new IEnumerable<IEffect> GetEffects(StringName eventName);

    IEnumerable<IEffect<EffectContext>>
        IEffectProvider<EffectContext>.GetEffects(StringName eventName)
            => GetEffects(eventName);
}

/// <summary>
/// An interface for all status effects that attach to Personalities.
/// </summary>
public interface IStatus: IEffectProvider
{
    StringName Identifier { get; }

    public Personality Subject { get; protected set; }

    void AttachToSubject(Personality subject);

}

/// <summary>
/// An interface for Effects that can be previewed without
/// permanent changes to the game state.
/// </summary>
public interface IPreviewEffect: IEffect
{
    void PreviewApply(EffectContext ctx);
}

public interface IValueModifier<T> :IEffect<ValueContext<T>>
{
}

