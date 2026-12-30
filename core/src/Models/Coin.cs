using System;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Context;
using OpenCompany.Models.Interface;

namespace OpenCompany.Models.Coin;

/// <summary>
/// A base implementation of ICoin using the standard
/// coin model.
/// </summary>
public partial class Coin : ICoin
{

    public delegate void CoinHandler(EffectContext ctx);

    public event CoinHandler? OnBreakEvent;
    public event CoinHandler? OnUseEvent;
    public event CoinHandler? OnFlipEvent;

    /// <summary>
    /// Whether the coin's most recent flip landed on heads.
    /// </summary>
    public bool IsHeads { get; set; }

    /// <summary>
    /// Whether or not the coin has been broken from a clash.
    /// </summary>
    public bool IsBroken { get; set; }

    public int? OverridePower { get; set; }

    /// <summary>
    /// Applies the Coin Power value.
    /// </summary>
    /// <param name="coinPower">The coin power that this coin is to apply.</param>
    /// <param name="context">The effect context that this coin is being applied in.</param>
    /// <returns></returns>
    public virtual int ApplyPower(int coinPower, bool heads, SkillContext? ctx = null)
        => heads ? coinPower : 0;

    /// <summary>
    /// Breaks this coin.
    /// </summary>
    /// <param name="ctx">
    /// The EffectContext for effect queuing.</param>
    public void Break(EffectContext ctx)
    {
        IsBroken = true;
        EventDispatch(ctx, "OnBreak", OnBreak, OnBreakEvent);
    }

    public virtual bool CanBreak(EffectContext ctx)
    {
        return !IsBroken;
    }

    public virtual void DoBreak(ICoin coin, EffectContext ctx)
    {
        if (!coin.CanBreak(ctx))
            return;

        coin.Break(ctx);
    }

    /// <inheritdoc/>
    public bool Flip(EffectContext ctx, int sanity = 0)
    {
        IsHeads = Roll(ctx.State.Random, sanity);
        EventDispatch(ctx, "OnFlip", OnFlip, OnFlipEvent);
        return IsHeads;
    }

    /// <inheritdoc/>
    public void Use(EffectContext ctx)
        => EventDispatch(ctx, "OnUse", OnUse, OnUseEvent);

    /// <summary>
    /// Runs after the coin breaks, before listeners and effects.
    /// </summary>
    protected virtual void OnBreak(EffectContext ctx) { }

    /// <summary>
    /// Runs after IsHeads is set. Override Roll to change the roll itself.
    /// </summary>
    protected virtual void OnFlip(EffectContext ctx) { }

    /// <summary>
    /// Runs before use listeners and effects.
    /// </summary>
    protected virtual void OnUse(EffectContext ctx) { }


    private void EventDispatch(EffectContext ctx, StringName key, CoinHandler hook, CoinHandler? listeners)
    {
        ctx.Event = key;
        hook(ctx);
        listeners?.Invoke(ctx);
        ctx.QueueEffects(GetEffects(key), this);
        ctx.State.Events.Signal(key, ctx);
    }

    /// <summary>
    /// This List's dictionary of Effects by event.
    /// </summary>
    public virtual Dictionary<StringName, List<IEffect>> Effects { get; set; } = [];

    /// <summary>
    /// Retrieves all effects for the given eventName,
    /// or coin-wide effects if none is specified. 
    /// </summary>
    /// <param name="eventName">The name of the game event being used to collect effects.</param>
    /// <returns>This Coin's list of effects.</returns>
    public virtual IEnumerable<IEffect> GetEffects(StringName eventName)
    {
        return Effects.TryGetValue(eventName, out var effects) ? effects : [];
    }

    /// <summary>
    /// Rolls this coin to determine if it lands on Heads or Tails.
    /// </summary>
    /// <param name="random">The random number generator to use for the roll. If null, a new instance will be used.</param>
    /// <param name="sanity">The sanity modifier affecting the coin's chance to hit Heads.</param>
    /// <returns>True if the coin lands on Heads, false otherwise.</returns>

    public virtual bool Roll(Random? random = null, int sanity = 0)
    {
        random ??= new Random();
        return random.NextDouble() < (double)GetHeadsChance(sanity);
    }

    /// <summary>
    /// Returns the chance, as a percentage, that this coin will hit Heads. 
    /// </summary>
    /// <param name="sanity">The sanity modifier affecting the coin's chance to hit Heads.</param>
    /// <returns>The probability as a decimal between 0 and 1.</returns>
    public virtual decimal GetHeadsChance(int sanity = 0)
    {
        return (50m + Math.Clamp(sanity, -45, 45)) / 100m;
    }
}
