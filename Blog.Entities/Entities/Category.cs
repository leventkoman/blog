namespace Blog.Entities.Entities;

public class Category: BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid? ParentCategoryId { get; set; }
    public int Order { get; set; }
    public virtual ICollection<Article> Articles { get; set; }
}