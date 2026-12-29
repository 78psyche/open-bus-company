using System;
using OpenCompany.Models.Context;

namespace OpenCompany.Models.Backend;

public class EventBus
{
    public void Subscribe(StringName key, object owner, Action<EffectContext> handler)
    {
        if (owner is null) throw new ArgumentNullException(nameof(owner));

        if (handler is null) throw new ArgumentNullException(nameof(handler));

        if (!_subscriptions.TryGetValue(key, out var subscriptions))
        {
            subscriptions = [];
            _subscriptions.Add(key, subscriptions);
        }

        subscriptions.Add(new Subscription(key, owner, handler));
    }

    public void Unsubscribe(StringName key, object owner)
    {
        if (!_subscriptions.TryGetValue(key, out var subscriptions))
            return;

        subscriptions.RemoveAll(s => s.IsOwnedBy(owner));

        if (subscriptions.Count == 0)
            _subscriptions.Remove(key);
    }

    public void UnsubscribeAll(object owner)
    {
        foreach (var key in _subscriptions.Keys.ToArray())
            Unsubscribe(key, owner);
    }

    public bool HasSubscription(StringName key)
    {
        return _subscriptions.TryGetValue(key, out var subscriptions)
            && subscriptions.Count > 0;
    }

    public bool HasSubscription(StringName key, object owner)
    {
        return _subscriptions.TryGetValue(key, out var subscriptions)
            && subscriptions.Any(s => s.IsOwnedBy(owner));
    }

    public void Signal(StringName key, EffectContext ctx)
    {
        ctx.Event = key;

        if (_subscriptions.TryGetValue(key, out var subscriptions))
        {
            foreach (var subscription in subscriptions.ToArray())
                subscription.Handler(ctx);
        }

        ctx.CompleteQueuedEffects();
    }

    public void Clear()
        => _subscriptions.Clear();

    public int EventCount
        => _subscriptions.Count;

    public int SubscriptionCount
        => _subscriptions.Values.Sum(s => s.Count);

    public IEnumerable<Subscription> GetSubscriptions()
        => [.. _subscriptions.Values.SelectMany(s => s)];

    public IEnumerable<Subscription> GetSubscriptions(StringName key)
        => _subscriptions.TryGetValue(key, out var subscriptions)
            ? subscriptions.ToArray()
            : [];

    private readonly Dictionary<StringName, List<Subscription>> _subscriptions = [];
}

public readonly record struct Subscription
{
    public Subscription(StringName key, object owner, Action<EffectContext> handler)
    {
        Key = key;
        Owner = owner;
        Handler = handler;
    }

    /// <summary>
    /// The eventName associated with this subscription.
    /// </summary>
    public StringName Key { get; }
    
    /// <summary>
    /// The owner of this subscription.
    /// </summary>
    public object Owner { get; }

    /// <summary>
    /// The handler associated with this subscription.
    /// </summary>
    internal Action<EffectContext> Handler { get; }

    public bool IsOwnedBy(object owner)
        => ReferenceEquals(Owner, owner);

    
}