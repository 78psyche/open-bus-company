using System;
using OpenCompany.Models;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Interface;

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
        Context = skillContext;
        Source = source;
    }

    public Object? Source { get; }

    public CombatState State { get; }

    public SkillContext? Context { get; } = null;



}