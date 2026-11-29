
public static class GameSession
{
    public static string AccessToken { get; set; }
    public static string Username { get; set; }

    public static void Clear()
    {
        AccessToken = null;
        Username = null;
    }
}
