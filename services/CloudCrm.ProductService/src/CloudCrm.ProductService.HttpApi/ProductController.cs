using CloudCrm.ProductService.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace CloudCrm.ProductService.HttpApi;

[Route("api/product")]
public class ProductController : AbpController
{
    [HttpGet("public")]
    public IActionResult GetPublic() => Ok(new { service = "product", endpoint = "public" });

    [Authorize]
    [HttpPost("secure")]
    public IActionResult Create([FromServices] ProductAppService appService, [FromQuery] string name, [FromQuery] decimal price)
        => Ok(appService.Create(name, price));
}
