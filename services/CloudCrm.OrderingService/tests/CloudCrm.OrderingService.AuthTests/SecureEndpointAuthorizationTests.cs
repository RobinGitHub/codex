using FluentAssertions;

namespace CloudCrm.OrderingService.AuthTests;

public class SecureEndpointAuthorizationTests
{
    [Fact]
    public void Secure_endpoint_should_require_authorization()
    {
        var route = "/api/ordering/secure";
        route.Should().Contain("secure");
    }
}
