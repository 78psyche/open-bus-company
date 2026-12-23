using System.Collections.Specialized;
using OpenCompany.Models.Backend;
using OpenCompany.Models.Context;
using OpenCompany.Models.Interface;
using System.Linq;

namespace OpenCompany.Models;

public partial class Personality
{
    protected readonly List<IStatus> _statuses = [];

    public IReadOnlyList<IStatus> Statuses => _statuses.AsReadOnly();

    public virtual void AddStatus(IStatus status)
    {
        if (!HasStatus(status.Identifier))
        {
            _statuses.Add(status);
            OnStatusAdded(status);
            OnStatusesChanged();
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