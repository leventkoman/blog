using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Blog.Business.Services.Abstract;
using Blog.Entities.DTOs;
using Blog.Entities.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Blog.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentController : ControllerBase
    {
        private readonly IBaseService<Comment> _service;
        private readonly IMapper _mapper;
        public CommentController(IBaseService<Comment> service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() 
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id) 
        {
            var commnent = await _service.GetByIdAsync(id);
            if (commnent == null) return NotFound();
            var commentDto = _mapper.Map<CommentForDetailDto>(commnent);

            return Ok(commentDto);
        }

        [HttpPost]
        public async Task<IActionResult> Post(CommentForPostDto commentForPostDto) 
        {
            var comment = _mapper.Map<Comment>(commentForPostDto);
            await _service.AddAsync(comment);
                // var commentDto = _mapper.Map<CommentForPostDto>(comment);

            return Ok(comment);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id) 
        {
            var commnet = await _service.GetByIdAsync(id);
            if (commnet == null) return NotFound();

            return await _service.DeleteAsync(id) ? NoContent() : throw new Exception();
        }
    }
}