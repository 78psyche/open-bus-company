using System;
using OpenCompany.Models.Interface;

namespace OpenCompany.Models.Backend;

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

    private CombatState State { get; }

    public List<IGift> Gifts { get; private set; } = [];

}