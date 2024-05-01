namespace Blog.Entities.DTOs;

public class CategoryForUpdateDto: BaseDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid? ParentCategoryId { get; set; }
    public int Order { get; set; }
}