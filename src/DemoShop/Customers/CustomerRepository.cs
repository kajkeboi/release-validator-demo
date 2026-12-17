namespace DemoShop.Customers;

public sealed record Customer(int Id, string Name, string Status, string? LegacyStatus);

/// <summary>Reads customers. Status replaced LegacyStatus in release 3.0; both are still populated.</summary>
public sealed class CustomerRepository(IEnumerable<Customer> rows)
{
    public Customer? Find(int id) => rows.FirstOrDefault(c => c.Id == id);

    public string DisplayStatus(int id) =>
        Find(id) is { } c ? (string.IsNullOrEmpty(c.Status) ? c.LegacyStatus ?? "unknown" : c.Status) : "unknown";
}
