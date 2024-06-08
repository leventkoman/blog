using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Blog.Entities.Entities;

namespace Blog.Entities.DTOs
{
    public class CommentForPostDto: BaseDto
    {
        public string Content { get; set; }
        public int? Rate { get; set; }
        public Guid ArticleId { get; set; }
        // public virtual ICollection<Reply> Replies { get; set; }
        public Guid UserId { get; set; }
    }
}