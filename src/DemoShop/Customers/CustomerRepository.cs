namespace DemoShop.Customers;

public sealed record Customer(int Id, string Name, string Status, [property: Obsolete("Column dropped in release 3.2")] string? LegacyStatus);

/// <summary>Reads customers. Status replaced LegacyStatus in release 3.0.</summary>
public sealed class CustomerRepository(IEnumerable<Customer> rows)
{
    public Customer? Find(int id) => rows.FirstOrDefault(c => c.Id == id);

#pragma warning disable CS0618
    public string DisplayStatus(int id) =>
        Find(id) is { } c ? (string.IsNullOrEmpty(c.Status) ? c.LegacyStatus ?? "unknown" : c.Status) : "unknown";
#pragma warning restore CS0618
}
