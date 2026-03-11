using System.Collections.Generic;
using CloudCrm.ProductService.Application;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;
using Volo.Abp.Swashbuckle;

namespace CloudCrm.ProductService.HttpApi;

[DependsOn(
    typeof(AbpAspNetCoreMvcModule),
    typeof(AbpAutofacModule),
    typeof(AbpSwashbuckleModule)
)]
public class CloudCrmProductServiceHttpApiHostModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();

        context.Services.AddSingleton<ProductAppService>();
        context.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = configuration["AuthServer:Authority"] ?? "https://localhost:44301";
                options.RequireHttpsMetadata = false;
                options.Audience = "CloudCrm";
            });

        context.Services.AddAuthorization();

        context.Services.AddAbpSwaggerGenWithOAuth(
            configuration["AuthServer:Authority"] ?? "https://localhost:44301",
            new Dictionary<string, string> { { "CloudCrm", "CloudCrm API" } },
            options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "CloudCrm.ProductService", Version = "v1" });
                options.DocInclusionPredicate((_, _) => true);
            });
    }
}
