using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace CloudCrm.IdentityService;

[Route("api/identity")]
public class IdentityController : AbpController
{
    [HttpGet("public")]
    public IActionResult GetPublic() => Ok(new { service = "identity", endpoint = "public" });

    [Authorize]
    [HttpGet("secure")]
    public IActionResult GetSecure() => Ok(new { service = "identity", endpoint = "secure" });
}
