using System;
using Blog.Entities.DTOs;
using Blog.Entities.Entities;
using Microsoft.AspNetCore.Identity;

namespace Blog.Business.Services.Abstract
{
	public interface IAuthService
	{
		public Task<LoginResponseDto> LoginUserAsync(LoginRequestDto request);
		public Task<IdentityResult> RegisterUserAsync(User user, string password);
		Task<bool> UnlockUser(string id);
	}
}

