using System;

namespace OpenCompany;

// NOTE: a temp class that stores constants for easier configuration, replace with serializable data later
public partial class GameSettings
{
    
    public static GameSettings Default
    {
        get
        {
            field ??= new();
            return field;
        }
    }

    public decimal DamageModifierPerClash { get; set; } = 0.03m;

    public decimal MinimumDamage { get; set; } = 1m;

    public decimal MinimumDamageRatio { get; set; } = 0.05m;

}