using CartService.DAL.Context;
using CartService.DAL.Repositories;
using CartService.Domain.Models;
using LiteDB;

namespace CartService.Tests.Integration;

public class CartRepositoryTests : IDisposable
{
    private readonly LiteDbContext _ctx;
    private readonly CartRepository _sut;

    public CartRepositoryTests()
    {
        _ctx = new LiteDbContext(":memory:");
        _sut = new CartRepository(_ctx);
    }

    [Fact]
    public void SaveCart_ThenGetCart_RoundTripsAllFields()
    {
        var cart = new Cart
        {
            CartId = "c-1",
            Items = new List<CartItem>
            {
                new()
                {
                    Id       = 42,
                    Name     = "Widget",
                    Price    = 19.99m,
                    Quantity = 3,
                    Image    = new CartImage { Url = "https://img.example.com/w.png", AltText = "Widget" }
                }
            }
        };

        _sut.SaveCart(cart);
        var loaded = _sut.GetCart("c-1");

        Assert.NotNull(loaded);
        Assert.Equal("c-1", loaded!.CartId);
        Assert.Single(loaded.Items);

        var item = loaded.Items[0];
        Assert.Equal(42,            item.Id);
        Assert.Equal("Widget",      item.Name);
        Assert.Equal(19.99m,        item.Price);
        Assert.Equal(3,             item.Quantity);
        Assert.NotNull(item.Image);
        Assert.Equal("Widget",      item.Image!.AltText);
    }

    [Fact]
    public void SaveCart_CalledTwice_UpdatesExisting()
    {
        var cart = new Cart { CartId = "c-2", Items = new() { new CartItem { Id = 1, Name = "A", Price = 1m, Quantity = 1 } } };
        _sut.SaveCart(cart);

        cart.Items[0].Quantity = 5;
        _sut.SaveCart(cart);

        var loaded = _sut.GetCart("c-2");
        Assert.Equal(5, loaded!.Items[0].Quantity);
    }

    [Fact]
    public void GetCart_NotFound_ReturnsNull()
    {
        var result = _sut.GetCart("non-existent");
        Assert.Null(result);
    }

    [Fact]
    public void SaveCart_ItemWithNoImage_ImageIsNull()
    {
        var cart = new Cart
        {
            CartId = "c-3",
            Items  = new() { new CartItem { Id = 1, Name = "Plain", Price = 5m, Quantity = 1 } }
        };

        _sut.SaveCart(cart);
        var loaded = _sut.GetCart("c-3");

        Assert.Null(loaded!.Items[0].Image);
    }

    [Fact]
    public void DeleteCart_ExistingCart_ReturnsTrue()
    {
        _sut.SaveCart(new Cart { CartId = "c-del" });

        var deleted = _sut.DeleteCart("c-del");

        Assert.True(deleted);
        Assert.Null(_sut.GetCart("c-del"));
    }

    [Fact]
    public void DeleteCart_NonExistingCart_ReturnsFalse()
    {
        var deleted = _sut.DeleteCart("ghost");
        Assert.False(deleted);
    }

    public void Dispose() => _ctx.Dispose();
}
