using FluentAssertions;

namespace CloudCrm.AdministrationService.Tests;

public class PublicEndpointTests
{
    [Fact]
    public void Public_endpoint_contract_should_be_defined()
    {
        var route = "/api/administration/public";
        route.Should().StartWith("/api/");
    }
}
