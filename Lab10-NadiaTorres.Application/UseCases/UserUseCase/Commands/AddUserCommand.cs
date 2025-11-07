using MediatR;

namespace Lab11_NadiaTorres.Application.UseCases.UserUseCase.Commands;

public class AddUserCommand : IRequest<Guid>
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string? Email { get; set; }
}