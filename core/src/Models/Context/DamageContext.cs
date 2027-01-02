using System;
using OpenCompany.Models.Interface;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Results;

namespace OpenCompany.Models.Context;

/// <summary>
/// Represents a single instance of targeted damage.
/// </summary>
public partial class DamageContext
{

    public DamageContext(decimal baseDamage, SkillSlot targetSlot)
    {
        if (baseDamage < 0m)
            throw new ArgumentOutOfRangeException
            (nameof(baseDamage), baseDamage, "Base damage cannot be negative.");

        BaseDamage = baseDamage;
        TargetSlot = targetSlot ?? throw new ArgumentNullException(nameof(targetSlot));
    }

    /// <summary>
    /// Prevents recursive processing in this damage context.
    /// </summary>
    private bool _processingGuard;

    /// <summary>
    /// A reference to the SkillContext that this DamageContext was
    /// created from.
    /// </summary>
    public SkillContext? SkillContext { get; set; }

    /// <summary>
    /// The base damage value before modification.
    /// </summary>
    public decimal BaseDamage { get; }

    /// <summary>
    /// The SkillSlot targeted by the damage infliction.
    /// </summary>
    public SkillSlot TargetSlot { get; }

    /// <summary>
    /// The Personality targeted by the damage infliction.
    /// </summary>
    public Personality Target
        => TargetSlot.Owner;

    /// <summary>
    /// The Personality that is inflicting the damage, if present.
    /// </summary>
    public Personality? Attacker { get; set; }

    /// <summary>
    /// An identifier to determine what the source of damage was.
    /// </summary>
    public StringName Source { get; set; }

    /// <summary>
    /// The damage modification value determined by Affinity
    /// as a multiplier.
    /// </summary>
    public decimal AffinityResistance { get; set; } = 1m;

    /// <summary>
    /// The damage modification value determined by DamageType
    /// as a multiplier.
    /// </summary>
    public decimal DamageTypeResistance { get; set; } = 1m;

    public DamageResult? Result { get; private set; }

    public ClashContext? ClashContext { get; set; }

    public int ClashCount
        => ClashContext?.Count ?? 0;

    /// <summary>
    /// Whether or not this damage infliction is critical,
    /// and is (additively) multiplied by CriticalBonus.
    /// </summary>
    public bool IsCritical { get; set; }

    /// <summary>
    /// The additive multiplier factored in by a Critical damage infliction.
    /// </summary>
    public decimal CriticalBonus { get; set; } = 0.2m;


    /// <summary>
    /// The cumulative damage multiplier conferred from variables that usually
    /// do not change amidst combat.
    /// </summary>
    public decimal StaticModifier { get; set; }

    /// <summary>
    /// The cumulative damage multiplier conferred from variables
    /// that frequently change during combat.
    /// </summary>
    public decimal DynamicModifier { get; set; }

    /// <summary>
    /// Whether or not this DamageContext's damage value has been calculated already.
    /// </summary>
    public bool IsCalculated { get; private set; }

    /// <summary>
    /// The final calculated damage value.
    /// </summary>
    public decimal CalculatedDamage { get; private set; }

    /// <summary>
    /// Whether or not this DamageContext has already been resolved.
    /// </summary>
    public bool IsResolved { get; private set; }

    /// <summary>
    /// Invoked when this Context deals damage to an actor.
    /// </summary>
    public event Action<DamageContext, Personality, Personality?>? DealtDamage;

    /// <summary>
    /// Passes the BaseDamage through the CalculateDamage method to 
    /// finalize the damage value as CalculatedDamage.
    /// </summary>
    public void Calculate()
    {
        if (IsCalculated
        || IsResolved
        || _processingGuard)
            return;

        _processingGuard = true;

        try
        {
            CalculatedDamage = CalculateDamage(BaseDamage);
            IsCalculated = true;
        }
        finally
        {
            _processingGuard = false;
        }
    }

    /// <summary>
    /// Converts a resistance multiplier into an additive damage modifier
    /// using the legacy resistance formula.
    /// </summary>
    /// <param name="resistance">
    /// The value of the original resistance.
    /// </param>
    protected static decimal LegacyResistanceModifier(decimal resistance)
    {
        if (resistance >= 1m)
            return resistance - 1m;

        return (Math.Max(0m, resistance) - 1m) / 2m;
    }

    protected virtual void OnDealtDamage()
        => DealtDamage?.Invoke(this, Target, Attacker);

    public decimal CalculateDamage(decimal damage)
    {
        decimal result = damage * Math.Max(1m + StaticModifier, 0m) * (1m + DynamicModifier);

        decimal minimum = Math.Max(GameSettings.Default.MinimumDamage,
        damage * GameSettings.Default.MinimumDamageRatio);

        return Math.Floor(Math.Max(minimum, result));
    }

    /// <summary>
    /// Calculates and applies damage to the target.
    /// </summary>
    public void Resolve()
    {
        if (IsResolved || _processingGuard)
            return;

        if (!IsCalculated)
            Calculate();

        IsResolved = true;

        if (!Target.IsAlive)
            return;

        _processingGuard = true;

        try
        {
            decimal previousHealth = Target.Health;

            CombatState state = Target.GetState()
                ?? throw new InvalidOperationException(
                    "Target state is unavailable.");

            if (CalculatedDamage > 0m)
                Target.ApplyDamage(this, CalculatedDamage);

            Result = new DamageResult(
                Target,
                state,
                CalculatedDamage,
                previousHealth,
                Target.Health);
        }
        finally
        {
            _processingGuard = false;
        }

        OnDealtDamage();
    }
}
