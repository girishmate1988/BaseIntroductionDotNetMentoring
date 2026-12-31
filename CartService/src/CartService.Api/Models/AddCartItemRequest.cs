using System.ComponentModel.DataAnnotations;

namespace CartService.Api.Models;

public class AddCartItemRequest
{
    [Required]
    public int Id { get; set; }

    [Required]
    [MinLength(1)]
    public string Name { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; } = 1;

    public CartImageRequest? Image { get; set; }
}

public class CartImageRequest
{
    [Required]
    public string Url { get; set; } = string.Empty;

    public string AltText { get; set; } = string.Empty;
}
