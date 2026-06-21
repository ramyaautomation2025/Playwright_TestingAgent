using Framework.Core.Config;
using Microsoft.Extensions.Configuration;

public static class ConfigManager
{
    public static string Environment { get; }
    private static readonly IConfigurationRoot _config;

    static ConfigManager()
    {
        var raw = System.Environment.GetEnvironmentVariable("TEST_ENV");
        Environment = string.IsNullOrWhiteSpace(raw) ? "qa" : raw.Trim().ToLowerInvariant();
        var envFile = $"appsettings.{Environment}.json";

        _config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile(envFile, optional: true)
            .AddEnvironmentVariables()
            .Build();

        // typo guard: if TEST_ENV was set explicitly, its file MUST exist
        if (raw is not null &&
            !File.Exists(Path.Combine(AppContext.BaseDirectory, envFile)))
        {
            throw new FileNotFoundException(
                $"TEST_ENV='{Environment}' but '{envFile}' wasn't found beside the test binary. " +
                "Check the spelling and that the file is set to CopyToOutputDirectory.");
        }
    }

    public static TestSettings Settings =>
        _config.GetSection("TestSettings").Get<TestSettings>()
        ?? throw new InvalidOperationException("TestSettings section missing");
}