using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Blog.Entities.Entities;

namespace Blog.Entities.DTOs
{
    public class ArticleForDetailDto: BaseDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int ViewCount { get; set; }
        public string ThumbnailImageUrl { get; set; }
        public string ImageUrl { get; set; }
        public List<CommentForDetailDto> Comments { get; set; }
        public Guid UserId { get; set; }
        public Guid CategoryId { get; set; }
        public virtual ICollection<Tag> Tags{ get; set; }
    }
}