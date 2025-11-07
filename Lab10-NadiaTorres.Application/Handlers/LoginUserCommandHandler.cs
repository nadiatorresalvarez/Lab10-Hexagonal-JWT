using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Lab11_NadiaTorres.Application.Interfaces;
using Lab11_NadiaTorres.Application.UseCases.UserUseCase.Commands;
using Lab11_NadiaTorres.Infrastructure.Models;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace Lab11_NadiaTorres.Application.Handlers;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, string>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;

    public LoginUserCommandHandler(IUnitOfWork unitOfWork, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _configuration = configuration;
    }

    public async Task<string> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var userRepository = _unitOfWork.Repository<User>();
        var user = await userRepository.GetFirstOrDefaultAsync(u => u.Username == request.Username);
        
        if (user == null)
        {
            throw new Exception("Credenciales inválidas.");
        }

        // 2. Verificar la contraseña hasheada
        bool isValidPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

        if (!isValidPassword)
        {
            throw new Exception("Credenciales inválidas.");
        }

        // 3. Generar el Token (Corregido con SecretKey y Audience)
        return GenerateJwtToken(user);
    }

    private string GenerateJwtToken(User user)
    {
        // 1. Claims: la identidad del usuario en el token
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty), 
            // Aquí puedes añadir Roles si los recuperaste
        };

        // 2. Clave y Credenciales de Firma (Usando SecretKey)
        var key = new SymmetricSecurityKey(Convert.FromBase64String(_configuration["Jwt:SecretKey"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        
        // 3. Obtener expiración
        var expiryMinutes = _configuration.GetValue<double>("Jwt:ExpiryMinutes", 90);

        // 4. Creación del Token
        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(expiryMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}