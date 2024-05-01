namespace Blog.Entities.Entities;

public class Article: BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public int ViewCount { get; set; }
    public string ThumbnailImageUrl { get; set; }
    public string ImageUrl { get; set; }
    public virtual ICollection<Comment> Comments { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
    public Guid CategoryId { get; set; }
    public Category  Category { get; set; }
    public virtual ICollection<Tag> Tags{ get; set; }
}