using CartService.Domain.Models;

namespace CartService.BLL.Interfaces;

public interface ICartService
{
    IReadOnlyList<CartItem> GetCartItems(string cartId);
    void AddItem(string cartId, CartItem item);
    void RemoveItem(string cartId, int itemId);
}
