using MediatR;

namespace Lab11_NadiaTorres.Application.UseCases.UserUseCase.Commands;

public class LoginUserCommand : IRequest<string> 
{
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
}