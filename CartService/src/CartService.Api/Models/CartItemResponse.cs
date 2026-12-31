namespace CartService.Api.Models;

public class CartItemResponse
{
    public int     Id       { get; set; }
    public string  Name     { get; set; } = string.Empty;
    public decimal Price    { get; set; }
    public int     Quantity { get; set; }
    public CartImageResponse? Image { get; set; }
}

public class CartImageResponse
{
    public string Url     { get; set; } = string.Empty;
    public string AltText { get; set; } = string.Empty;
}
