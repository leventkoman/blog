namespace Blog.Entities.Entities;

public class Tag: BaseEntity
{
    public string Name { get; set; }
    public virtual ICollection<Article> Articles{ get; set; }
}