using System;
using OpenCompany.Models;

namespace OpenCompany.Models.Results;

public readonly struct DamageResult
{

    public DamageResult(Personality target, 
    CombatState state, 
    decimal damage, 
    decimal previousHealth, 
    decimal resultingHealth)
    {
        Target = target;
        State = state;
        Damage = damage;
        PreviousHealth = previousHealth;
        ResultingHealth = resultingHealth;
    }


    public CombatState State { get; }

    public Personality Target { get; }


    public decimal Damage { get; }

    public decimal PreviousHealth { get; }

    public decimal ResultingHealth { get; }

}

