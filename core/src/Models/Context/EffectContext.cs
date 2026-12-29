using System;
using OpenCompany.Models.Interface;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Effects;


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
        IEnumerable<EffectEntry> effects,
        object? source = null
        ) : this(state, skillContext, source)
    {
        QueuedEffects.AddRange(effects);
    }

    public object? Source { get; } = source;

    public IEffectProvider? CurrentProvider { get; private set; }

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

    public List<EffectEntry> CompletedEffects { get; } = [];

    /// <summary>
    /// The next effects to be applied to the game state.
    /// </summary>
    public List<EffectEntry> QueuedEffects { get; set; } = [];

    /// <summary>
    /// All effects stored in this EffectContext.
    /// </summary>
    public IEnumerable<EffectEntry> AllEffects
        => QueuedEffects.Concat(CompletedEffects);

    public void CompleteQueuedEffects()
    {
        var previous = CurrentProvider;
        List<EffectEntry> checkedEntries = [];
        List<EffectEntry> executedEntries = [];

        try
        {
            while (true)
            {
                QueuedEffects = QueuedEffects
                    .OrderBy(e => e.Effect.Priority)
                    .Where(e => IsEligible(e, checkedEntries))
                    .ToList();

                int index = QueuedEffects.FindIndex(e =>
                    e.Effect is IEffectModifier &&
                    !executedEntries.Any(r =>
                        ReferenceEquals(r.Effect, e.Effect) &&
                        ReferenceEquals(r.Provider, e.Provider)));

                if (index < 0)
                    break;

                var entry = QueuedEffects[index];
                CurrentProvider = entry.Provider;

                ((IEffectModifier)entry.Effect)
                    .PreApply(this, QueuedEffects);

                executedEntries.Add(entry);
            }

            var batch = QueuedEffects.ToArray();

            foreach (var entry in batch)
            {
                CurrentProvider = entry.Provider;

                entry.Effect.Apply(this);
                CompletedEffects.Add(entry);
                QueuedEffects.Remove(entry);
            }

            foreach (var entry in executedEntries)
            {
                CurrentProvider = entry.Provider;

                ((IEffectModifier)entry.Effect)
                    .PostApply(this, CompletedEffects);
            }
        }
        finally
        {
            CurrentProvider = previous;
        }
    }

    private bool IsEligible(EffectEntry entry, List<EffectEntry> checkedEntries)
    {
        if (checkedEntries.Any(e =>
            ReferenceEquals(e.Effect, entry.Effect) &&
            ReferenceEquals(e.Provider, entry.Provider)))
            return true;

        CurrentProvider = entry.Provider;

        if (!entry.Effect.CanApply(this))
            return false;

        checkedEntries.Add(entry);
        return true;
    }

    /// <summary>
    /// Queues a single effect to be applied the next time all effects are completed.
    /// </summary>
    public void QueueEffect(IEffect effect, IEffectProvider provider)
        => QueuedEffects.Add(new EffectEntry(effect, provider));

    /// <summary>
    /// Queues a number of effects to be applied the next time all effects are completed.
    /// </summary>
    public void QueueEffects(IEnumerable<IEffect> effects, IEffectProvider provider)
        => QueuedEffects.AddRange(effects.Select(e => new EffectEntry(e, provider)));

    /// <summary>
    /// Queue's all of an EffectProvider's effects for the current event.
    /// </summary>
    /// <param name="provider"></param>
    public void QueueProvider(IEffectProvider provider)
        => QueueEffects(provider.GetEffects(Event), provider);

    /// <summary>
    /// Applies the given effect, sourced from the queue, and moves it to 
    /// CompletedEffects.
    /// </summary>
    private void ApplyQueuedEffect(EffectEntry entry)
    {
        var previous = CurrentProvider;
        CurrentProvider = entry.Provider;

        try
        {
            if (entry.Effect.CanApply(this))
            {
                entry.Effect.Apply(this);
                CompletedEffects.Add(entry);
            }

            QueuedEffects.Remove(entry);
        }
        finally
        {
            CurrentProvider = previous;
        }
    }
}
