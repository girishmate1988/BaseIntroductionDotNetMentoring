namespace CartService.Domain.Models;

public class Cart
{
    public string CartId { get; set; } = string.Empty;
    public List<CartItem> Items { get; set; } = new();
}
