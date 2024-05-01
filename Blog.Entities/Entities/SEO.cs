namespace Blog.Entities.Entities;

public class SEO : BaseEntity
{
    public string MetaTitle { get; set; }
    public string MetaDescription { get; set; }
    public string MetaKeywords { get; set; }
    public string GoogleAnalyticsCode { get; set; }
}