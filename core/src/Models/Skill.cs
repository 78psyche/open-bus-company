using System;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Backend.Cloner;
using OpenCompany.Models.Context;
using OpenCompany.Models.Interface;

namespace OpenCompany.Models;

/// <summary>
/// The base class for all Skills.
/// </summary>
public partial class Skill : IAffinityHolder, IEffectProvider
{
    public Skill() { }

    /// <summary>
    /// What this Skill is called.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The identifier used to denote this Skill.
    /// </summary>
    public StringName Identifier { get; set; } = "open_company:new_skill";

    public Affinity Affinity { get; set; }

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

    /// <summary>
    /// Skill-wide effects. 
    /// Per-coin effects should be created in each Coin.
    /// </summary>
    public Dictionary<StringName, List<IEffect>> Effects = [];

    /// <summary>
    /// Retrieves all effects for the given eventName,
    /// or skill-wide effects if none is specified. 
    /// </summary>
    /// <param name="eventName"></param>
    /// <returns></returns>
    public virtual IEnumerable<IEffect> GetEffects(StringName eventName)
    {
        return Effects.TryGetValue(eventName, out var effects)
            ? effects
            : [];
    }

    public virtual Affinity GetAffinity()
        => Affinity;

    /// <summary>
    /// Generates a new SkillContext using the given information and begins use of the skill.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="targets"></param>
    /// <returns></returns>
    public virtual SkillContext Use(Personality user, IEnumerable<SkillSlot> targets, CombatState state)
    {
        if (user == null) throw new ArgumentNullException
        (nameof(user), "Call to Skill.Use() without a valid user.");

        var targetsList = targets.ToList();

        if (targetsList.Count() == 0) throw new InvalidOperationException
        ("Tried to use a skill without any targets!");

        SkillContext ctx = new(user, targetsList, this, state);

        return ctx;

    }

    /// <summary>
    /// Whether or not this skill could feasibly actually be used.
    /// </summary>
    /// <returns></returns>
    public virtual bool IsValid()
    {

        // Skills must have at least one coin.
        if (Coins.Count == 0) return false;

        return true;
    }

    public int CoinCount 
        => Coins.Count;

    /// <summary>
    /// Returns a deep clone of this Skill.
    /// </summary>
    /// <returns></returns>
    public Skill? GetClone()
        => Cloner.DeepClone(this);

    /// <summary>
    /// Rolls a final power value, optionally using sanity value.
    /// Does not use CombatState.RNG. For this use SkillContext.Roll().
    /// Also does not queue effects.
    /// </summary>
    /// <param name="sanity"></param>
    public int Roll(int sanity = 0)
    {
        var sp = sanity;
        Random rng = new();

        var goal = 50 + sp;
        var roll = rng.Next(1, 101);

        // Determine success based on roll versus goal
        var success = roll <= goal;
        throw new NotImplementedException();
    }

}