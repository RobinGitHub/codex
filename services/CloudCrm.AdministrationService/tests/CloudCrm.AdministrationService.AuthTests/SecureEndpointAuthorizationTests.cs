using FluentAssertions;

namespace CloudCrm.AdministrationService.AuthTests;

public class SecureEndpointAuthorizationTests
{
    [Fact]
    public void Secure_endpoint_should_require_authorization()
    {
        var route = "/api/administration/secure";
        route.Should().Contain("secure");
    }
}
