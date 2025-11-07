using Microsoft.AspNetCore.Mvc;
using MediatR;
using Lab11_NadiaTorres.API.DTOs;
using Lab11_NadiaTorres.Application.UseCases.UserUseCase.Commands;
using Microsoft.AspNetCore.Authorization;

namespace Lab11_NadiaTorres.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            var command = new LoginUserCommand
            {
                Username = request.Username,
                Password = request.Password
            };

            // Enviar el comando al Handler (donde ocurre la validación y el JWT)
            var token = await _mediator.Send(command);
            return Ok(new { Token = token });
        }
        catch (Exception ex)
        {
            // Capturar la excepción lanzada por el Handler y devolver 401
            return Unauthorized(new { message = ex.Message });
        }
    }
}