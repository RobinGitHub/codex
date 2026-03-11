using CloudCrm.ProductService.Application;
using FluentAssertions;

namespace CloudCrm.ProductService.Tests;

public class ProductAppServiceTests
{
    [Fact]
    public void Should_create_product_without_authorization_context()
    {
        var service = new ProductAppService();
        var product = service.Create("Keyboard", 99);
        product.Name.Should().Be("Keyboard");
    }
}
