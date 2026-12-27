using ClonerUtility = OpenCompany.Models.Backend.Cloner.Cloner;

namespace OpenCompany.Models.Backend.Registry;

public class Registry
{
    private readonly Dictionary<RegistryKey, RegistryEntry> _registry = [];

    public static Registry Global { get; } = new();

    /// <summary>
    /// Sets the registry entry for the specified key, adding it if it does not already exist.
    /// Overwrites existing entries.
    /// </summary>
    public void Set(RegistryEntry entry)
    {
        ValidateEntry(entry);
        var key = new RegistryKey(entry.EntryType, entry.Identifier);
        _registry[key] = entry;
    }

    /// <summary>
    /// Adds a new registry entry for the specified identifier and instance if it does not already exist.
    /// Does NOT overwrite existing entries.
    /// </summary>
    public void Add<T>(StringName identifier, T instance)
        where T : notnull
    {
        var entry = new RegistryEntry(identifier, typeof(T), instance);
        ValidateEntry(entry);
        var key = RegistryKey.FromIdentifier<T>(identifier);

        if (!_registry.TryAdd(key, entry))
            throw new InvalidOperationException
            ($"A registry entry for identifier '{identifier}' and type '{typeof(T).FullName}' already exists.");
    }

    public void Remove<T>(StringName identifier)
    {
        var key = RegistryKey.FromIdentifier<T>(identifier);
        _registry.Remove(key);
    }

    public RegistryEntry? GetByKey(RegistryKey key)
        => _registry.TryGetValue(key, out var entry) ? entry : null;

    public T? Get<T>(StringName identifier)
    {
        var key = RegistryKey.FromIdentifier<T>(identifier);

        RegistryEntry? entry = GetByKey(key);

        if (entry is RegistryEntry found && found.Instance is T instance)
            return ClonerUtility.DeepClone(instance);

        return default;
    }

    public bool TryGet<T>(StringName identifier, out T? value)
    {
        var key = RegistryKey.FromIdentifier<T>(identifier);

        if (_registry.TryGetValue(key, out var entry) &&
            entry.Instance is T instance)
        {
            value = ClonerUtility.DeepClone(instance);
            return true;
        }

        value = default;
        return false;
    }

    public bool Contains<T>(StringName identifier)
    {
        var key = RegistryKey.FromIdentifier<T>(identifier);
        return _registry.ContainsKey(key);
    }

    /// <summary>
    /// Registers a new entry in the registry for the specified identifier and instance.
    /// This is equivalent to calling Add and will throw an exception if an entry with the same identifier and type already exists.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="identifier"></param>
    /// <param name="instance"></param>
    public void Register<T>(StringName identifier, T instance)
        where T : notnull
        => Add(identifier, instance);

    public void Clear() 
        => _registry.Clear();

    private static void ValidateEntry(RegistryEntry entry)
    {
        if (entry.EntryType is null) throw new ArgumentNullException(nameof(entry.EntryType));
        if (entry.Instance is null) throw new ArgumentNullException(nameof(entry.Instance));

        if (entry.Identifier.IsNullOrEmpty())
            throw new ArgumentException("Identifier cannot be empty.", nameof(entry.Identifier));

        if (!entry.EntryType.IsInstanceOfType(entry.Instance))
            throw new ArgumentException("Instance does not match the declared entry type.", nameof(entry.Instance));
    }

}

/// <summary>
/// One entry in the instance-identifier registry.
/// </summary>
public readonly record struct RegistryEntry
{

    public RegistryEntry(StringName identifier, Type entryType, object instance)
    {
        Identifier = identifier;
        EntryType = entryType;
        Instance = instance;
    }

    public StringName Identifier { get; }

    public Type EntryType { get; }

    public object Instance { get; }

}

public readonly record struct RegistryKey
{
    public RegistryKey(
        Type entryType,
        StringName identifier
    )
    {
        EntryType = entryType;
        Identifier = identifier;
    }

    public Type EntryType { get; }

    public StringName Identifier { get; }

    public override string ToString()
        => EntryType.FullName + ":" + Identifier;

    public static RegistryKey FromIdentifier<T>(StringName identifier)
        => new(typeof(T), identifier);

}
