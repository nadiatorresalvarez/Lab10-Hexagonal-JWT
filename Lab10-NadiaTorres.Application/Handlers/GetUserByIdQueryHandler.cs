using AutoMapper;
using Lab11_NadiaTorres.Application.DTOs;
using Lab11_NadiaTorres.Application.Interfaces;
using Lab11_NadiaTorres.Application.UseCases.UserUseCase.Querys;
using Lab11_NadiaTorres.Infrastructure.Models;
using MediatR;

namespace Lab11_NadiaTorres.Application.Handlers;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetUserByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        // 1. Usar el repositorio para buscar la entidad
        var userRepository = _unitOfWork.Repository<User>();
        var userEntity = await userRepository.GetByIdAsync(request.Id);

        // 2. Manejar el caso de que el usuario no exista
        if (userEntity == null)
        {
            throw new KeyNotFoundException($"Usuario con ID {request.Id} no encontrado.");
        }

        // 3. Mapear la entidad de Infraestructura al DTO de la Aplicación
        var userDto = _mapper.Map<UserDto>(userEntity);

        return userDto;
    }
}