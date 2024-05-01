namespace Blog.Entities.DTOs;

public class CategotyForDetailDto: BaseDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid? ParentCategoryId { get; set; }
}