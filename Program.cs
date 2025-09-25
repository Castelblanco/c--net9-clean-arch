using ServerCleanArch.Src.Infrastructure.Tools;
using ServerCleanArch.Src.Modules.Auth.App.Services;
using ServerCleanArch.Src.Modules.Auth.Domain.Repository;
using ServerCleanArch.Src.Modules.Common.Interfaces;
using ServerCleanArch.Src.Modules.Orders.App.Services;
using ServerCleanArch.Src.Modules.Products.App.Services;
using ServerCleanArch.Src.Modules.Products.Domain.Repository;
using ServerCleanArch.Src.Modules.Users.App.Services;
using ServerCleanArch.Src.Modules.Users.Domain.Repository;

Env.ReadFileEnv();
await MongoClient.Connect();

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMiddlewares();
builder.Configuration["AllowedHosts"] = Env.Get("ALLOWED_HOSTS");

/// Logger Config
builder.Logging.AddFilter("Microsoft.AspNetCore", LogLevel.Warning);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();

/// Dependencies
// Repositories
builder.Services.AddScoped<IProductRepository, ProductMongoReposotiry>();
builder.Services.AddScoped<IUserRepository, UserMongoRepository>();
builder.Services.AddScoped<IAuthKeysRepository, AuthKeysMongoRepository>();
builder.Services.AddScoped<IOrderRepository, OrderMongoRepository>();

// Tools
builder.Services.AddScoped<IJwtTool, Jwt>();
builder.Services.AddScoped<IHashingTool, Hashing>();
builder.Services.AddScoped<ICryptoTool, Crypto>();

/// Services
builder.Services.AddScoped<UserServices>();
builder.Services.AddScoped<ProductServices>();
builder.Services.AddScoped<AuthServices>();
builder.Services.AddScoped<OrderServices>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
// Middlewares
app.UseHttpsRedirection();
app.UseMiddlewares();

// Controllers
app.MapControllers();

var PORT = Env.Get("PORT");
app.Urls.Add($"http://+:{PORT}");

app.Run();
