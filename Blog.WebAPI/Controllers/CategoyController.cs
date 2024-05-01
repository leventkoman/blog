using AutoMapper;
using Blog.Business.Services.Abstract;
using Blog.Entities.DTOs;
using Blog.Entities.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Blog.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoyController: ControllerBase {
    private readonly IBaseService<Category> _service;
    private readonly IMapper _mapper;

    public CategoyController(IBaseService<Category> service, IMapper mapper)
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
        var category = await _service.GetByIdAsync(id);
        if (category == null)
        {
            return NotFound();
        }
        
        return Ok(_mapper.Map<CategotyForDetailDto>(category));
    }

    [HttpPost]
    public async Task<IActionResult> Post(CategoryForPostDto cpd)
    {
        var category = _mapper.Map<Category>(cpd);
        await _service.AddAsync(category);
        var responseDto = _mapper.Map<CategoryForPostDto>(category);    
        return Ok(responseDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var cat = await _service.GetByIdAsync(id);
        if (cat == null)
        {
            return NotFound();
        }

         return await _service.DeleteAsync(id) ? NoContent() : throw new Exception();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, CategoryForUpdateDto updateDto)
    {
        var cat = await _service.GetByIdAsync(id);
        if (cat == null)
        {
            return NotFound();
        }

        var mapDto = _mapper.Map(updateDto, cat);
        await _service.UpdateAsync(mapDto);
        return Ok(cat);

    }
}