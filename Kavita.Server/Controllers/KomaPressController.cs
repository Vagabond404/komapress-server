using Kavita.API.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kavita.Server.Controllers;

[AllowAnonymous]
[SkipDeviceTracking]
public class KomaPressController : BaseApiController
{
    [HttpGet("health")]
    public ActionResult<object> GetKomaPressHealth()
    {
        return Ok(new
        {
            service = "KomaPress Server",
            status = "ok",
            edition = "E-Ink Paper",
        });
    }

    [HttpGet("info")]
    public ActionResult<object> GetInfo()
    {
        return Ok(new
        {
            name = "KomaPress",
            version = "1.0.0",
            features = new[]
            {
                "multi-account",
                "eink-paper-theme",
                "offline-sync-compatible",
                "opds",
            },
        });
    }
}
