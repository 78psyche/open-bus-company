using System;
using OpenCompany;
using OpenCompany.Models.Interface;

namespace OpenCompany.Models.Context;

public partial class DamageContext
{

    public DamageContext(decimal baseDamage, Personality target)
    {
        BaseDamage = baseDamage < 0.0m ? baseDamage : throw new InvalidOperationException
        (@$"Created a damage context with less-than-zero base damage of {baseDamage}!
        Variable name: {nameof(baseDamage)}.");
        Target = target ?? throw new ArgumentNullException(nameof(target));
    }

    public decimal BaseDamage { get; }

    /// <summary>
    /// The final amount of damage this damage context should inflict.
    /// </summary>
    public decimal CalculatedDamage { get; protected set; }

    /// <summary>
    /// How much of the calculated damage has already been inflicted.
    /// </summary>
    public decimal PercentInflicted { get; private set; } = 0.0m;

    /// <summary>
    /// Whether this damage context is amidst processing or not.
    /// </summary>
    public bool IsResolved { get; set; } = false;

    /// <summary>
    /// The Personality that is to take damage.
    /// </summary>
    public Personality Target { get; protected set; }

    public SkillSlot? TargetSlot { get; protected set; }

    public event Action<DamageContext, Personality, Personality?>? DealtDamage;

    public void InflictFixed()
    {
        
    }

    public void InflictPortion()
    {
        
    }
}