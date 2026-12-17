namespace DemoShop.Notifications;

/// <summary>Builds the text of customer notifications.</summary>
public static class MessageFormatter
{
    public static string Greeting(string name) => $"Hello {name.Trim()},";
}
