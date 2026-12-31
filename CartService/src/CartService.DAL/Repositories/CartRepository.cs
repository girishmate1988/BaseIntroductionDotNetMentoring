using CartService.DAL.Context;
using CartService.Domain.Interfaces;
using CartService.Domain.Models;
using LiteDB;

namespace CartService.DAL.Repositories;

public class CartRepository : ICartRepository
{
    private const string CollectionName = "carts";
    private readonly ILiteDbContext _context;

    public CartRepository(ILiteDbContext context)
    {
        _context = context;
    }

    public Cart? GetCart(string cartId)
    {
        var col = Collection();
        var doc = col.FindOne(x => x.CartId == cartId);
        return doc == null ? null : MapToDomain(doc);
    }

    public void SaveCart(Cart cart)
    {
        var col = Collection();
        var existing = col.FindOne(x => x.CartId == cart.CartId);
        var doc = MapToDocument(cart);

        if (existing == null)
        {
            col.Insert(doc);
        }
        else
        {
            doc.Id = existing.Id;
            col.Update(doc);
        }
    }

    public bool DeleteCart(string cartId)
    {
        var col = Collection();
        return col.DeleteMany(x => x.CartId == cartId) > 0;
    }

    private ILiteCollection<CartDocument> Collection() =>
        _context.GetCollection<CartDocument>(CollectionName);

    private static Cart MapToDomain(CartDocument doc) => new()
    {
        CartId = doc.CartId,
        Items = doc.Items.Select(i => new CartItem
        {
            Id       = i.Id,
            Name     = i.Name,
            Price    = i.Price,
            Quantity = i.Quantity,
            Image    = i.ImageUrl == null ? null : new CartImage
            {
                Url     = i.ImageUrl,
                AltText = i.ImageAltText ?? string.Empty
            }
        }).ToList()
    };

    private static CartDocument MapToDocument(Cart cart) => new()
    {
        CartId = cart.CartId,
        Items  = cart.Items.Select(i => new CartItemDocument
        {
            Id           = i.Id,
            Name         = i.Name,
            Price        = i.Price,
            Quantity     = i.Quantity,
            ImageUrl     = i.Image?.Url,
            ImageAltText = i.Image?.AltText
        }).ToList()
    };

    // LiteDB-specific internal document models
    private class CartDocument
    {
        public ObjectId Id { get; set; } = ObjectId.NewObjectId();
        public string CartId { get; set; } = string.Empty;
        public List<CartItemDocument> Items { get; set; } = new();
    }

    private class CartItemDocument
    {
        public int     Id           { get; set; }
        public string  Name         { get; set; } = string.Empty;
        public decimal Price        { get; set; }
        public int     Quantity     { get; set; }
        public string? ImageUrl     { get; set; }
        public string? ImageAltText { get; set; }
    }
}
