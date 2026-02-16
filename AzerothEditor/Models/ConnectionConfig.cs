namespace AzerothEditor.Models;

public class ConnectionConfig
{
    public string Host { get; set; } = "127.0.0.1";
    public int Port { get; set; } = 3306;
    public string Username { get; set; } = "acore";
    public string Password { get; set; } = "";
    public string Database { get; set; } = "acore_world";
}
