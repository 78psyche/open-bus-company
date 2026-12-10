using System;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Interface;

namespace OpenCompany.Models;

/// <summary>
/// The base class for all Skills.
/// </summary>
public partial class Skill : ISinAffinity, IEffectProvider
{
    public Skill() {}

    /// <summary>
    /// What this Skill is called.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The identifier used to denote this Skill.
    /// </summary>
    public StringName Identifier { get; set; } = "open_company:new_skill";

    public SinAffinity SinAffinity { get; set; }

    /* 

    Statistics

    */

    /// <summary>
    /// The 'base power' of the Skill; what the power value is before any coins are tossed.
    /// </summary>
    public decimal BasePower { get; set; } = 0;

    /// <summary>
    /// The power each coin has, usually multiplied by the heads count
    /// and added to the base power to determine the final power.
    /// </summary>
    public decimal CoinPower { get; set; } = 1;

    /// <summary>
    /// The list of coins this skill goes through to determine the final power.
    /// </summary>
    public List<ICoin> Coins { get; set; } = [];

    /*

    Effects

    */

    public List<IEffect> Effects { get; set; } = [];

    public virtual IEnumerable<IEffect> GetEffects()
        => Effects;

    public virtual SinAffinity GetSinAffinity()
        => SinAffinity;

    /// <summary>
    /// Generates a new SkillContext using the given information and begins use of the skill.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="targets"></param>
    /// <returns></returns>
    public SkillContext Use(Personality user, IEnumerable<Personality> targets)
    {
        if (user == null) throw new ArgumentNullException
        (nameof(user), "Call to Skill.Use() without a valid user.");

        if (targets.Count() == 0) throw new InvalidOperationException
        ("Tried to use a skill without any targets!");

    }

}