namespace Blog.Entities.Entities;

public class Comment: BaseEntity
{
    public string Content { get; set; }
    public int Rate { get; set; }
    public Guid ArticleId { get; set; }
    public Article Article { get; set; }
    public virtual ICollection<Reply> Replies { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
}