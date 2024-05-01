using AutoMapper;
using Blog.Business.Services.Abstract;
using Blog.Entities.DTOs;
using Blog.Entities.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Blog.WebAPI.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ContactController: ControllerBase
{
    private readonly IBaseService<Contact> _service;
    private readonly IMapper _mapper;
    public ContactController(IBaseService<Contact> service, IMapper mapper)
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
        var contact = await _service.GetByIdAsync(id);
        if (contact == null)
        {
            return NotFound();
        }

        return Ok(contact);
    }

    [HttpPost]
    public async Task<IActionResult> Add(ContactForPostDto cpd)
    {
        var contact = _mapper.Map<Contact>(cpd);
        await _service.AddAsync(contact);
        return Ok(cpd);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromBody] ContactForUpdateDto cud, Guid id)
    {
        var contact = await _service.GetByIdAsync(id);
        if (contact == null)
        {
            return NotFound();
        }

        var contactDto = _mapper.Map(cud, contact);
        await _service.UpdateAsync(contactDto);
        return Ok(contactDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var contact = await _service.GetByIdAsync(id);
        if (contact == null)
        {
            return NotFound();
        }

        return await _service.DeleteAsync(id) ? NoContent() : throw new Exception();
    }
}