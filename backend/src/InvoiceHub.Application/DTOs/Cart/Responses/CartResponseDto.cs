namespace InvoiceHub.Application.DTOs.Cart.Responses
{
    public class CartResponseDto
    {
        public List<CartItemViewModel> Items { get; set; } = new List<CartItemViewModel>();
        public double TotalPrice { get; set; }
    }
    public class CartItemViewModel
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public double Price { get; set; }
        public double? DiscountPrice { get; set; }
        public int Count { get; set; }
        public string ImageUrl { get; set; }
    }
    public class AddToCartRequest
    {
        public Guid ProductId { get; set; }
        public int Count { get; set; } = 1;
    }
}
