namespace DemoShop.Notifications;

/// <summary>Builds the text of customer notifications.</summary>
public static class MessageFormatter
{
    public static string Greeting(string name) => $"Hello {name.Trim()},";

    /// <summary>Closing line with the team name, e.g. "Kind regards, the Payments team".</summary>
    public static string Signature(string team) =>
        string.IsNullOrWhiteSpace(team) ? "Kind regards" : $"Kind regards, the {team.Trim()} team";
}
