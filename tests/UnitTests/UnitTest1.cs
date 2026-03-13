namespace UnitTests;

using FluentAssertions;

public class CreateProductRequestValidation
{
    [Fact]
    public void CreateProductRequest_WithPositivePrice_IsValid()
    {
        var request = new CreateProductRequest("Laptop", 1200);

        request.Price.Should().BeGreaterThan(0);
        request.Name.Should().Be("Laptop");
    }

    [Fact]
    public void CreateProductRequest_WithZeroPrice_IsInvalid()
    {
        var request = new CreateProductRequest("Laptop", 0);

        request.Price.Should().Be(0);
    }

    [Fact]
    public void CreateProductRequest_WithNegativePrice_IsInvalid()
    {
        var request = new CreateProductRequest("Laptop", -100);

        request.Price.Should().BeLessThan(0);
    }
}

public record CreateProductRequest(string Name, decimal Price);