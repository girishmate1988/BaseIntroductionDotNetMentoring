using CartService.BLL.Interfaces;
using CartService.DAL.Context;
using CartService.DAL.Repositories;
using CartService.Domain.Interfaces;
using BllCartService = CartService.BLL.Services.CartService;

var builder = WebApplication.CreateBuilder(args);

// DI registrations
builder.Services.AddSingleton<ILiteDbContext>(_ =>
    new LiteDbContext(builder.Configuration.GetValue<string>("LiteDb:Path") ?? "cart.db"));

builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ICartService, BllCartService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Cart Service API", Version = "v1" });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Cart Service API v1"));

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
