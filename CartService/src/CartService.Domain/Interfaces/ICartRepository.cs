using CartService.Domain.Models;

namespace CartService.Domain.Interfaces;

public interface ICartRepository
{
    Cart? GetCart(string cartId);
    void SaveCart(Cart cart);
    bool DeleteCart(string cartId);
}
