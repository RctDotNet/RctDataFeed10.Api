// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.RegisteredUsers;
using RctDataFeed10.Api.Models.Foundations.RegisteredUsers.Exceptions;
using RctDataFeed10.Api.Services.Foundations.RegisteredUsers;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "ApiAccess")]
public class RegisteredUsersController : RESTFulController
{
    private readonly IRegisteredUserService RegisteredUserService;

    public RegisteredUsersController(IRegisteredUserService RegisteredUserService) =>
        this.RegisteredUserService = RegisteredUserService;

    [HttpPost]
    public async ValueTask<ActionResult<RegisteredUser>> PostRegisteredUserAsync(RegisteredUser registeredUser)
    {
        try
        {
            RegisteredUser addedRegisteredUser =
                await this.RegisteredUserService.AddRegisteredUserAsync(registeredUser);

            return Created(addedRegisteredUser);
        }
        catch (RegisteredUserValidationException registeredUserValidationException)
        {
            return BadRequest(registeredUserValidationException.InnerException);
        }
        catch (RegisteredUserDependencyValidationException registeredUserDependencyValidationException)
            when (registeredUserDependencyValidationException.InnerException is AlreadyExistsRegisteredUserException)
        {
            return Conflict(registeredUserDependencyValidationException.InnerException);
        }
        catch (RegisteredUserDependencyValidationException registeredUserDependencyValidationException)
        {
            return BadRequest(registeredUserDependencyValidationException.InnerException);
        }
        catch (RegisteredUserDependencyException registeredUserValidationException)
        {
            return InternalServerError(registeredUserValidationException);
        }
        catch (RegisteredUserServiceException registeredUserServiceException)
        {
            return InternalServerError(registeredUserServiceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<RegisteredUser>>> GetAllRegisteredUsers()
    {
        try
        {
            IQueryable<RegisteredUser> retrievedRegisteredUsers =
                await this.RegisteredUserService.RetrieveAllRegisteredUsersAsync();

            return Ok(retrievedRegisteredUsers);
        }
        catch (RegisteredUserDependencyException RegisteredUserDependencyException)
        {
            return InternalServerError(RegisteredUserDependencyException);
        }
        catch (RegisteredUserServiceException RegisteredUserServiceException)
        {
            return InternalServerError(RegisteredUserServiceException);
        }
    }

    [HttpGet("{iD}")]
    public async ValueTask<ActionResult<RegisteredUser>> GetRegisteredUserByIdAsync(Guid iD)
    {
        try
        {
            RegisteredUser RegisteredUser = await this.RegisteredUserService.RetrieveRegisteredUserByIdAsync(iD);

            return Ok(RegisteredUser);
        }
        catch (RegisteredUserValidationException RegisteredUserValidationException)
            when (RegisteredUserValidationException.InnerException is NotFoundRegisteredUserException)
        {
            return NotFound(RegisteredUserValidationException.InnerException);
        }
        catch (RegisteredUserValidationException RegisteredUserValidationException)
        {
            return BadRequest(RegisteredUserValidationException.InnerException);
        }
        catch (RegisteredUserDependencyException RegisteredUserDependencyException)
        {
            return InternalServerError(RegisteredUserDependencyException);
        }
        catch (RegisteredUserServiceException RegisteredUserServiceException)
        {
            return InternalServerError(RegisteredUserServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<RegisteredUser>> PutRegisteredUserAsync(RegisteredUser registeredUser)
    {
        try
        {
            RegisteredUser modifiedRegisteredUser =
                await this.RegisteredUserService.ModifyRegisteredUserAsync(registeredUser);

            return Ok(modifiedRegisteredUser);
        }
        catch (RegisteredUserValidationException RegisteredUserValidationException)
            when (RegisteredUserValidationException.InnerException is NotFoundRegisteredUserException)
        {
            return NotFound(RegisteredUserValidationException.InnerException);
        }
        catch (RegisteredUserValidationException RegisteredUserValidationException)
        {
            return BadRequest(RegisteredUserValidationException.InnerException);
        }
        catch (RegisteredUserDependencyValidationException RegisteredUserDependencyValidationException)
           when (RegisteredUserDependencyValidationException.InnerException is AlreadyExistsRegisteredUserException)
        {
            return Conflict(RegisteredUserDependencyValidationException.InnerException);
        }
        catch (RegisteredUserDependencyException RegisteredUserDependencyException)
        {
            return InternalServerError(RegisteredUserDependencyException);
        }
        catch (RegisteredUserServiceException RegisteredUserServiceException)
        {
            return InternalServerError(RegisteredUserServiceException);
        }
    }

    [HttpDelete("{iD}")]
    public async ValueTask<ActionResult<RegisteredUser>> DeleteRegisteredUserByIdAsync(Guid iD)
    {
        try
        {
            RegisteredUser deletedRegisteredUser =
                await this.RegisteredUserService.RemoveRegisteredUserByIdAsync(iD);

            return Ok(deletedRegisteredUser);
        }
        catch (RegisteredUserValidationException RegisteredUserValidationException)
            when (RegisteredUserValidationException.InnerException is NotFoundRegisteredUserException)
        {
            return NotFound(RegisteredUserValidationException.InnerException);
        }
        catch (RegisteredUserValidationException RegisteredUserValidationException)
        {
            return BadRequest(RegisteredUserValidationException.InnerException);
        }
        catch (RegisteredUserDependencyValidationException RegisteredUserDependencyValidationException)
            when (RegisteredUserDependencyValidationException.InnerException is LockedRegisteredUserException)
        {
            return Locked(RegisteredUserDependencyValidationException.InnerException);
        }
        catch (RegisteredUserDependencyValidationException RegisteredUserDependencyValidationException)
        {
            return BadRequest(RegisteredUserDependencyValidationException);
        }
        catch (RegisteredUserDependencyException RegisteredUserDependencyException)
        {
            return InternalServerError(RegisteredUserDependencyException);
        }
        catch (RegisteredUserServiceException RegisteredUserServiceException)
        {
            return InternalServerError(RegisteredUserServiceException);
        }
    }
}
