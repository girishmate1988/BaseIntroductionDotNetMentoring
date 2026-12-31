using LiteDB;

namespace CartService.DAL.Context;

public interface ILiteDbContext : IDisposable
{
    ILiteCollection<T> GetCollection<T>(string name);
}
