using System.IO;
using System.Text.Json;
using AzerothEditor.Models;

namespace AzerothEditor.Services;

public static class ConfigManager
{
    private static readonly string ConfigDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "configs");
    private static readonly string ConnectionConfigFile = Path.Combine(ConfigDir, "connection.json");

    static ConfigManager()
    {
        if (!Directory.Exists(ConfigDir))
        {
            Directory.CreateDirectory(ConfigDir);
        }
    }

    public static ConnectionConfig? LoadConnectionConfig()
    {
        if (!File.Exists(ConnectionConfigFile))
        {
            return null;
        }

        try
        {
            var json = File.ReadAllText(ConnectionConfigFile);
            return JsonSerializer.Deserialize<ConnectionConfig>(json);
        }
        catch
        {
            return null;
        }
    }

    public static void SaveConnectionConfig(ConnectionConfig config)
    {
        var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(ConnectionConfigFile, json);
    }
}
