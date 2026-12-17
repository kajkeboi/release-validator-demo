namespace DemoShop.Payments;

/// <summary>Calls the payment provider, retrying transient failures with exponential backoff.</summary>
public sealed class PaymentClient(string apiKey)
{
    public const int MaxRetries = 3;

    public string ApiKey { get; } = apiKey;

    /// <summary>Wait before retry number <paramref name="attempt"/> (1-based): 400 ms, 800 ms, 1600 ms.</summary>
    public static TimeSpan RetryDelay(int attempt) => TimeSpan.FromMilliseconds(200 * Math.Pow(2, attempt));
}
