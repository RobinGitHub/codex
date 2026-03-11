using CloudCrm.OrderingService;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Volo.Abp;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseAutofac();
await builder.AddApplicationAsync<CloudCrmOrderingServiceHostModule>();

var app = builder.Build();
await app.InitializeApplicationAsync();
await app.RunAsync();
