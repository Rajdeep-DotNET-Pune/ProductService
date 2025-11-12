var builder = WebApplication.CreateBuilder(args);

// Register HttpClient for ProductService
builder.Services.AddHttpClient("ProductService", client =>
{
    client.BaseAddress = new Uri("https://localhost:5001/"); // ProductService URL
});

builder.Services.AddControllers();
var app = builder.Build();

app.MapControllers();
app.Run();
