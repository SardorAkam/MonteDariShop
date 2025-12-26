namespace MonteDariShop.Application.Dtos.PrdouctDtos;

public record ProductGetDto
{

    public string ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal ProductPrice { get; set; }
    public string ProductDescription { get; set; }
}
