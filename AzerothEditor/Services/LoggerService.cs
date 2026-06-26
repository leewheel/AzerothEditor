using System.IO;

namespace AzerothEditor.Services;

public static class LoggerService
{
    private static readonly string LogDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
    private static readonly string LogFilePath = Path.Combine(LogDirectory, $"AzerothEditor_{DateTime.Now:yyyyMMdd}.log");

    static LoggerService()
    {
        try
        {
            if (!Directory.Exists(LogDirectory))
            {
                Directory.CreateDirectory(LogDirectory);
            }
        }
        catch
        {
        }
    }

    public static void Log(string message, string level = "INFO")
    {
        try
        {
            var logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [{level}] {message}";
            File.AppendAllText(LogFilePath, logMessage + Environment.NewLine);
            
            Console.WriteLine(logMessage);
        }
        catch
        {
        }
    }

    public static void Info(string message)
    {
        Log(message, "INFO");
    }

    public static void Warning(string message)
    {
        Log(message, "WARN");
    }
    
    public static void Warn(string message)
    {
        Log(message, "WARN");
    }

    public static void Error(string message, Exception? ex = null)
    {
        var fullMessage = message;
        if (ex != null)
        {
            fullMessage += $"\nException: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace: {ex.StackTrace}";
        }
        Log(fullMessage, "ERROR");
    }
}
