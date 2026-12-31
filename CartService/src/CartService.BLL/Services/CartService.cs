using CartService.BLL.Interfaces;
using CartService.Domain.Exceptions;
using CartService.Domain.Interfaces;
using CartService.Domain.Models;

namespace CartService.BLL.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _repository;

    public CartService(ICartRepository repository)
    {
        _repository = repository;
    }

    public IReadOnlyList<CartItem> GetCartItems(string cartId)
    {
        var cart = _repository.GetCart(cartId);
        return cart?.Items ?? new List<CartItem>();
    }

    public void AddItem(string cartId, CartItem item)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cartId);
        ArgumentNullException.ThrowIfNull(item);
        ValidateItem(item);

        var cart = _repository.GetCart(cartId) ?? new Cart { CartId = cartId };

        var existing = cart.Items.FirstOrDefault(i => i.Id == item.Id);
        if (existing != null)
        {
            existing.Quantity += item.Quantity;
        }
        else
        {
            cart.Items.Add(item);
        }

        _repository.SaveCart(cart);
    }

    public void RemoveItem(string cartId, int itemId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cartId);

        var cart = _repository.GetCart(cartId)
            ?? throw new CartNotFoundException(cartId);

        var item = cart.Items.FirstOrDefault(i => i.Id == itemId)
            ?? throw new CartItemNotFoundException(itemId);

        cart.Items.Remove(item);
        _repository.SaveCart(cart);
    }

    private static void ValidateItem(CartItem item)
    {
        if (string.IsNullOrWhiteSpace(item.Name))
            throw new ArgumentException("Item name is required.", nameof(item));

        if (item.Price < 0)
            throw new ArgumentException("Item price cannot be negative.", nameof(item));

        if (item.Quantity <= 0)
            throw new ArgumentException("Item quantity must be greater than zero.", nameof(item));
    }
}
