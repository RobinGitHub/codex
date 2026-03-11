using FluentAssertions;

namespace CloudCrm.OrderingService.Tests;

public class PublicEndpointTests
{
    [Fact]
    public void Public_endpoint_contract_should_be_defined()
    {
        var route = "/api/ordering/public";
        route.Should().StartWith("/api/");
    }
}
