namespace AsyncDatabaseGenerator.Abstractions;

/// <summary>
/// Marks an interface or class/record as a database table.
/// </summary>
[AttributeUsage(AttributeTargets.Interface | AttributeTargets.Class, Inherited = false)]
public sealed class DbTableAttribute(string? tableName = null) : Attribute
{
    public string? TableName { get; } = tableName;
}

/// <summary>
/// Marks a property as the primary key.
/// </summary>
[AttributeUsage(AttributeTargets.Property, Inherited = false)]
public sealed class DbKeyAttribute : Attribute;

/// <summary>
/// Overrides the database column name.
/// </summary>
[AttributeUsage(AttributeTargets.Property, Inherited = false)]
public sealed class DbColumnAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}

/// <summary>
/// Explicitly marks a property as nullable in the database.
/// </summary>
[AttributeUsage(AttributeTargets.Property, Inherited = false)]
public sealed class DbNullableAttribute : Attribute;

/// <summary>
/// Excludes a property from database mapping.
/// </summary>
[AttributeUsage(AttributeTargets.Property, Inherited = false)]
public sealed class DbIgnoreAttribute : Attribute;
