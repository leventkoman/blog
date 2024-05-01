using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Blog.Entities.DTOs
{
    public class ArticleForPostDto: BaseDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string ThumbnailUmageUrl { get; set; }
        public Guid UserId { get; set; }
        public Guid CategoryId { get; set; }
    }
}