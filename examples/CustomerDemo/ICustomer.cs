#nullable enable

namespace CustomerDemo;

public interface ICustomer
{
    int Id { get; set; }
    string Name { get; set; }
    string? Email { get; set; }
    decimal Balance { get; set; }
    DateTime CreatedAt { get; set; }
}
