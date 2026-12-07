using System;
using OpenCompany.Models.Backend;

/// <summary>
/// The base class for all Skills.
/// </summary>
public partial class Skill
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

    


}