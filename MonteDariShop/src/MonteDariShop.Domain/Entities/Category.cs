namespace MonteDariShop.Domain.Entities
{
    public record Category
    {
        public long CategoryId { get; set; }
        public string CategoryName { get; set; }
    }
}
