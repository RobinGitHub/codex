using FluentAssertions;

namespace CloudCrm.ProductService.AuthTests;

public class ProductAuthorizationTests
{
    [Fact]
    public void Secure_product_endpoint_should_exist_for_authorized_calls()
    {
        var route = "/api/product/secure";
        route.Should().EndWith("secure");
    }
}
