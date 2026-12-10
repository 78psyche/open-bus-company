using System;
using OpenCompany.Models.Interface;
using OpenCompany.Models.Backend;

namespace OpenCompany.Models.Context;

public partial class SkillContext
{

    public SkillContext(Personality user, 
    IEnumerable<Personality> targets, 
    Skill skill,
    CombatState state
    )
    {
        User = user;
        Targets = targets.ToList();
        Skill = skill;
        State = state;
    }

    public List<Personality> Targets { get; set; } = [];

    public Personality User { get; set; }

    public Skill Skill { get; set; }

    public CombatState State { get; }

    public List<IGift> Gifts { get; private set; } = [];

    public List<ICoin> Coins
        => Skill.Coins;

    public int CurrentCoin = 0;

    public bool IsResolved
        => CurrentCoin > Coins.Count;
}