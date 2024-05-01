using AutoMapper;
using Blog.Business.Services.Abstract;
using Blog.Entities.DTOs;
using Blog.Entities.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Blog.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SliderController: ControllerBase
{
    private readonly IBaseService<Slider> _service;
    private readonly IMapper _mapper;

    public SliderController(IBaseService<Slider> service, IMapper mapper)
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
        var slider = await _service.GetByIdAsync(id);
        if (slider == null)
        {
            return NotFound();
        }

        return Ok(_mapper.Map<SliderForDetailDto>(slider));
    }

    [HttpPost]
    public async Task<IActionResult> Add(SliderForDetailDto sliderForDetailDto)
    {
        var slider = _mapper.Map<Slider>(sliderForDetailDto);
        await _service.AddAsync(slider);
        return Ok(slider);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, SliderForUpdateDto sud)
    {
        var slider = await _service.GetByIdAsync(id);
        if (slider == null)
        {
            return NotFound();
        }

        var sliderDto = _mapper.Map(sud, slider);
        await _service.UpdateAsync(sliderDto);
        return Ok(sliderDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var slider = await _service.GetByIdAsync(id);
        if (slider == null)
        {
            return NotFound();
        }

        return await _service.DeleteAsync(id) ? NoContent() : throw new Exception();
    }
}