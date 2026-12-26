namespace MiniSupermarket.API.Models
{
    public class PosCartItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class PosCheckoutRequestDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public int? CustomerId { get; set; }
        public List<PosCartItemDto> Items { get; set; } = new();
    }
}