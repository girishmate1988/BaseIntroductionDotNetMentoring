using LiteDB;

namespace CartService.DAL.Context;

public sealed class LiteDbContext : ILiteDbContext
{
    private readonly LiteDatabase _db;

    public LiteDbContext(string connectionString)
    {
        _db = new LiteDatabase(connectionString);
    }

    public ILiteCollection<T> GetCollection<T>(string name) =>
        _db.GetCollection<T>(name);

    public void Dispose() => _db.Dispose();
}
