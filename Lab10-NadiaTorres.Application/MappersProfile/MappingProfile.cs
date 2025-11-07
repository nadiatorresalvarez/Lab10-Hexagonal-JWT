using AutoMapper;
using Lab11_NadiaTorres.Application.DTOs;
using Lab11_NadiaTorres.Application.UseCases.UserUseCase.Commands;
using Lab11_NadiaTorres.Infrastructure.Models;

namespace Lab11_NadiaTorres.Application.MappersProfile;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Como las propiedades se llaman igual, esto es todo lo que necesitas
        CreateMap<AddUserCommand, User>();
        CreateMap<User, UserDto>();
    }
}