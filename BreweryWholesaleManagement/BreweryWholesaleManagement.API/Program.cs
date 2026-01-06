
using BreweryWholesaleManagement.API.Database;
using BreweryWholesaleManagement.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// In-memory database
builder.Services.AddDbContext<BreweryWholesaleDbContext>(options =>
    options.UseInMemoryDatabase("BrewerywholesalerDb"));

// Services
builder.Services.AddScoped<BeerService>();
builder.Services.AddScoped<WholesalerService>();
builder.Services.AddScoped<QuotationService>();

var app = builder.Build();

// Seed database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BreweryWholesaleDbContext>();
    context.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
