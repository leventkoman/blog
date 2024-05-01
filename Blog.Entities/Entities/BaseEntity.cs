using System.ComponentModel.DataAnnotations;

namespace Blog.Entities.Entities;

public class BaseEntity
{
    [Key]
    public Guid Id { get; set; }
    public Boolean IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}