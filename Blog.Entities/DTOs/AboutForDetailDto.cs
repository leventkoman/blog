using System;
namespace Blog.Entities.DTOs
{
	public class AboutForDetailDto: BaseDto
	{
		public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
    }
}

