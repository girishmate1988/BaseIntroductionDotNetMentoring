using CartService.BLL.Services;
using CartService.Domain.Exceptions;
using CartService.Domain.Interfaces;
using CartService.Domain.Models;
using Moq;

namespace CartService.Tests.Unit;

public class CartServiceTests
{
    private readonly Mock<ICartRepository> _repoMock;
    private readonly BLL.Services.CartService _sut;

    public CartServiceTests()
    {
        _repoMock = new Mock<ICartRepository>();
        _sut = new BLL.Services.CartService(_repoMock.Object);
    }

    // ── GetCartItems ────────────────────────────────────────────────────────

    [Fact]
    public void GetCartItems_CartExists_ReturnsItems()
    {
        var cart = CartWith(Item(1, "Book"), Item(2, "Pen"));
        _repoMock.Setup(r => r.GetCart("cart-1")).Returns(cart);

        var result = _sut.GetCartItems("cart-1");

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetCartItems_CartNotFound_ReturnsEmptyList()
    {
        _repoMock.Setup(r => r.GetCart("missing")).Returns((Cart?)null);

        var result = _sut.GetCartItems("missing");

        Assert.Empty(result);
    }

    // ── AddItem ─────────────────────────────────────────────────────────────

    [Fact]
    public void AddItem_NewCart_CreatesCartAndSaves()
    {
        _repoMock.Setup(r => r.GetCart("cart-1")).Returns((Cart?)null);

        _sut.AddItem("cart-1", Item(1, "Book"));

        _repoMock.Verify(r => r.SaveCart(It.Is<Cart>(c =>
            c.CartId == "cart-1" && c.Items.Count == 1)), Times.Once);
    }

    [Fact]
    public void AddItem_ExistingItem_IncrementsQuantity()
    {
        var cart = CartWith(Item(1, "Book", quantity: 2));
        _repoMock.Setup(r => r.GetCart("cart-1")).Returns(cart);

        _sut.AddItem("cart-1", Item(1, "Book", quantity: 3));

        _repoMock.Verify(r => r.SaveCart(It.Is<Cart>(c =>
            c.Items.Single(i => i.Id == 1).Quantity == 5)), Times.Once);
    }

    [Fact]
    public void AddItem_NewItem_AppendsToCart()
    {
        var cart = CartWith(Item(1, "Book"));
        _repoMock.Setup(r => r.GetCart("cart-1")).Returns(cart);

        _sut.AddItem("cart-1", Item(2, "Pen"));

        _repoMock.Verify(r => r.SaveCart(It.Is<Cart>(c => c.Items.Count == 2)), Times.Once);
    }

    [Fact]
    public void AddItem_NullItem_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _sut.AddItem("cart-1", null!));
    }

    [Fact]
    public void AddItem_EmptyName_ThrowsArgumentException()
    {
        var item = Item(1, "");
        Assert.Throws<ArgumentException>(() => _sut.AddItem("cart-1", item));
    }

    [Fact]
    public void AddItem_NegativePrice_ThrowsArgumentException()
    {
        var item = Item(1, "Book", price: -5m);
        Assert.Throws<ArgumentException>(() => _sut.AddItem("cart-1", item));
    }

    [Fact]
    public void AddItem_ZeroQuantity_ThrowsArgumentException()
    {
        var item = Item(1, "Book", quantity: 0);
        Assert.Throws<ArgumentException>(() => _sut.AddItem("cart-1", item));
    }

    // ── RemoveItem ───────────────────────────────────────────────────────────

    [Fact]
    public void RemoveItem_ItemExists_RemovesAndSaves()
    {
        var cart = CartWith(Item(1, "Book"), Item(2, "Pen"));
        _repoMock.Setup(r => r.GetCart("cart-1")).Returns(cart);

        _sut.RemoveItem("cart-1", 1);

        _repoMock.Verify(r => r.SaveCart(It.Is<Cart>(c =>
            c.Items.Count == 1 && c.Items[0].Id == 2)), Times.Once);
    }

    [Fact]
    public void RemoveItem_CartNotFound_ThrowsCartNotFoundException()
    {
        _repoMock.Setup(r => r.GetCart("missing")).Returns((Cart?)null);

        Assert.Throws<CartNotFoundException>(() => _sut.RemoveItem("missing", 1));
    }

    [Fact]
    public void RemoveItem_ItemNotFound_ThrowsCartItemNotFoundException()
    {
        var cart = CartWith(Item(1, "Book"));
        _repoMock.Setup(r => r.GetCart("cart-1")).Returns(cart);

        Assert.Throws<CartItemNotFoundException>(() => _sut.RemoveItem("cart-1", 99));
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private static CartItem Item(int id, string name, decimal price = 9.99m, int quantity = 1) =>
        new() { Id = id, Name = name, Price = price, Quantity = quantity };

    private static Cart CartWith(params CartItem[] items) =>
        new() { CartId = "cart-1", Items = items.ToList() };
}
