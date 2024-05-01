using Microsoft.AspNetCore.Identity;

namespace Blog.Entities.Entities;

public class Role: IdentityRole<Guid>
{
    public Role()
    {
        Id = Guid.NewGuid();
    }
}