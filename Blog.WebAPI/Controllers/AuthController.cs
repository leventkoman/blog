using System;
using AutoMapper;
using Blog.Business.Services.Abstract;
using Blog.Business.Services.Concrete;
using Blog.Entities.DTOs;
using Blog.Entities.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.WebAPI.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class AuthController: ControllerBase
	{
		private readonly IAuthService authService;
		private readonly IMapper _mapper;

		public AuthController(IAuthService authService, IMapper mapper)
		{
            this.authService = authService;
            _mapper = mapper;
		}

        [HttpPost("Register")]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterUserAsync([FromBody] UserRegisterDto request)
		{
			var user = _mapper.Map<User>(request);

			var result = await authService.RegisterUserAsync(user, request.Password);
            if (result.Succeeded)
            {
                return Ok("Hesabınız başarılı şekilde oluşturulmuştur.");
            }
            return BadRequest(result.Errors);
        }

		// [HttpGet]
		// [AllowAnonymous]
		// public async Task<IActionResult> LoginUserAsync([FromBody] LoginRequestDto request) {
 
		// }
	}
}

