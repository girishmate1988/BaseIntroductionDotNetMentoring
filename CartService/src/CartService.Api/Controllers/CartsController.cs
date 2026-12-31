using CartService.Api.Models;
using CartService.BLL.Interfaces;
using CartService.Domain.Exceptions;
using CartService.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace CartService.Api.Controllers;

[ApiController]
[Route("api/carts")]
[Produces("application/json")]
public class CartsController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartsController(ICartService cartService)
    {
        _cartService = cartService;
    }

    /// <summary>Get all items in a cart.</summary>
    [HttpGet("{cartId}/items")]
    [ProducesResponseType(typeof(IEnumerable<CartItemResponse>), StatusCodes.Status200OK)]
    public IActionResult GetItems(string cartId)
    {
        var items = _cartService.GetCartItems(cartId);
        return Ok(items.Select(MapToResponse));
    }

    /// <summary>Add an item to a cart (creates the cart if it doesn't exist).</summary>
    [HttpPost("{cartId}/items")]
    [ProducesResponseType(typeof(IEnumerable<CartItemResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult AddItem(string cartId, [FromBody] AddCartItemRequest request)
    {
        _cartService.AddItem(cartId, MapToDomain(request));
        var items = _cartService.GetCartItems(cartId);
        return Ok(items.Select(MapToResponse));
    }

    /// <summary>Remove an item from a cart.</summary>
    [HttpDelete("{cartId}/items/{itemId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult RemoveItem(string cartId, int itemId)
    {
        try
        {
            _cartService.RemoveItem(cartId, itemId);
            return NoContent();
        }
        catch (CartNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (CartItemNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    private static CartItemResponse MapToResponse(CartItem item) => new()
    {
        Id       = item.Id,
        Name     = item.Name,
        Price    = item.Price,
        Quantity = item.Quantity,
        Image    = item.Image == null ? null : new CartImageResponse
        {
            Url     = item.Image.Url,
            AltText = item.Image.AltText
        }
    };

    private static CartItem MapToDomain(AddCartItemRequest r) => new()
    {
        Id       = r.Id,
        Name     = r.Name,
        Price    = r.Price,
        Quantity = r.Quantity,
        Image    = r.Image == null ? null : new CartImage
        {
            Url     = r.Image.Url,
            AltText = r.Image.AltText
        }
    };
}
