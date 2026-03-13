var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();

var products = new List<Product> { new(1, "Laptop", 1200) };

app.MapGet("/products/{id}", (int id) =>
{
    var product = products.FirstOrDefault(p => p.Id == id);
    return product != null
        ? Results.Ok(product)
        : Results.NotFound(new { message = $"Product with ID {id} not found" });
});

app.MapPost("/products", (CreateProductRequest request) =>
{
    if (request.Price <= 0)
    {
        return Results.BadRequest(new { message = "Price must be greater than 0" });
    }

    var product = new Product(products.Max(p => p.Id) + 1, request.Name, request.Price);
    products.Add(product);
    return Results.Created($"/products/{product.Id}", product);
});

app.Run();

public record Product(int Id, string Name, decimal Price);

public record CreateProductRequest(string Name, decimal Price);

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
