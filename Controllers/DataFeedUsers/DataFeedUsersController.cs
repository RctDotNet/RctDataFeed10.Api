// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.DataFeedUsers;
using RctDataFeed10.Api.Models.Foundations.DataFeedUsers.Exceptions;
using RctDataFeed10.Api.Services.Foundations.DataFeedUsers;

using RESTFulSense.Controllers;

namespace eRctWebDB.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DataFeedUsersController : RESTFulController
{
    private readonly IDataFeedUserService DataFeedUserService;

    public DataFeedUsersController(IDataFeedUserService DataFeedUserService) =>
        this.DataFeedUserService = DataFeedUserService;

    [HttpPost]
    public async ValueTask<ActionResult<DataFeedUser>> PostDataFeedUserAsync(DataFeedUser DataFeedUser)
    {
        try
        {
            DataFeedUser addedDataFeedUser =
                await this.DataFeedUserService.AddDataFeedUserAsync(DataFeedUser);

            return Created(addedDataFeedUser);
        }
        catch (DataFeedUserValidationException DataFeedUserValidationException)
        {
            return BadRequest(DataFeedUserValidationException.InnerException);
        }
        catch (DataFeedUserDependencyValidationException DataFeedUserDependencyValidationException)
            when (DataFeedUserDependencyValidationException.InnerException is AlreadyExistsDataFeedUserException)
        {
            return Conflict(DataFeedUserDependencyValidationException.InnerException);
        }
        catch (DataFeedUserDependencyValidationException DataFeedUserDependencyValidationException)
        {
            return BadRequest(DataFeedUserDependencyValidationException.InnerException);
        }
        catch (DataFeedUserDependencyException DataFeedUserValidationException)
        {
            return InternalServerError(DataFeedUserValidationException);
        }
        catch (DataFeedUserServiceException DataFeedUserServiceException)
        {
            return InternalServerError(DataFeedUserServiceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<DataFeedUser>>> GetAllDataFeedUsers()
    {
        try
        {
            IQueryable<DataFeedUser> retrievedDataFeedUsers =
                await this.DataFeedUserService.RetrieveAllDataFeedUsersAsync();

            return Ok(retrievedDataFeedUsers);
        }
        catch (DataFeedUserDependencyException DataFeedUserDependencyException)
        {
            return InternalServerError(DataFeedUserDependencyException);
        }
        catch (DataFeedUserServiceException DataFeedUserServiceException)
        {
            return InternalServerError(DataFeedUserServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<DataFeedUser>> GetDataFeedUserByIdAsync(Guid id)
    {
        try
        {
            DataFeedUser DataFeedUser = await this.DataFeedUserService.RetrieveDataFeedUserByIdAsync(id);

            return Ok(DataFeedUser);
        }
        catch (DataFeedUserValidationException DataFeedUserValidationException)
            when (DataFeedUserValidationException.InnerException is NotFoundDataFeedUserException)
        {
            return NotFound(DataFeedUserValidationException.InnerException);
        }
        catch (DataFeedUserValidationException DataFeedUserValidationException)
        {
            return BadRequest(DataFeedUserValidationException.InnerException);
        }
        catch (DataFeedUserDependencyException DataFeedUserDependencyException)
        {
            return InternalServerError(DataFeedUserDependencyException);
        }
        catch (DataFeedUserServiceException DataFeedUserServiceException)
        {
            return InternalServerError(DataFeedUserServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<DataFeedUser>> PutDataFeedUserAsync(DataFeedUser DataFeedUser)
    {
        try
        {
            DataFeedUser modifiedDataFeedUser =
                await this.DataFeedUserService.ModifyDataFeedUserAsync(DataFeedUser);

            return Ok(modifiedDataFeedUser);
        }
        catch (DataFeedUserValidationException DataFeedUserValidationException)
            when (DataFeedUserValidationException.InnerException is NotFoundDataFeedUserException)
        {
            return NotFound(DataFeedUserValidationException.InnerException);
        }
        catch (DataFeedUserValidationException DataFeedUserValidationException)
        {
            return BadRequest(DataFeedUserValidationException.InnerException);
        }
        catch (DataFeedUserDependencyValidationException DataFeedUserDependencyValidationException)
           when (DataFeedUserDependencyValidationException.InnerException is AlreadyExistsDataFeedUserException)
        {
            return Conflict(DataFeedUserDependencyValidationException.InnerException);
        }
        catch (DataFeedUserDependencyException DataFeedUserDependencyException)
        {
            return InternalServerError(DataFeedUserDependencyException);
        }
        catch (DataFeedUserServiceException DataFeedUserServiceException)
        {
            return InternalServerError(DataFeedUserServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<DataFeedUser>> DeleteDataFeedUserByIdAsync(Guid id)
    {
        try
        {
            DataFeedUser deletedDataFeedUser =
                await this.DataFeedUserService.RemoveDataFeedUserByIdAsync(id);

            return Ok(deletedDataFeedUser);
        }
        catch (DataFeedUserValidationException DataFeedUserValidationException)
            when (DataFeedUserValidationException.InnerException is NotFoundDataFeedUserException)
        {
            return NotFound(DataFeedUserValidationException.InnerException);
        }
        catch (DataFeedUserValidationException DataFeedUserValidationException)
        {
            return BadRequest(DataFeedUserValidationException.InnerException);
        }
        catch (DataFeedUserDependencyValidationException DataFeedUserDependencyValidationException)
            when (DataFeedUserDependencyValidationException.InnerException is LockedDataFeedUserException)
        {
            return Locked(DataFeedUserDependencyValidationException.InnerException);
        }
        catch (DataFeedUserDependencyValidationException DataFeedUserDependencyValidationException)
        {
            return BadRequest(DataFeedUserDependencyValidationException);
        }
        catch (DataFeedUserDependencyException DataFeedUserDependencyException)
        {
            return InternalServerError(DataFeedUserDependencyException);
        }
        catch (DataFeedUserServiceException DataFeedUserServiceException)
        {
            return InternalServerError(DataFeedUserServiceException);
        }
    }
}
