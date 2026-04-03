namespace MyWebSite.Infrastructure;

public class AppConfig
{
    public TinyMce TinyMce {get; init; } = new();
    public CompanyInfo Company { get; init;} = new();
}
public class TinyMce
{
    public string? ApiKey { get; set; }
}

public class CompanyInfo
{
    public string? CompanyName { get; set; }  
    public string? CompanyPhone { get; set; }
    public string? CompanyPhoneShort { get; set; }
    public string? CompanyEmail { get; set; }
}
