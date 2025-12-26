namespace MonteDariShop.Domain.Entities;

public record Product
{
    public long ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal ProductPrice { get; set; }
    public string ProductDescription { get; set; }
    public long CategoryId { get; set; }
}
