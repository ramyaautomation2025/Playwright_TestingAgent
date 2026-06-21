using Serilog;

namespace Framework.Core.Logging;

public static class LogManager
{
    private static readonly object _lock = new();
    private static bool _initialized;

    public static ILogger GetLogger()
    {
        if (_initialized) return Log.Logger;
        lock (_lock)
        {
            if (_initialized) return Log.Logger;
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console(outputTemplate:
                    "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
                .WriteTo.File("logs/test-.log",
                    rollingInterval: RollingInterval.Day,
                    outputTemplate:
                    "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();
            _initialized = true;
            return Log.Logger;
        }
    }
}