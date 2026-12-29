using System;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Context;
using OpenCompany.Models.Interface;
using System.Linq;

namespace OpenCompany.Models;

public partial class Personality
{
    protected readonly List<IStatus> _statuses = [];

    public IReadOnlyList<IStatus> Statuses => _statuses.AsReadOnly();

    /// <summary>Adds the given status to this Personality as its owner.</summary> 
    /// <exception cref="ArgumentNullException">The status is null.</exception>
    /// <exception cref="ArgumentException">The status belongs to another personality.</exception>
    public virtual void AddStatus(IStatus status)
    {
        if (status is null)
            throw new ArgumentNullException(nameof(status));

        if (status.Subject != null && !ReferenceEquals(status.Subject, this))
            throw new ArgumentException("The status belongs to another personality.", nameof(status));

        if (!HasStatus(status.Identifier))
        {
            status.AttachToSubject(this);
            _statuses.Add(status);
            status.OnAdded();
            OnStatusAdded(status);
            OnStatusesChanged();
        }
    }

    /// <summary>
    /// Adds the given stack and count values, if defined, and adds the status if this Personality does not already have it.
    /// </summary>
    public virtual void InflictStatus(
        IStatus status,
        int? stack = null,
        int? count = null)
    {
        if (status is null) throw new ArgumentNullException(nameof(status));
        if (stack < 0) throw new ArgumentOutOfRangeException(nameof(stack), "Stack cannot be negative.");
        if (count < 0) throw new ArgumentOutOfRangeException(nameof(count), "Count cannot be negative.");

        var existingStatus = GetStatus(status.Identifier);

        if (existingStatus is null)
        {
            if (status is IStackableStatus stackable)
            {
                if (stackable.BaseStack.HasValue)
                    stackable.Stack = stack ?? stackable.BaseStack;

                if (stackable.BaseCount.HasValue)
                    stackable.Count = count ?? stackable.BaseCount;
            }

            AddStatus(status);
            return;
        }

        if (existingStatus is IStackableStatus existing)
        {
            existing.Stack += stack ?? 0;
            existing.Count += count ?? 0;
        }
    }

    /// <summary>
    /// Removes the status with the specified identifier from this Personality's statuses.
    /// </summary>
    /// <param name="identifier">The identifier of the status to remove.</param>
    /// <returns>True if the status was successfully removed; otherwise, false.</returns>
    public virtual bool RemoveStatus(StringName identifier)
    {
        var status = GetStatus(identifier);
        if (status != null)
        {
            _statuses.Remove(status);
            status.OnRemoved();
            OnStatusRemoved(status);
            OnStatusesChanged();
            return true;
        }
        return false;
    }

    public virtual bool HasStatus(StringName identifier)
        => _statuses.Any(s => s.Identifier == identifier);

    public virtual IStatus? GetStatus(StringName identifier)
        => _statuses.FirstOrDefault(s => s.Identifier == identifier);

}
