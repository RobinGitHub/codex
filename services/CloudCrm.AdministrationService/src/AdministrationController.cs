using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace CloudCrm.AdministrationService;

[Route("api/administration")]
public class AdministrationController : AbpController
{
    [HttpGet("public")]
    public IActionResult GetPublic() => Ok(new { service = "administration", endpoint = "public" });

    [Authorize]
    [HttpGet("secure")]
    public IActionResult GetSecure() => Ok(new { service = "administration", endpoint = "secure" });
}
