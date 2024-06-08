using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Blog.Entities.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Blog.DataAccess.Config
{
    public class AboutConfig : IEntityTypeConfiguration<About>
    {
        public void Configure(EntityTypeBuilder<About> builder)
        {
            builder.HasData(
                new About { Id = Guid.NewGuid(), Title = "Deneme1", Description = "desctiption for title1", ImageUrl = "localhost:4200/1", IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = null },
                new About { Id = Guid.NewGuid(), Title = "Deneme2", Description = "desctiption for title2", ImageUrl = "localhost:4200/2", IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = null },
                new About { Id = Guid.NewGuid(), Title = "Deneme3", Description = "desctiption for title3", ImageUrl = "localhost:4200/3", IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = null },
                new About { Id = Guid.NewGuid(), Title = "Deneme4", Description = "desctiption for title4", ImageUrl = "localhost:4200/3", IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = null },
                new About { Id = Guid.NewGuid(), Title = "Deneme4", Description = "desctiption for title4", ImageUrl = "localhost:4200/3", IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = null }
            );
        }
    }
}