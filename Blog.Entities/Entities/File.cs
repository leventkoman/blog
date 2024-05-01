namespace Blog.Entities.Entities;

public class File: BaseEntity
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? ThumbnailImageUrl { get; set; }
    public string? FileType { get; set; }
}