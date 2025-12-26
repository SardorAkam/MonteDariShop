namespace MonteDariShop.Application.Dtos.PrdouctDtos;

public record ProductCreatingDto
{
    public string ProductName { get; set; }
    public decimal ProductPrice { get; set; }
    public string ProductDescription { get; set; }
    public long CategoryId { get; set; }
}
