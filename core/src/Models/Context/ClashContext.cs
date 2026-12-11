using System;
using OpenCompany;

namespace OpenCompany.Models.Context;

/// <summary>
/// Manages an ongoing clash.
/// </summary>
public partial class ClashContext
{
    
    /// <summary>
    /// How many times both sides have clashed.
    /// </summary>
    public int Count { get; set; }

}