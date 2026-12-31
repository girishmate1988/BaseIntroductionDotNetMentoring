namespace CartService.Domain.Exceptions;

public class CartItemNotFoundException : Exception
{
    public CartItemNotFoundException(int itemId)
        : base($"Item {itemId} was not found in the cart.") { }
}
