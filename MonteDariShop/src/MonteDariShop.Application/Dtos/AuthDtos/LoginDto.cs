namespace MonteDariShop.Application.Dtos.AuthDtos;

public record LoginDto
{
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public string Password { get; set; }
}