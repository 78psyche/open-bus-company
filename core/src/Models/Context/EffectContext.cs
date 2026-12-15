using System;
using OpenCompany.Models.Interface;
using OpenCompany.Models.Backend;

namespace OpenCompany.Models.Context;

public partial class EffectContext
{
    public EffectContext(CombatState state, Object? source = null)
    {
        State = state;
        Source = source;
    }

    public EffectContext(CombatState state, SkillContext skillContext, Object? source = null)
    {
        State = state;
        SkillContext = skillContext;
        Source = source;
    }

    public object? Source { get; }


    /// <summary>
    /// A persistent reference to the current combat state.
    /// </summary>
    public CombatState State { get; }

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

    public void CompleteQueuedEffects()
    {
        List<IEffectModifier> effectModifiers = (List<IEffectModifier>)QueuedEffects.Where(e => e is IEffectModifier);

        foreach (IEffectModifier effectModifier in effectModifiers)
        {
            effectModifier.PreApply(this, QueuedEffects);
        }

        foreach (IEffect effect in QueuedEffects)
        {
            effect.Apply(this);
        }

        foreach (IEffectModifier effectModifier in effectModifiers)
            effectModifier.PostApply(this, CompletedEffects);


    }

}
