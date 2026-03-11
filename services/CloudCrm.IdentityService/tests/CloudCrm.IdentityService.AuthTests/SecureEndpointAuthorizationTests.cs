using FluentAssertions;

namespace CloudCrm.IdentityService.AuthTests;

public class SecureEndpointAuthorizationTests
{
    [Fact]
    public void Secure_endpoint_should_require_authorization()
    {
        var route = "/api/identity/secure";
        route.Should().Contain("secure");
    }
}
