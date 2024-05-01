using Microsoft.AspNetCore.Identity;

namespace Blog.Entities.Entities;

public class User: IdentityUser<Guid>
{
    public string? FullName { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string? Phone { get; set; }
    public string? Gender { get; set; }
    public string? ImageUrl { get; set; }
    public string? About { get; set; }
    public virtual ICollection<Article>? Articles { get; set; }
}