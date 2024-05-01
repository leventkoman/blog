namespace Blog.Entities.Entities;

public class Setting : BaseEntity
{
    public string SiteName { get; set; }
    public string SiteDescription { get; set; }
    public string LogoUrl { get; set; }
    public string HomePageTitle { get; set; }
    public string HomePageDescription { get; set; }
    public string Theme { get; set; }
    public string ColorScheme { get; set; }
    public string FontFamily { get; set; }
}