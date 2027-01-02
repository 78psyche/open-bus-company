using System;
using OpenCompany.Models.Interface;
using OpenCompany.Models.Backend.Cloner;
using OpenCompany.Models.Results;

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

    public SkillSlot? OriginSlot { get; set; }

    public CombatState State { get; }

    private readonly List<CoinResult> _coinResults = [];

    public IReadOnlyList<CoinResult> CoinResults
        => _coinResults;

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
        ClashContext? clash = null)
    => new(baseDamage, targetSlot)
    {
        SkillContext = this,
        Attacker = User,
        Source = Skill.Identifier,
        ClashContext = clash
    };

    private bool _processingGuard = false;

    /// <summary>
    /// Advances the skill's stage and executes the next.
    /// </summary>
    public void Advance()
    {
        if (IsResolved || _processingGuard)
            return;

        _processingGuard = true;

        try
        {
            if (Stage == 0)
                BeginUse();
            else if (CurrentCoin is ICoin coin)
                ResolveCoin(coin);

            Stage++;
        }
        finally
        {
            _processingGuard = false;
        }
    }

    private void BeginUse()
    {
        CurrentPower = Skill.BasePower;

        EffectContext ctx = new(State, this, Skill)
        {
            Event = "OnSkillUse"
        };

        ctx.QueueProvider(Skill);
        State.Events.Signal(ctx.Event, ctx);
    }

    private void ResolveCoin(ICoin coin)
    {
        EffectContext flip = new(State, this, coin);
        bool heads = coin.Flip(flip, User.GetRollSanity());

        var coinPower = coin.ApplyPower(GetCoinPower(coin), heads, this);

        CurrentPower += coinPower;

        coin.Use(new EffectContext(State, this, coin));

        List<DamageResult> results = [];

        foreach (SkillSlot target in Targets)
        {
            if (!CanHit(coin, target))
                continue;

            DamageContext damage = CreateDamage(Math.Max(0, CurrentPower), target);

            damage.Resolve();
            if (damage.Result is DamageResult dr)
                results.Add(dr);
        }

        _coinResults.Add(new CoinResult(
            Stage - 1,
            heads,
            coinPower,
            CurrentPower,
            results.AsReadOnly()
        ));
    }

    /// <summary>
    /// Returns the final power of a simple roll.
    /// </summary>
    /// <returns></returns>
    public int Roll()
    {
        int power = Skill.BasePower;
        int sanity = User.GetRollSanity();

        foreach (ICoin coin in Coins)
        {
            bool heads = coin.Roll(State.Random, sanity);
            power += coin.ApplyPower(GetCoinPower(coin), heads, this);
        }

        return power;
    }

    /// <summary>
    /// Previews how much damage this skill is estimated to do.
    /// </summary>
    /// <returns></returns>
    public int EvaluateDamage()
    {
        throw new NotImplementedException();
    }

    public int GetCoinPower(ICoin coin)
    {
        ValueContext<int> ctx = new
        (User, coin.OverridePower ?? Skill.CoinPower)
        {
            SkillContext = this,
            Source = coin,
        };

        return ctx.Resolve(User.GetEffects<ValueContext<int>>("CoinPower"));
    }

    public bool CanHit(ICoin coin, SkillSlot target)
    {
        ValueContext<bool> ctx = new(User, true)
        {
            SkillContext = this,
            Other = target.Owner,
            Source = coin,
        };

        return ctx.Resolve(User.GetEffects<ValueContext<bool>>("CanHit"));
    }

    public void Resolve()
    {
        if (_processingGuard)
            return;

        while (!IsResolved)
            Advance();
    }
}
