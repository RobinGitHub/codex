using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace CloudCrm.OrderingService;

[Route("api/ordering")]
public class OrderingController : AbpController
{
    [HttpGet("public")]
    public IActionResult GetPublic() => Ok(new { service = "ordering", endpoint = "public" });

    [Authorize]
    [HttpGet("secure")]
    public IActionResult GetSecure() => Ok(new { service = "ordering", endpoint = "secure" });
}
