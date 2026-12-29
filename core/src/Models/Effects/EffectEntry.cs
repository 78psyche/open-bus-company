

using OpenCompany.Models.Interface;

namespace OpenCompany.Models.Effects;

public readonly record struct EffectEntry
{
    public EffectEntry(IEffect effect, IEffectProvider provider)
    {
        Effect = effect;
        Provider = provider;
    }

    public IEffect Effect { get; }
    public IEffectProvider Provider { get; }
}