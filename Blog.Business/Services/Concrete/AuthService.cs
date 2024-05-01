using System;
using Blog.Business.Services.Abstract;
using Blog.Entities.DTOs;
using Blog.Entities.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace Blog.Business.Services.Concrete
{
    public class AuthService : IAuthService
	{
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
		public AuthService(UserManager<User> userManager, SignInManager<User> signInManager)
		{
            _userManager = userManager;
            _signInManager = signInManager;
		}

        public Task<LoginResponseDto> LoginUserAsync(LoginRequestDto request)
        {
            throw new NotImplementedException();
        }

        public async Task<IdentityResult> RegisterUserAsync(User user, string password)
        {
            return await _userManager.CreateAsync(user, password);
        }

        public async Task<bool> UnlockUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return false;

            if (await _userManager.IsLockedOutAsync(user))
            {
                var idendityResult = await _userManager.SetLockoutEndDateAsync(user, null);
                return idendityResult.Succeeded;
            }

            return false;
        }
    }
}

