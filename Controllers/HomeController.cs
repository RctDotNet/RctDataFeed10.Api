// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HomeController : ControllerBase
{
    [HttpGet]
    public ActionResult<string> Get() =>
        Ok("Thank you Mario! But the princess is in another castle!");
}
