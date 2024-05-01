using System.ComponentModel.DataAnnotations;

namespace Blog.Entities.Entities;

public class ViewInfo
{
    [Key]
    public Guid Id { get; set; }
    public string IpAddress { get; set; }
    public int ViewCount { get; set; }
    public string Timezone { get; set; }
    public string GeographicInfo { get; set; }
    public string VisitDate { get; set; }
    public string UserAgent { get; set; }
}