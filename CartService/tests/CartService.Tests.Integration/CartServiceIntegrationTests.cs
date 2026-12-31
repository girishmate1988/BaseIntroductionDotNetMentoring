using CartService.BLL.Services;
using CartService.DAL.Context;
using CartService.DAL.Repositories;
using CartService.Domain.Exceptions;
using CartService.Domain.Models;

namespace CartService.Tests.Integration;

public class CartServiceIntegrationTests : IDisposable
{
    private readonly LiteDbContext _ctx;
    private readonly CartService.BLL.Services.CartService _sut;

    public CartServiceIntegrationTests()
    {
        _ctx = new LiteDbContext(":memory:");
        _sut = new CartService.BLL.Services.CartService(new CartRepository(_ctx));
    }

    [Fact]
    public void AddItem_GetCartItems_ReturnsAddedItem()
    {
        _sut.AddItem("cart-1", new CartItem { Id = 10, Name = "Laptop", Price = 999m, Quantity = 1 });

        var items = _sut.GetCartItems("cart-1");

        Assert.Single(items);
        Assert.Equal("Laptop", items[0].Name);
    }

    [Fact]
    public void AddItem_SameItemTwice_AccumulatesQuantity()
    {
        _sut.AddItem("cart-1", new CartItem { Id = 5, Name = "Mouse", Price = 29m, Quantity = 1 });
        _sut.AddItem("cart-1", new CartItem { Id = 5, Name = "Mouse", Price = 29m, Quantity = 2 });

        var items = _sut.GetCartItems("cart-1");

        Assert.Single(items);
        Assert.Equal(3, items[0].Quantity);
    }

    [Fact]
    public void RemoveItem_AfterAdding_ItemIsGone()
    {
        _sut.AddItem("cart-1", new CartItem { Id = 1, Name = "A", Price = 1m, Quantity = 1 });
        _sut.AddItem("cart-1", new CartItem { Id = 2, Name = "B", Price = 2m, Quantity = 1 });

        _sut.RemoveItem("cart-1", 1);

        var items = _sut.GetCartItems("cart-1");
        Assert.Single(items);
        Assert.Equal(2, items[0].Id);
    }

    [Fact]
    public void RemoveItem_NonExistentCart_ThrowsCartNotFoundException()
    {
        Assert.Throws<CartNotFoundException>(() => _sut.RemoveItem("no-cart", 1));
    }

    [Fact]
    public void RemoveItem_NonExistentItem_ThrowsCartItemNotFoundException()
    {
        _sut.AddItem("cart-1", new CartItem { Id = 1, Name = "X", Price = 1m, Quantity = 1 });

        Assert.Throws<CartItemNotFoundException>(() => _sut.RemoveItem("cart-1", 999));
    }

    [Fact]
    public void GetCartItems_EmptyCart_ReturnsEmptyList()
    {
        var items = _sut.GetCartItems("brand-new-cart");
        Assert.Empty(items);
    }

    [Fact]
    public void AddItem_WithImage_ImagePersistedCorrectly()
    {
        var item = new CartItem
        {
            Id       = 7,
            Name     = "Poster",
            Price    = 15m,
            Quantity = 1,
            Image    = new CartImage { Url = "https://cdn.example.com/poster.jpg", AltText = "Poster art" }
        };

        _sut.AddItem("cart-1", item);
        var result = _sut.GetCartItems("cart-1")[0];

        Assert.NotNull(result.Image);
        Assert.Equal("Poster art", result.Image!.AltText);
    }

    public void Dispose() => _ctx.Dispose();
}
