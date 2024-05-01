namespace Blog.Entities.Entities;

public class Reply: BaseEntity
{
    public string Content { get; set; }
    public int Rate { get; set; }
    public Guid CommentId { get; set; }
    public Comment Comment { get; set; }
}