using System;
using OpenCompany.Models.Interface;
using OpenCompany.Models.Backend;

namespace OpenCompany.Models.Context;

public partial class EffectContext(CombatState state, object? source = null)
{
    public EffectContext(CombatState state, SkillContext skillContext, object? source = null)
        : this(state, source)
    {
        SkillContext = skillContext;
    }

    public EffectContext
        (
        CombatState state,
        SkillContext skillContext,
        IEnumerable<IEffect> effects,
        object? source = null
        ) : this(state, skillContext, source)
    {
        QueuedEffects.AddRange(effects);
    }

    public object? Source { get; } = source;


    /// <summary>
    /// A persistent reference to the current combat state.
    /// </summary>
    public CombatState State { get; } = state;

    /// <summary>
    /// The skill being modified, or null for effects outside a skill usage.
    /// </summary>
    public SkillContext? SkillContext { get; } = null;

    /// <summary>
    /// The attack being modified, or null for effects outside a damage calculation.
    /// </summary>
    public DamageContext? DamageContext { get; set; }

    public StringName Event { get; set; } = string.Empty;

    public List<IEffect> CompletedEffects { get; } = [];

    /// <summary>
    /// The next effects to be applied to the game state.
    /// </summary>
    public List<IEffect> QueuedEffects { get; set; } = [];

    /// <summary>
    /// All effects stored in this EffectContext.
    /// </summary>
    public IEnumerable<IEffect> AllEffects
        => QueuedEffects.Concat(CompletedEffects);

    public void CompleteQueuedEffects()
    {
        if (QueuedEffects.Count == 0) return;

        QueuedEffects = QueuedEffects.OrderBy(e => e.Priority).ToList();

        IEnumerable<IEffectModifier> effectModifiers = QueuedEffects
        .OfType<IEffectModifier>()
        .OrderBy(e => e.Priority)
        .ToList();

        foreach (IEffectModifier effectModifier in effectModifiers)
            effectModifier.PreApply(this, QueuedEffects);

        List<IEffect> queue = [.. QueuedEffects.OrderBy(e => e.Priority)];

        foreach (IEffect effect in queue)
            ApplyQueuedEffect(effect);

        foreach (IEffectModifier effectModifier in effectModifiers)
            effectModifier.PostApply(this, CompletedEffects);
    }

    /// <summary>
    /// Queues a single effect to be applied the next time all effects are completed.
    /// </summary>
    public void QueueEffect(IEffect effect)
        => QueuedEffects.Add(effect);

    /// <summary>
    /// Queues a number of effects to be applied the next time all effects are completed.
    /// </summary>
    public void QueueEffects(IEnumerable<IEffect> effects)
        => QueuedEffects.AddRange(effects);

    /// <summary>
    /// Applies the given effect, sourced from the queue, and moves it to 
    /// CompletedEffects.
    /// </summary>
    private void ApplyQueuedEffect(IEffect effect)
    {
        effect.Apply(this);
        QueuedEffects.Remove(effect);
        CompletedEffects.Add(effect);
    }

}
