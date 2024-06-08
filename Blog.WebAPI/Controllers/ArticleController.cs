using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Blog.Business.Services.Abstract;
using Blog.Entities.DTOs;
using Blog.Entities.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Blog.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArticleController : ControllerBase
    {
        private readonly IBaseService<Article> _articleService;
        private readonly IMapper _mapper;
        public ArticleController(IBaseService<Article> articleService, IMapper mapper)
        {
            _articleService = articleService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Get() {
            var article = await _articleService.GetAllAsync();
            var articleDto = _mapper.Map<List<ArticleForDetailDto>>(article);

            return Ok(articleDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id) {
            var article = await _articleService.GetByIdAsync(id);
            if (article == null) return NotFound();

            var articleDetailDto = _mapper.Map<ArticleForDetailDto>(article);
            return Ok(articleDetailDto);
        }

        [HttpPost]
        public async Task<IActionResult> Post(ArticleForPostDto articleForPostDto) {
            var article = _mapper.Map<Article>(articleForPostDto);
            await _articleService.AddAsync(article);
            var articleDto = _mapper.Map<ArticleForPostDto>(article);
            return Ok(articleDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id) {
            var article = await _articleService.GetByIdAsync(id);
            if (article == null) return NotFound();

            return await _articleService.DeleteAsync(id) ? NoContent() : throw new Exception();
             
        }
    }
}