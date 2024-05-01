using System;
namespace Blog.Entities.DTOs
{
	public class LoginRequestDto : BaseDto
	{
		public string Username { get; set; }
        public string Password { get; set; }
    }
}
		
