using System;
using OpenCompany.Models.Interface;
using OpenCompany.Models.Context;

namespace OpenCompany.Models.Effects;

public class PrintEffect : IEffect
{
    public string Message { get; set; } = "Effect applied."; 

    public void Apply(EffectContext ctx)
    {
        Console.WriteLine(Message);
    }
}