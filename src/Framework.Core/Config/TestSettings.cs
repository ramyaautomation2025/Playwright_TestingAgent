namespace Framework.Core.Config;

public class TestSettings
{
    public string BaseUrl { get; set; } = "";
    public string ApiBaseUrl { get; set; } = "";
    public string Browser { get; set; } = "chromium";   // chromium | firefox | webkit
    public bool Headless { get; set; } = true;
    public int DefaultTimeoutMs { get; set; } = 30000;
}