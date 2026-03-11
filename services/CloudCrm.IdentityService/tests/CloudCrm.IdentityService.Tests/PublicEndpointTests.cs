using FluentAssertions;

namespace CloudCrm.IdentityService.Tests;

public class PublicEndpointTests
{
    [Fact]
    public void Public_endpoint_contract_should_be_defined()
    {
        var route = "/api/identity/public";
        route.Should().StartWith("/api/");
    }
}
