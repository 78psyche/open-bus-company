
using OpenCompany.Models.Interface;
using OpenCompany.Models.Context;
using OpenCompany.Models.Backend;
using System;

namespace OpenCompany.Models.Effects;

public partial class BaseValueEquals<T> : ICondition<ValueContext<T>>
{
    public BaseValueEquals(T value)
    {
        Value = value;
    }

    /// <summary>
    /// The value to compare against.
    /// </summary>
    public T Value { get; set; }

    /// <summary>
    /// Determines whether the BaseValue of the given ValueContext matches the stored value.
    /// </summary>
    /// <param name="ctx">The ValueContext to evaluate.</param>
    /// <returns>True if the ValueContext's BaseValue equals the stored value, else, false.</returns>
    public bool Evaluate(ValueContext<T> ctx)
    {
        return EqualityComparer<T>.Default.Equals(ctx.BaseValue, Value);
    }
}