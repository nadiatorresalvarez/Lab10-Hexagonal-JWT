using Lab11_NadiaTorres.Application.DTOs;
using MediatR;

namespace Lab11_NadiaTorres.Application.UseCases.UserUseCase.Querys;

public class GetUserByIdQuery : IRequest<UserDto>
{
    public Guid Id { get; set; }
}