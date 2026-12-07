namespace AsyncDatabaseGenerator.Abstractions;

[AttributeUsage(AttributeTargets.Interface, Inherited = false)]
public sealed class DbTableAttribute(string? tableName = null) : Attribute
{
    public string? TableName { get; } = tableName;
}

[AttributeUsage(AttributeTargets.Property, Inherited = false)]
public sealed class DbKeyAttribute : Attribute;

[AttributeUsage(AttributeTargets.Property, Inherited = false)]
public sealed class DbColumnAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}

[AttributeUsage(AttributeTargets.Property, Inherited = false)]
public sealed class DbNullableAttribute : Attribute;

[AttributeUsage(AttributeTargets.Property, Inherited = false)]
public sealed class DbIgnoreAttribute : Attribute;
