using AutoMapper;
using Blog.Business.Services.Abstract;
using Blog.Entities.DTOs;
using Blog.Entities.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Blog.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AboutController : ControllerBase
    {
        private readonly IBaseService<About> _service;
        private readonly IMapper _mapper;

        public AboutController(IBaseService<About> service, IMapper mapper)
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
            var about = await _service.GetByIdAsync(id);

            if (about == null) return NotFound();

            return Ok(_mapper.Map<AboutForDetailDto>(about));
        }

        [HttpPost]
        public async Task<IActionResult> Post(AboutForPostDto aboutForPostDto)
        {
            var apd = _mapper.Map<About>(aboutForPostDto);
            await _service.AddAsync(apd);
            return Ok(apd);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var about = await _service.GetByIdAsync(id);
            if (about == null) return NotFound();
            
            return await _service.DeleteAsync(id) ? NoContent() : throw new Exception();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, AboutForUpdateDto aboutForUpdateDto)
        {
            var about = await _service.GetByIdAsync(id);
            if (about == null) return NotFound();

            var aboutDto = _mapper.Map(aboutForUpdateDto, about);
            await _service.UpdateAsync(about);
            return Ok(aboutDto);
        }
    }
}

