using OpenCompany.Models.Interface;
using OpenCompany.Models.Context;

namespace OpenCompany.Models.Effects;

public partial class SetValue<T> : IValueModifier<T>
{
    public SetValue(T value)
    {
        Value = value;
    }
    
    /// <summary>
    /// The new value to set.
    /// </summary>
    public T Value { get; set; }

    /// <summary>
    /// Sets the value of the ValueContext to the given value.
    /// </summary>
    /// <param name="ctx"></param>
    public void Apply(ValueContext<T> ctx)
    {
        ctx.Value = Value;
    }
}