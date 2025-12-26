namespace MonteDariShop.Application.Dtos.AuthDtos;

public record LoginResponseDto
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
    public string TokenType { get; set; }
    public int Expires { get; set; }
}
