using System;
using OpenCompany.Models;
using OpenCompany.Models.Context;
using OpenCompany.Models.Interface;

namespace OpenCompany.Models.Effects;

/// <summary>
/// A condition that takes an expression and returns the resolved
/// value of the expression.
/// </summary>
public class ExpressionCondition : ICondition
{

    /// <summary>
    /// The expression to be evaluated in Evaluate.
    /// </summary>
    public string Expression = string.Empty;

    public bool Evaluate(EffectContext ctx)
    {
        if (string.IsNullOrWhiteSpace(Expression)) return true;

        // TODO: implement expression evaluation and caching for performance.
        throw new NotImplementedException();
    }
}