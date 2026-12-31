namespace CartService.Domain.Exceptions;

public class CartNotFoundException : Exception
{
    public CartNotFoundException(string cartId)
        : base($"Cart '{cartId}' was not found.") { }
}
