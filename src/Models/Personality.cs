using System;
using OpenCompany.Models.Backend;

namespace OpenCompany.Models;

/// <summary>
/// An actor in battle.
/// </summary>
public partial class Personality
{

    public Personality() {}

    /// <summary>
    /// The name this Personality is given.
    /// </summary>
    public string Name { get; set; } = "New Personality";

    /// <summary>
    /// The string name used to get this personality.
    /// </summary>
    public StringName Identifier { get; set; } = "open_company:new_personality";



}