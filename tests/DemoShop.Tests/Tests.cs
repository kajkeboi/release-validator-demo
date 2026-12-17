using DemoShop.Auth;
using DemoShop.Customers;
using DemoShop.Notifications;
using DemoShop.Payments;

namespace DemoShop.Tests;

public class MessageFormatterTests
{
    [Fact] public void Greeting_trims_the_name() => Assert.Equal("Hello Ana,", MessageFormatter.Greeting("  Ana "));
}

public class CustomerRepositoryTests
{
    [Fact]
    public void Falls_back_to_legacy_status()
    {
        var repo = new CustomerRepository([new Customer(1, "Ana", "", "gold")]);
        Assert.Equal("gold", repo.DisplayStatus(1));
    }
}

public class PaymentClientTests
{
    [Theory]
    [InlineData(1, 400)]
    [InlineData(2, 800)]
    [InlineData(3, 1600)]
    public void Retry_delay_doubles(int attempt, int ms) => Assert.Equal(TimeSpan.FromMilliseconds(ms), PaymentClient.RetryDelay(attempt));
}

sealed class FixedClock(DateTimeOffset now) : TimeProvider { public override DateTimeOffset GetUtcNow() => now; }

public class TokenValidatorTests
{
    static readonly DateTimeOffset Now = new(2026, 12, 17, 12, 0, 0, TimeSpan.Zero);

    [Fact] public void Valid_before_expiry() => Assert.True(new TokenValidator(new FixedClock(Now)).IsValid(Now.AddMinutes(5)));
    [Fact] public void Invalid_well_after_expiry() => Assert.False(new TokenValidator(new FixedClock(Now)).IsValid(Now.AddMinutes(-10)));
}

public class RefreshTests
{
    static readonly DateTimeOffset Now = new(2026, 12, 17, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Recently_expired_token_can_be_refreshed() =>
        Assert.True(new TokenValidator(new FixedClock(Now)).CanRefresh(Now.AddHours(-2), Now.AddMinutes(-30)));
}
