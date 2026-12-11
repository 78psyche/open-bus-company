using System;
using OpenCompany.Models.Interface;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Backend.Cloner;

namespace OpenCompany.Models.Context;

/// <summary>
/// Created when a skill is first used and holds information about a single skill usage,
/// and use to calculate its results.
/// </summary>
public partial class SkillContext
{

    public SkillContext(Personality user, 
    IEnumerable<SkillSlot> targets, 
    Skill skill,
    CombatState state
    )
    {
        User = user;
        Targets = [.. targets];
        BaseSkill = skill ?? throw new ArgumentNullException(nameof(skill));
        Skill = Cloner.DeepClone(BaseSkill) ?? throw new InvalidOperationException
        ($"Could not clone skill object from {BaseSkill}!");
        State = state;
    }

    public List<SkillSlot> Targets { get; set; } = [];

    public Personality User { get; set; }

    public Skill Skill { get; set; }

    public Skill BaseSkill { get; }

    public CombatState State { get; }

    public List<IGift> Gifts { get; private set; } = [];

    public List<ICoin> Coins
        => Skill.Coins;

    public int Stage = 0;

    public bool IsResolved
        => Stage > Coins.Count;

    /// <summary>
    /// Advances the skill's stage and executes the next.
    /// </summary>
    public void Advance()
    {
        throw new NotImplementedException();
    }
}