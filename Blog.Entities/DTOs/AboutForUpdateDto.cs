using System;
namespace Blog.Entities.DTOs
{
	public class AboutForUpdateDto: BaseDto
	{
		public string Title { get; set; }
		public string Description { get; set; }
		public string ImageUrl { get; set; }

	}
}

