using AutoMapper;
using Lab11_NadiaTorres.Application.Interfaces;
using Lab11_NadiaTorres.Application.UseCases.UserUseCase.Commands;
using Lab11_NadiaTorres.Infrastructure.Models;
using MediatR;

namespace Lab11_NadiaTorres.Application.Handlers;

internal sealed class AddUserCommandHandler : IRequestHandler<AddUserCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AddUserCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(AddUserCommand request, CancellationToken cancellationToken)
    {
        var entity = _mapper.Map<User>(request);
        entity.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        entity.UserId = Guid.NewGuid();
        entity.CreatedAt = DateTime.UtcNow;
        
        _unitOfWork.Repository<User>().AddEntity(entity);
        await _unitOfWork.SaveChangesAsync();
        return entity.UserId;
    }
}