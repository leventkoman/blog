using System;
namespace Blog.Entities.DTOs
{
	public record AboutForDetailDto: BaseDto
	{
        // { get; init; } init ==> readonly type
		public string Title { get; init; }
        public string Description { get; init; }
        public string ImageUrl { get; init; }
    }

    // same using
    // [Serializable] if you want to use xml format you mast Serializable data anotation
    // public class AboutForDetailDto(string Title, string Description, string ImageUrl);
}

