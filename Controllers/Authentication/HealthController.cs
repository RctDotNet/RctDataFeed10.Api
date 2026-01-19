// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RctDataFeed10.Api.Controllers.Authentication;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    // GET /health
    [HttpGet]
    [AllowAnonymous]
    public ActionResult<string> Get() => Ok("OK");
}