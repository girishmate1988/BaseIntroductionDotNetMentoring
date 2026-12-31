namespace CartService.Domain.Models;

public class CartItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public CartImage? Image { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}
