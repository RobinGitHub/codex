using CloudCrm.Web;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Volo.Abp;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseAutofac();
await builder.AddApplicationAsync<CloudCrmWebModule>();

var app = builder.Build();
await app.InitializeApplicationAsync();
await app.RunAsync();
