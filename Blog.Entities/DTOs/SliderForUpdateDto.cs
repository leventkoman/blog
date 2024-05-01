namespace Blog.Entities.DTOs;

public class SliderForUpdateDto: BaseDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; }
}