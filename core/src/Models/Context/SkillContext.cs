using System;
using OpenCompany.Models.Interface;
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

    public List<ICoin> Coins
        => Skill.Coins;

    public int Stage = 0;

    public int CurrentPower { get; set; }

    public ICoin? CurrentCoin
        => Stage > 0 && Stage <= Coins.Count
            ? Coins[Stage - 1]
            : null;

    public bool IsResolved
        => Stage > Coins.Count;

    /// <summary>
    /// Creates a damage context for a target of this skill use.
    /// </summary>
    /// <returns>
    /// An uncalculated damage context associated with this skill use.
    /// </returns>
    public DamageContext CreateDamage(
        decimal baseDamage,
        SkillSlot targetSlot,
        int divisions = 1,
        ClashContext? clash = null)
    => new(baseDamage, targetSlot, divisions)
        {
            SkillContext = this,
            Attacker = User,
            Source = Skill.Identifier,
            ClashContext = clash
        };

    /// <summary>
    /// Advances the skill's stage and executes the next.
    /// </summary>
    public void Advance()
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Returns the final power of a simple roll.
    /// </summary>
    /// <returns></returns>
    public int Roll()
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Previews how much damage this skill is estimated to do.
    /// </summary>
    /// <returns></returns>
    public int EvaluateDamage()
    {
        throw new NotImplementedException();
    }
}
