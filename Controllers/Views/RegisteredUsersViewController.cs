// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Views;
using RctDataFeed10.Api.Services.Views;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "ApiAccess")]

public class RegisteredUserViewController : RESTFulController
{
    private readonly IRegisteredUserViewService RegisteredUserViewService;

    public RegisteredUserViewController(IRegisteredUserViewService RegisteredUserViewService) =>
        this.RegisteredUserViewService = RegisteredUserViewService;


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<RegisteredUserView>>> GetAllRegisteredUserViewsView()
    {
        IQueryable<RegisteredUserView> registeredUserView =
            await this.RegisteredUserViewService.RetrieveAllRegisteredUsersViewAsync();

        return Ok(registeredUserView);
    }

    [HttpGet("{accountnumber}")]
    public async ValueTask<ActionResult<RegisteredUserView>> GetRegisteredUserViewByAccountNumberAsync(string accountNumber)
    {
        RegisteredUserView? registeredUserView = await this.RegisteredUserViewService.RetrieveRegisteredUserViewByAccountNumberAsync(accountNumber);

        return Ok(registeredUserView);
    }

}
