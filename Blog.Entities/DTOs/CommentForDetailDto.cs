using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Blog.Entities.Entities;

namespace Blog.Entities.DTOs
{
    public class CommentForDetailDto: BaseDto
    {
        public string Content { get; set; }
        public int Rate { get; set; }
        public Guid ArticleId { get; set; }
        public List<Reply> Replies { get; set; }
        public Guid UserId { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}