namespace Lab11_NadiaTorres.Application.DTOs;

public record UserDto
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = null!;
    public string? Email { get; set; }
    public DateTime CreatedAt { get; set; }
}