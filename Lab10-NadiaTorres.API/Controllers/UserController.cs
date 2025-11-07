using Lab11_NadiaTorres.Application.UseCases.UserUseCase.Commands;
using Lab11_NadiaTorres.Application.UseCases.UserUseCase.Querys;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization; 

namespace Lab11_NadiaTorres.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> AddUser([FromBody] AddUserCommand command)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetUserById), new { id = userId }, userId);
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetUserById(Guid id)
    {
        try
        {
            // 1. Crear la Query con el ID
            var query = new GetUserByIdQuery { Id = id };
            var userDto = await _mediator.Send(query); 
            return Ok(userDto);
        }
        catch (KeyNotFoundException ex)
        {
            // Si el Handler lanza KeyNotFoundException, devolvemos 404
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error interno del servidor.", detail = ex.Message });
        }
    }
}