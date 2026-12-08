using System;
using OpenCompany.Models.Interface;

namespace OpenCompany.Models.Backend;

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

    public CombatState State { get; }

    public SkillContext? SkillContext { get; } = null;

    public StringName Event { get; set; } = string.Empty;

}