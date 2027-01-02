using System;

namespace OpenCompany.Models.Results;

public readonly struct CoinResult
{

    public CoinResult( 
        int coinIndex,
        bool isHeads,
        int coinPower,
        int cumulativePower,
        IReadOnlyList<DamageResult> damage
    )
    {
        CoinIndex = coinIndex;
        IsHeads = isHeads;
        CoinPower = coinPower;
        CumulativePower = cumulativePower;
        Damage = damage;
    }

    public int CoinIndex { get; }

    public bool IsHeads { get; }

    public int CoinPower { get; }

    public int CumulativePower { get; }

    public IReadOnlyList<DamageResult> Damage { get; }

}