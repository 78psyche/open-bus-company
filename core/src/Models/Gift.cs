using System;
using OpenCompany;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Interface;


namespace OpenCompany.Models;

/// <summary>
/// A static object that provides effects to a whole combat.
/// </summary>
public partial class Gift : IGift
{
    public string Name { get; set; } = string.Empty;

    public StringName Identifier { get; set; } = "open_company:new_gift";

    public IEnumerable<IEffect> GetEffects(CombatState state)
    {
        throw new NotImplementedException();
    }
}