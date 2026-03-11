using CloudCrm.BuildingBlocks;

namespace CloudCrm.ServiceDefaults;

public static class Extensions
{
    public static WebApplicationBuilder AddCloudCrmDefaults(this WebApplicationBuilder builder)
    {
        builder.Services.AddCloudCrmObservability(builder.Environment.ApplicationName);
        builder.Services.AddServiceDiscovery();
        return builder;
    }
}
